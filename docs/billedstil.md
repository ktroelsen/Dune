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

`tools/billeder/` er kopieret fra Maya og laver billeder med Gemini ud fra et stilark. Før de bruges til Dune: lav et stilark i en egen stil (fx radering/træsnit i sand, rust og blåt), skriv stilen ind i `tools/billeder/skabelon.txt` og prompten i `afsnit.py`, og giv brugeren et overslag (Pro Image ≈ 1 kr. pr. billede). Ingen genkendelige skuespillere, ingen kopier af filmenes scener eller plakater.
