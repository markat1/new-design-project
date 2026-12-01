# Indkøbslisten i Fluent-udgaven

Samme side som i [indkobsliste.md](indkobsliste.md), med kontroller formet efter Microsofts Fluent 2. Markup, tilstand, tastatur og adfærd er de samme; kun udseendet er et andet. Læs den anden beskrivelse for, hvad siden gør. Denne siger, hvordan den ser ud.

Den ses på `/proto/indkob?tema=2`.

Det er Fluents farver, mål og former lagt på vores egen HTML. Microsofts komponentbibliotek (`Microsoft.FluentUI.AspNetCore.Components`) er ikke i brug.

## Sådan tages den i brug

To veje, alt efter projektet:

1. **Som lag oven på den byggede side.** Kopiér filerne fra [indkobsliste.md](indkobsliste.md#filerne) og læg `wwwroot/css/proto-fluent.css` (ca. 90 linjer) oveni. Sæt `data-tema="fluent"` på sidens rod (`.ib`). Stylesheetet rører kun ved det, der står under den attribut.
2. **Bygget fra bunden.** Brug tallene nedenfor som de endelige værdier. De er skrevet, så de kan læses uden den anden beskrivelse, undtagen hvor der står "som i grundudgaven".

## Farver og mål

| Navn | Værdi | Bruges til |
|---|---|---|
| `--surface`, `--bg`, `--field` | `#fff` | Sidens og kortenes flade |
| `--raised` | `#fafafa` | Detaljepanelets baggrund, totalboksen i modalen |
| Knapflade | `#f0f0f0` | Tilbageknappen og filterrækken. Mørkere ved mus over: `#e6e6e6` |
| `--line` | `#e0e0e0` | Streger mellem rækker og sektioner |
| `--line-2` | `#d1d1d1` | Kanter på knapper og mærker |
| `--ink` | `#242424` | Tekst |
| `--ink-2` | `#424242` | Sekundær tekst, overskrifter i tabeller |
| `--ink-3` | `#616161` | Dæmpet tekst; også kanten på flueben og kontakt |
| `--accent` | `#0f6cbd` | Frigiv, valgt flueben, kontakt der er til |
| `--accent-2` | `#115ea3` | Samme ved mus over. Trykket: `#0c3b5e` |
| `--accent-soft` | `#ebf3fc` | Den valgte række i tabellen |
| `--tick` | `#107c10` | Klar |
| `--warn` / `--warn-soft` | `#bc4b09` / `#fdf6f3` | Pris afviger |
| `--bad` / `--bad-soft` | `#c50f1f` / `#fdf3f4` | Uden åben ordre, fejl |
| Rækketoning | `#fffaf7` (pris afviger), `#fef8f8` (uden ordre) | Baggrund på rækken |

**Skrift:** `"Segoe UI Variable Text", "Segoe UI", system-ui, sans-serif`, 14px på 20px linje. Tal står med `font-variant-numeric: tabular-nums`.

**Hjørner:** 2px på fluebenet, 4px på knapper, kort, mærker og bobler, 5px på tilbageknappen og filterrækken, 8px på modalen.

**Skygger** (Fluents tre trin):

| Trin | Værdi | Bruges til |
|---|---|---|
| 4 | `0 0 2px rgb(0 0 0 / 0.12), 0 2px 4px rgb(0 0 0 / 0.14)` | Kortene i detaljepanelet |
| 8 | `0 0 2px rgb(0 0 0 / 0.12), 0 4px 8px rgb(0 0 0 / 0.14)` | Boblen ved statusikonet |
| 64 | `0 0 8px rgb(0 0 0 / 0.12), 0 32px 64px rgb(0 0 0 / 0.14)` | Modalen |

**Fokus:** en sort streg på 2px (`outline: 2px solid #000`, 2px afstand) på alt, der kan få fokus. Ikke blå.

**Tryk:** ingen krympning. En knap, der trykkes, skifter kun farve.

## Toplinjen

```
[← Indkøbslister]  Test EDA advarsel 2 │ EDA AUTOPARTS LTD.  [ Alle 25 │ Klar 8 │ Uden åben ordre 17 │ Pris afviger 4 ┊ ▤ Fuld tabel ]
```

52px høj, pakket fra venstre.

| Del | Udseende |
|---|---|
| Tilbageknap | Én grå knap med pil (16px ikon) og ordet "Indkøbslister". 32px høj, flade `#f0f0f0`, 5px hjørner, 13px skrift i vægt 500, farve `--ink-2`. Luft: 9px til venstre, 7px mellem pil og ord, 12px til højre. Mus over: flade `#e6e6e6`, tekst `--ink`. Ingen understregning. Klikfladen er 44px høj. |
| Titel | Listens navn, sidens `h1`. 14px på 20px linje, vægt 600, `--ink`. 10px luft til venstre, 8px til højre. |
| Leverandør | 13px, `--ink-3`, med en 1px lodret streg (`--line`) og 10px luft foran, 12px luft efter. |
| Filterrække | Som i grundudgaven, se nedenfor. Fladen er `#f0f0f0`, samme grå som tilbageknappen, så de to står som et par. |

Der er intet skilletegn (hverken skråstreg eller vinkel) mellem tilbageknappen og titlen. Knappen siger selv "tilbage".

**Filterrækken og Fuld tabel** er uændrede fra grundudgaven: grå flade med 2px luft og 5px hjørner; knapper på 28px med 3px hjørner, 13px skrift i vægt 500, grå tekst i hvile; den valgte får hvid flade og skyggen `0 0 0 1px rgb(0 0 0 / 0.06), 0 1px 2px rgb(0 0 0 / 0.08)`; en lodret streg på 16px foran Fuld tabel. Reglerne for, hvad filtrene viser, står i [indkobsliste.md](indkobsliste.md#toplinjen-og-filteret).

Når pladsen bliver trang, falder filterrækken ned på sin egen linje, før titlen afkortes, som i grundudgaven.

## Tabellen

| Del | Udseende |
|---|---|
| Overskrifter | 12px, vægt 600, almindelige bogstaver (ikke versaler), `--ink-2`, hvid baggrund, 12px luft over og under, 1px streg under (`--line`) |
| Rækker | 44px høje, 14px skrift, 1px streg under |
| Varenavn | Vægt 400. Vægt 600, når linjen har flueben |
| Mus over en række | Baggrund `#f5f5f5` |
| Valgt række (Delt) | Baggrund `--accent-soft` og 2px blå kant til venstre |
| Mærker ("Pris −0,65", ordremærker) | 4px hjørner |
| Boble ved statusikonet | Hvid, `--ink`, vægt 400, 4px hjørner, skygge 8 |

**Fluebenet:** 16 × 16px, 2px hjørner, 1px kant i `#616161`, hvid flade. Valgt: flade og kant i `--accent`, hvidt flueben på 12px. Klikfladen er stadig 44px.

## Detaljepanelet

Baggrund `--raised`.

- **Små overskrifter** ("Linje 5 af 25", "Pris", "Åbne ordrer"): 12px, vægt 600, almindelige bogstaver, `--ink-2`.
- **Kortene:** hvide, 4px hjørner, skygge 4. Ingen kant.
- **Kontakten** ("Med i frigivelsen"): bane på 40 × 20px, helt rund.
  - Fra: gennemsigtig bane med 1px kant i `#616161`, knop på 14px i `#616161`, 3px fra kanten.
  - Til: bane fyldt med `--accent` uden kant, hvid knop flyttet 20px til højre.
  - Teksten ved siden af er vægt 400 i `--ink`.
- **Åbne ordrer** foldes ud som i grundudgaven ([beskrevet her](indkobsliste.md#åbne-ordrer-der-foldes-ud)): en knap pr. ordre med pil, ordrenummer, antal linjer og antal. Fluent-udgaven ændrer kun tabellen, der foldes ud: overskrifter i 12px, vægt 600, almindelige bogstaver, og 4px hjørner.

## Knapper

| Knap | Udseende |
|---|---|
| Frigiv (bunden) | 40px høj, 16px luft i siderne, 16px skrift i vægt 600, hvid tekst på `--accent`, 4px hjørner. Mus over `--accent-2`, trykket `#0c3b5e` |
| Frigiv (i modalen) | Samme, men 32px høj, 12px luft, 14px skrift |
| Annullér, Færdig | 32px høj, hvid flade, 1px kant `#d1d1d1`, tekst `#242424`, vægt 600. Mus over: flade `#f5f5f5`, kant `#c7c7c7`. Trykket: flade `#e0e0e0`, kant `#b3b3b3` |
| Slået fra | Flade `#f0f0f0`, tekst `#bdbdbd`, kant `#e0e0e0`. Ikke gennemsigtig |

## Modalen

8px hjørner, skygge 64, baggrund bag den `rgb(0 0 0 / 0.4)`. Totalboksen har 4px hjørner. Fremdriftsbjælken er 2px høj. Indhold, trin og bevægelse er som i grundudgaven.

## Hvad der er anderledes end ægte Fluent

- **Filtrene er ikke Fluents faner.** En udgave med faner og blå streg under den valgte blev prøvet og fravalgt for den grå række fra grundudgaven.
- **Tilbage er en grå knap, ikke en Fluent-brødkrumme.** Brødkrummen (grå tekst, vinkel som skilletegn) blev prøvet først; den var for svær at få øje på.
- **Skyggen under det valgte filter og hjørnerne på 5px og 3px** er vores egne, ikke Fluents.

## Forkastet undervejs

- **Faner med lang blå streg under** som filter, og derefter **grå række med en kort blå streg under det valgte**: fravalgt for rækken præcis som i grundudgaven.
- **Brødkrumme i grå tekst med vinkel**, så **blå tekst med understregning ved mus over**, så **pil i grå firkant foran blåt ord**: endte som én grå knap med pil og ord.
- **Vinkel mellem tilbageknappen og titlen**: fjernet, den sagde det samme som knappen.

## Ikke bekræftet

- Udseendet er kun set på Linux, hvor Segoe UI ikke findes. På Windows bliver skriften den rigtige, og bredder og linjeskift kan afvige lidt.
- Mørkt tema er ikke lavet.
- Oversigten over indkøbslister (`/proto/indkobslister`) har ikke fået Fluent-udseendet.
