# Dune – klar til Part Three

En app om Dune Part One og Part Two – kapitler, tidslinje, ordliste, quiz, oplæsning og en foto-guide – som forberedelse til *Dune: Part Three* i biografen. Bygget på samme motor som [Maya-appen](https://github.com/ktroelsen/Maya): alt indhold ligger i `content/<emne>/`.

Skal køre på https://dune.kaspert.dk. Se `docs/PLAN.md` for plan og beslutninger.

## Arkitektur

| Del | Teknologi |
|---|---|
| Backend | ASP.NET Core minimal API, .NET 10 (`src/Dune.Api`) |
| Frontend | React 19 + Vite + Tailwind 4, installerbar PWA (`web/`) |
| Indhold | `content/dune/`: `topic.json`, `chapters/*.md` (YAML front-matter + Markdown), `timeline.json`, `glossary.json`, `guide.md`, `media/` |
| Oplæsning | Browserens stemme eller Google Chirp 3 HD, cachet i `App_Data/tts-cache` |
| Guide | Foto af plakat, bog, figur eller tekst → Gemini forklarer på dansk og peger på kapitler (`/api/vision`) |
| Offline | PWA; »Hent til offline« gemmer tekster, billeder og data på telefonen |
| Hosting | Simply.com (IIS), self-contained `win-x86`, Web Deploy fra GitHub Actions |

## Kør lokalt

```bash
dotnet run --project src/Dune.Api          # API på http://localhost:5280
npm --prefix web install
npm --prefix web run dev                   # app på http://localhost:5184
```

Google-stemmen og guiden kræver nøgler (gemmes uden for repoet):

```bash
dotnet user-secrets set "Tts:Google:ApiKey" "AIza..." --project src/Dune.Api
dotnet user-secrets set "Gemini:ApiKey" "AIza..." --project src/Dune.Api
```

Tjek før push: `dotnet build -c Release -warnaserror`, `dotnet test`, `npm --prefix web run lint` og `npm --prefix web run build`.

## Ophavsret

Teksterne er appens egne resuméer og forklaringer. Appen bruger ingen billeder, klip eller musik fra filmene; forsiden og ikonerne er tegnet til appen (`docs/kilder/*.svg`).
