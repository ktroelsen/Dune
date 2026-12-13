# Plan – Dune-appen

Mål: en app, vi kan bruge til at genopfriske Dune Part One og Part Two, før vi ser *Dune: Part Three* i biografen (premiere midt i december 2026). Kopieret fra Maya-appen (december 2026) med samme motor og arbejdsgang.

## Beslutninger

- **Eget repo og eget site** (`ktroelsen/dune`, `dune.kaspert.dk`) i stedet for fase 8 i Maya (flere emner i én app). Motoren holdes emne-neutral, så de to repoer kan lægges sammen senere.
- **Ingen spoilers om Part Three** ud over trailere og rollelister. Part One og Part Two fortælles helt.
- **Ingen billeder fra filmene.** Forside og ikoner er egne SVG-tegninger (`docs/kilder/`). Ingen tegninger af skuespillerne.
- **Universets egen tidsregning** på tidslinjen: `topic.json` → `years` (`BG`/`AG`, ingen »i dag«).
- **Intet kort**: steder i Dune er fiktive, så der er ingen `places.geojson`, og fanen »Kort« vises ikke (`features` i `/api/topic`).
- **Guiden** er tilpasset biograf/plakater/bøger via `topic.json` → `guide` og `content/dune/guide.md` (som også beder Gemini undgå spoilers).

## Motorændringer i forhold til Maya

- `topic.json` kan have `years` (`before`, `after`, `today`) og `guide` (`intro`, `placeholder`).
- `/api/topic` siger, hvilke valgfrie dele emnet har (`features.timeline/map/glossary`); menuen viser kun dem.
- Gemini-prompten nævner ikke længere museer og udstillinger.
- Deploy stopper, hvis `SIMPLY_WEBDEPLOY_SITE` ikke er `dune.kaspert.dk`.

## Muligt næste

1. Afsnitsbilleder (Gemini, egen stil – fx ørkenradering i sand, rust og blåt; ingen skuespillere). Overslag før kørsel: ca. 1 kr. pr. billede med Pro Image, ca. 30–40 billeder.
2. Podcast »Dune på et kvarter« (`tools/podcast/`), ca. 2–5 kr.
3. »Prøv selv«: fx en quiz om, hvilket hus du hører til.
4. Kapitel om Part Three efter premieren (med spoiler-advarsel).
