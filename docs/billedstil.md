# Billedstil

Appen bruger **ingen billeder fra filmene** og ingen tegninger af skuespillerne.

## Farver

| Navn | Lys | Mørk | Bruges til |
|---|---|---|---|
| Sand | `#F1E5CC` | `#15110D` | Baggrund |
| Krydderi | `#9C4515` | `#EC8A4C` | Accent, knapper, overskrifter |
| Blå i blå | `#1F4C86` | `#7EAEE6` | Links |
| Klitguld | `#C98B2C` | `#E0AD55` | Tidslinje |
| Sietch-turkis | `#2F6B66` | `#6FB3A9` | Tidslinje |

## Forside og ikoner

Tegnet som SVG i `docs/kilder/` (`forside.svg`, `ikon.svg`): klitter i solnedgang, to måner og en ensom vandrer. Lav dem om til PNG/WebP med Playwright (se commit-historikken) og gem forsiden som `content/dune/media/forside.webp`.

## Hvis vi laver flere billeder

`tools/billeder/` laver billeder med Gemini ud fra stilarket `content/dune/media/stil/dune-stilark.webp`: gouache og tusch som et science fiction-bogomslag fra 1960'erne, palet af sand, krydderi-orange, rust og indigo, papirkant og en tynd rustfarvet ramme. Stilen står i `tools/billeder/skabelon.txt`, motiv-prompten i `afsnit.py`. Mennesker er små, stiliserede eller hætteklædte skikkelser – ingen genkendelige skuespillere, ingen kopier af filmenes scener eller plakater, ingen spoilers. Giv brugeren et overslag før større kørsler (Pro Image ≈ 1 kr. pr. billede).
