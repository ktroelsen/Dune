using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Dune.Api.Content;
using Microsoft.AspNetCore.Hosting;

namespace Dune.Tests;

public class ContentTests(AppFactory factory) : IClassFixture<AppFactory>
{
    [Fact]
    public async Task Topic_lists_the_written_chapters_in_order()
    {
        var topic = await factory.CreateClient().GetFromJsonAsync<JsonObject>("/api/topic");
        Assert.Equal("dune", topic!["id"]!.GetValue<string>());
        var chapters = topic["chapters"]!.AsArray();
        Assert.NotEmpty(chapters);
        Assert.Equal("01-velkommen-til-dune", chapters[0]!["id"]!.GetValue<string>());
        var numbers = chapters.Select(c => c!["number"]!.GetValue<int>()).ToList();
        Assert.Equal(1, numbers[0]);
        Assert.Equal(numbers.Order(), numbers);   // numbered by their place in topic.json, gaps allowed
    }

    [Fact]
    public async Task Chapters_keep_their_number_from_topic_json()
    {
        var chapter = await factory.CreateClient().GetFromJsonAsync<JsonObject>("/api/topic/chapters/05-part-one-ankomsten");
        Assert.Equal(5, chapter!["number"]!.GetValue<int>());
    }

    [Fact]
    public async Task A_chapter_has_markdown_metadata_and_neighbours()
    {
        var chapter = await factory.CreateClient().GetFromJsonAsync<JsonObject>("/api/topic/chapters/01-velkommen-til-dune");
        Assert.Equal("Velkommen til Dune", chapter!["title"]!.GetValue<string>());
        Assert.Contains("## Bogen fra 1965", chapter["markdown"]!.GetValue<string>());
        Assert.DoesNotContain("---", chapter["markdown"]!.GetValue<string>()[..10]);
        Assert.Equal(10191, chapter["period"]!["from"]!.GetValue<int>());
        Assert.NotEmpty(chapter["quiz"]!.AsArray());
        Assert.Null(chapter["prev"]);
        Assert.NotNull(chapter["next"]);
    }

    [Fact]
    public async Task The_topic_tells_how_years_are_written_and_which_parts_it_has()
    {
        var topic = await factory.CreateClient().GetFromJsonAsync<JsonObject>("/api/topic");
        Assert.Equal("AG", topic!["years"]!["after"]!.GetValue<string>());
        Assert.False(topic["years"]!["today"]!.GetValue<bool>());
        Assert.NotNull(topic["guide"]!["intro"]);
        var features = topic["features"]!;
        Assert.True(features["timeline"]!.GetValue<bool>());
        Assert.True(features["glossary"]!.GetValue<bool>());
        Assert.False(features["map"]!.GetValue<bool>());   // no places.geojson: no map tab
    }

    [Fact]
    public async Task A_missing_data_file_is_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await factory.CreateClient().GetAsync("/api/topic/places")).StatusCode);
    }

    [Fact]
    public void Every_link_in_the_quiz_timeline_and_glossary_points_to_a_chapter()
    {
        var store = (ContentStore)factory.Services.GetService(typeof(ContentStore))!;
        var ids = store.Topic.Chapters.Select(c => c.Id).ToHashSet();
        Assert.Equal(11, ids.Count);
        foreach (var e in JsonNode.Parse(store.DataFile("timeline.json")!)!["events"]!.AsArray())
            Assert.Contains(e!["chapter"]!.GetValue<string>(), ids);
        foreach (var g in JsonNode.Parse(store.DataFile("glossary.json")!)!.AsArray())
            foreach (var c in g!["chapters"]!.AsArray())
                Assert.Contains(c!.GetValue<string>(), ids);
        foreach (var q in store.Topic.Chapters.SelectMany(c => c.Quiz))
            Assert.InRange(q.Answer, 0, q.Options.Count - 1);
    }

    [Fact]
    public async Task Unknown_chapter_is_404()
    {
        var res = await factory.CreateClient().GetAsync("/api/topic/chapters/findes-ikke");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Theory]
    [InlineData("timeline")]
    [InlineData("glossary")]
    public async Task Data_files_are_served_as_json(string name)
    {
        var res = await factory.CreateClient().GetAsync($"/api/topic/{name}");
        res.EnsureSuccessStatusCode();
        Assert.Equal("application/json", res.Content.Headers.ContentType!.MediaType);
        Assert.NotNull(JsonNode.Parse(await res.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Media_is_served_and_missing_media_is_404()
    {
        var client = factory.CreateClient();
        var img = await client.GetAsync("/media/forside.webp");
        img.EnsureSuccessStatusCode();
        Assert.Equal("image/webp", img.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/media/findes-ikke.webp")).StatusCode);
    }

    [Fact]
    public async Task Every_chapter_image_exists()
    {
        var store = (ContentStore)factory.Services.GetService(typeof(ContentStore))!;
        foreach (var image in store.Topic.Chapters.SelectMany(c => c.Images.Concat(c.Figures)))
            Assert.True(File.Exists(Path.Combine(store.MediaDir, image.Src)), $"Missing media: {image.Src}");
    }

    [Fact]
    public void Pictures_in_the_text_become_figures()
    {
        var figures = ContentStore.Figures("## Overskrift\n\n![En maske](afsnit/a.webp \"Masken fra graven\")\n\nTekst med ![inline](x.webp) midt i.\n![Uden tekst](b.webp)\n");
        Assert.Equal(["afsnit/a.webp", "b.webp"], figures.Select(f => f.Src));
        Assert.Equal("Masken fra graven", figures[0].Caption);
        Assert.Equal("En maske", figures[0].Alt);
        Assert.Null(figures[1].Caption);
        Assert.All(figures, f => Assert.True(f.Illustration));
    }

    [Fact]
    public void Front_matter_is_split_from_the_markdown()
    {
        var (meta, body) = ContentStore.Split("---\r\ntitle: X\r\n---\r\n# Overskrift\r\n");
        Assert.Equal("title: X", meta);
        Assert.Equal("# Overskrift\n", body);
        Assert.Equal(("", "Ingen front-matter"), ContentStore.Split("Ingen front-matter"));
    }
}

public class StrictTtsFactory : TtsFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Tts:RequestsPerMinute", "3");
    }
}

public class TtsRateLimitTests
{
    [Fact]
    public async Task Synthesis_is_rate_limited_per_client()
    {
        using var factory = new StrictTtsFactory();
        var client = factory.CreateClient();
        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 4; i++)
            statuses.Add((await client.PostAsJsonAsync("/api/tts", new { text = $"Sætning {i}.", voice = "da-DK-Chirp3-HD-Kore" })).StatusCode);
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.TooManyRequests], statuses);
        // Reading voices and stream status is not limited.
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/tts/voices")).StatusCode);
    }
}
