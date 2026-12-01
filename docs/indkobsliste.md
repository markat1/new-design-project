# Indkøbslisten

En leverandørs linjer holdt op mod de åbne indkøbsordrer. Man ser linjerne igennem, vælger dem, der skal med, og frigiver dem til lagersystemet.

Siden har to visninger af de samme linjer, og én knap (Fuld tabel) skifter mellem dem:

- **Delt**: en smal tabel til venstre og den valgte linjes detaljer til højre, med en skillelinje, der kan trækkes.
- **Tabel**: alle kolonner i fuld bredde.

Siden findes i to udseender med samme markup og funktion: det, der beskrives her, og et Fluent-præget, som er beskrevet i [indkobsliste-fluent.md](indkobsliste-fluent.md) (`?tema=2` i adressen).

Det står som prototype i `SendChecklist/` (Blazor WASM, port 5179) på `/proto/indkob`. Den er ikke bygget ind i en rigtig side endnu. Alle data er opdigtede.

---

## Filerne

Otte filer, ingen pakker. De kan kopieres til et andet projekt, som de er:

| Fil | Indhold |
| --- | --- |
| `SendChecklist/Proto/IbProto.razor` | Siden: markup, tilstand og de to visninger |
| `SendChecklist/Proto/IbBox.razor` | Fluebenet: en rigtig checkbox under en tegnet |
| `SendChecklist/Proto/Ib.cs` | Modellen (`Line`, `Order`), eksempellinjerne og talformatering |
| `SendChecklist/wwwroot/css/proto-indkob.css` | Alt udseende, præfiks `ib-` |
| `SendChecklist/wwwroot/js/proto-indkob.js` | Skillelinjen, kolonnestregerne og åbning af modalen (ES-modul, hentes med `import`) |
| `SendChecklist/Proto/Frigiv/FrigivBase.cs` | Frigivelsens tal (`Batch`, `OrderSum`, `OrderRow`) og dens trin: spørg, frigiver, gennemført |
| `SendChecklist/Proto/Frigiv/FrigivKombi.razor` | Modalen, se [Frigivelsen](#frigivelsen) |
| `SendChecklist/Proto/Frigiv/FrigivNotes.razor` | Advarslerne og fejlen i modalen |

I samme mappe ligger fire fravalgte varianter (`FrigivKvittering`, `FrigivForlob`, `FrigivHold`, `FrigivBund`), som stadig kan nås med `?v=1` til `?v=4` i adressen. Dertil kommer `wwwroot/css/proto-fluent.css`, som giver siden Fluent-udseendet (se [indkobsliste-fluent.md](indkobsliste-fluent.md)), og oversigten (`Proto/IbLists.razor`, `css/proto-lists.css`, `css/proto-picker.css`, `/proto/indkobslister`), som stadig er under afprøvning og ikke er beskrevet.

Det, de låner udefra, skal findes i det nye projekt:

- **Farver og mål** fra `.v2` i `wwwroot/css/app.css`: `--surface`, `--raised`, `--field`, `--line`, `--line-2`, `--ink`, `--ink-2`, `--ink-3`, `--accent`, `--accent-2`, `--accent-soft`, `--bad`, `--bad-soft`.
- **Knappen** `.ck-btn` med `.ck-primary` og `.ck-ghost`, og `.ck-vh` (skjult for øjet, læst af skærmlæsere) og `.num` (`font-variant-numeric: tabular-nums`).
- **Ikonerne** `Icons.Tick` og `Icons.Arrow` fra `Components/Icons.cs`.
- **Sidens ramme**: `.ck-root.v2.v2-solo` giver en side på `100dvh`, hvor kun tabellen og detaljerne ruller.

Siden sætter selv fem farver oven i:

```css
.ib {
  --ease-out: cubic-bezier(0.19, 1, 0.22, 1);
  --tick: oklch(0.52 0.13 155);  --tick-soft: oklch(0.96 0.03 155);   /* Klar */
  --warn: oklch(0.5 0.12 65);    --warn-soft: oklch(0.94 0.055 82);   /* prisafvigelse */
  --warn-row: oklch(0.982 0.022 85);                                  /* rækkens baggrund, afvigelse */
  --off-row: oklch(0.984 0.012 25);                                   /* rækkens baggrund, ingen ordre */
}
```

## Siden

```
┌───────────────────────────────────────────────────────────────────────────────┐
│ ← Indkøbslister / Test EDA advarsel 2 │ EDA AUTO…  [Alle 25│Klar 8│Uden åben ordre 17│Pris afviger 4 ┊ ▤ Fuld tabel] │
├──────────────────────────────────────────────┬────────────────────────────────┤
│ ☐  LP│VARENR.│VARENAVN          │ANTAL stk.│STATUS │ LINJE 5 AF 25              │
│ ☐  1  2204105 Pakningssæt, …          20      ○   │ Lejehus, 2/3-delt, venstre …   │
│ ☑  5  1180301 Lejehus … [Pris −0,65]  60      ●   │ Varenr. 1180301 · Lev. 5540    │
│ ☑  7  3050211 Afstandsring, stål      120     ●   │ ┌────────────────────────────┐ │
│ ☐  9  0471833 Koblingsflange …        20      ○   │ │ ● Klar            (●) Med  │ │
│   … (ruller for sig selv)                    ║   │ │   Fordeles på 2 ordrer     │ │
│                                              ║   │ └────────────────────────────┘ │
│                                 skillelinje ─╜   │ ┌ PRIS ──────────────────────┐ │
│                                                  │ │ Stykpris Aftalepris Forskel│ │
│                                                  │ │ 31,75    32,40      −0,65  │ │
│                                                  │ │ 60 stk. × 31,75   1.905,00 │ │
│                                                  │ └────────────────────────────┘ │
│                                                  │ ┌ ÅBNE ORDRER ───────────────┐ │
│                                                  │ │ Ordre 61207        45 stk. │ │
│                                                  │ │ Ordre 61388        15 stk. │ │
│                                                  │ │ Udestående i alt   90 stk. │ │
│                                                  │ └────────────────────────────┘ │
├──────────────────────────────────────────────┴────────────────────────────────┤
│ 8 af 25 linjer valgt │ Valgt for 7.606,60 EUR              [Frigiv 8 linjer →]   │
└───────────────────────────────────────────────────────────────────────────────┘
```

- **Top**: én lav række (52px), der læses som en sti: **← Indkøbslister** tilbage til oversigten, en skråstreg, listens navn som titel, leverandøren i gråt, og én knaprække med filtrene og **Fuld tabel**. Se [Toplinjen og filteret](#toplinjen-og-filteret).
- **Bund**: mens et filter er slået til, står "Viser 17 af 25 · Vis alle" forrest. Derefter "N af M linjer valgt", "Valgt for X EUR" og den ene primære knap, **Frigiv N linjer til lagersystem**, som åbner modalen i [Frigivelsen](#frigivelsen). Uden valgte linjer er den slået fra og hedder "Vælg linjer for at frigive". Efter frigivelsen står der "N linjer frigivet til lagersystemet", og fluebenene låses.

## Modellen

```csharp
public record Order(int No, int Qty);

public record Line(int Lp, string LevSku, string Sku, string RawName, int Qty,
                   decimal Price, decimal? Agreed, int? Outstanding = null, params Order[] Orders)
{
    public bool Ready => Orders.Length > 0;                       // "Klar"; ellers "Ingen åben ordre"
    public decimal? Diff => Agreed is null ? null : Price - Agreed;
    public bool Deviates => Diff is not null and not 0;
    public decimal Amount => Qty * Price;
    public string Name => /* RawName med kun første bogstav stort */;
}
```

- Kilden skriver varenavne med versaler. Siden viser dem med almindelige bogstaver, fordi det læses hurtigere.
- En linje uden varenavn (`"—"`) vises som "Intet varenavn".
- Linjer med en åben ordre er valgt fra start. Resten er ikke, men kan vælges.
- Tal skrives dansk, "1.014,00" og "−0,58" med et rigtigt minus. Appen kører med invariant kultur, så `Ib.Kr()` bytter selv tegnene om.

## Kolonnerne

| Kolonne | Delt | Tabel | Bredde | Bemærkning |
| --- | --- | --- | --- | --- |
| Flueben | ja | ja | 56px | "Tag linjen med" |
| Lp | ja | ja | 44px | grå |
| Lev. varenr. | – | ja | 108px | grå |
| Varenr. | ja | ja | 104px / 168px | |
| Varenavn | ja | ja | resten | 500 i vægt; i Delt en knap, der vælger linjen |
| Antal | ja | ja | 96px | højrestillet. Enheden står én gang i overskriften: "ANTAL stk." |
| Udestående | – | ja | 116px | højrestillet |
| Ordre | – | ja | 272px | ét mærke pr. ordre, se nedenfor |
| Stykpris | – | ja | 104px | højrestillet |
| Aftalepris | – | ja | 104px | højrestillet |
| Forskel | – | ja | 88px | grå ved 0,00; gul og fed ved afvigelse |
| Status | ja | ja | 84px | kun ikonet, se nedenfor |

- Tabellen har `table-layout: fixed`, 14px tekst og 44px høje rækker. Overskrifterne er 12px versaler med `letter-spacing: 0.04em` og står fast (`position: sticky`), mens rækkerne ruller.
- Lange navne afkortes med `…` og står fuldt ud i `title`.
- **Enheden i overskriften** forudsætter, at alle linjer på listen har samme enhed. Kan en liste blande enheder, skal den tilbage i cellen.

### Rækkens farve

| Tilstand | Baggrund | Venstre kant |
| --- | --- | --- |
| Klar, pris som aftalt | hvid | – |
| Prisen afviger, eller der er ingen aftalepris | `--warn-row` (svag gul) | 2px `--warn` 55 % |
| Ingen åben ordre | `--off-row` (svag rød) | 2px `--bad` 45 % |
| Valgt (kun Delt) | `--accent-soft` | 2px `--accent` |

Har en linje både ingen ordre og en prisfejl, er den rød: den manglende ordre er den tungeste fejl. Valgt ligger over alle. Rækker uden åben ordre har også roligere tekst (400 i vægt, `--ink-2`).

I Delt får en linje med prisafvigelse et lille gult mærke efter navnet: "Pris −0,65". I Tabel står tallet i Forskel-kolonnen i stedet.

### Status: kun ikonet

- **Klar**: fyldt grøn prik (`--tick`). **Ingen åben ordre**: tom rød ring (`inset 0 0 0 1.5px var(--bad)`).
- Ikonet bærer ordene som `aria-label` (med `role="img"`).
- Holder man musen over det i 250 ms, kommer en mørk boble med ordene. Den åbner **til venstre**: opad ville første rækkes boble blive skåret af overskriften, og til højre af tabellens kant. Den dækker rækkens Antal, så længe den er fremme.
- Boblen findes kun med mus (`@media (hover: hover) and (pointer: fine)`). På berøringsskærm står ordene i detaljerne.

### Ordre: ét mærke pr. ordre

`61207 (45), 61388 (15)` blev til to mærker, hver i to halvdele: ordrenummeret (500, hvid) og antallet med enhed (`--raised`, `--ink-2`) med en streg imellem. 24px høje, 6px radius, 1px kant `--line-2`. Cellen har hele listen som `title`: "Ordre 61207: 45 stk., Ordre 61388: 15 stk.". Uden ordre: en grå streg.

## Detaljerne (Delt)

Fra oven:

1. **Hoved**: "LINJE 5 AF 25" (12px versaler), varenavnet (20/28, 600, må brydes over flere linjer) og "Varenr. … · Lev. varenr. …".
2. **Status-bjælke**: prikken, "Klar" eller "Ingen åben ordre" i fed, og grunden under: "Føres på ordre 61388", "Fordeles på 2 ordrer" eller "Linjens 20 stk. har ikke noget at blive ført på". Til højre en kontakt, **Med i frigivelsen**, som er det samme valg som fluebenet i tabellen.
3. **Pris**: tre tal på række, Stykpris, Aftalepris og Forskel (22/28, 600). Forskel er grå med "Som aftalt" under, eller gul med beløbet for hele linjen: "−39,00 EUR for 60 stk.". Uden aftalepris: "Ingen" og "Ingen aftale at holde op imod". Nederst regnestykket: "60 stk. × 31,75" og linjens beløb.
4. **Åbne ordrer**: én række pr. ordre, som kan foldes ud, og til sidst "Udestående på varen i alt". Se [Åbne ordrer, der foldes ud](#åbne-ordrer-der-foldes-ud). Uden ordre: "Der er ingen åben ordre på varenummeret."

Ruden er en container (`container-type: inline-size`). Er den **760px eller bredere**, står Pris og Åbne ordrer side om side (3fr / 2fr); ellers under hinanden. Indholdet stopper ved 1120px. De tre pristal bruger `repeat(auto-fit, minmax(118px, 1fr))` og falder selv til to pr. række, når ruden er smal.

## Åbne ordrer, der foldes ud

```
ÅBNE ORDRER
›  Ordre 61207  2 linjer                         45 stk.
────────────────────────────────────────────────────────
⌄  Ordre 61388  8 linjer                         15 stk.
   LP  VARENAVN                                   ANTAL
 ┃ 5   Lejehus, 2/3-delt, venstre montering      15 stk.     ← linjen, detaljerne handler om
   6   Lejehus, 2/3-delt, højre montering        32 stk.
   9   Koblingsflange …  ikke med                20 stk.     ← uden flueben
────────────────────────────────────────────────────────
Udestående på varen i alt                        90 stk.
```

Hver ordre er én knap på 44px i hele kortets bredde. Lukket siger den de tre ting, man kom for: hvilken ordre, hvor mange linjer fra listen der går på den, og hvor meget af den valgte linje.

| Del | Udseende |
|---|---|
| Pil | 16px ikon, grå (`--ink-3`), peger mod højre. Drejer 90° på 150 ms, når ordren åbnes. Bliver sort, når musen er over rækken |
| "Ordre 61207" | 14px, vægt 500 |
| "2 linjer" | 13px, vægt 400, grå (`--ink-3`), 8px efter ordrenummeret |
| "45 stk." | Den valgte linjes antal på ordren. Vægt 500, helt til højre |
| Streg | 1px (`--line`) mellem ordrerne |

Under knappen foldes en tabel ud med **alle linjer fra listen, der går på ordren**: Lp (44px), Varenavn og Antal (84px, højrestillet).

- Tabellen er 13px på grå flade (`--raised`) med 8px runding og 12px luft under. Overskrifterne er 11px versaler i grå; rækkerne har 5px luft over og under og en 1px streg imellem.
- **Linjen, detaljerne handler om**, har hvid flade, vægt 500 og en 2px blå kant til venstre.
- **Linjer uden flueben** står grå med "ikke med" i 12px efter navnet.
- Lange varenavne afkortes med "…".

Adfærd:

- Alle ordrer er **lukkede fra start**, og flere kan være åbne på én gang.
- Vælges en anden linje i tabellen til venstre, lukkes de igen.
- Knappen har `aria-expanded`. Den lukkede tabel er skjult for øje, tastatur og skærmlæser (`visibility: hidden` og `inert`), ikke bare klemt sammen.
- Højden åbner ved, at en grid-række går fra `0fr` til `1fr` på 200 ms. Der måles ingen højde i script. Med reduceret bevægelse skifter den med det samme.

Markup:

```html
<ul class="ib-orders">
  <li data-open>                       <!-- data-open kun når den er åben -->
    <button class="ib-o-h" aria-expanded="true">
      [pil] <span>Ordre 61388</span><span class="ib-o-n">8 linjer</span><b>15 stk.</b>
    </button>
    <div class="ib-o-body">            <!-- inert, når den er lukket -->
      <div>
        <table class="ib-o-t">
          <caption class="ck-vh">Linjer fra listen på ordre 61388</caption>
          <thead><tr><th>Lp</th><th>Varenavn</th><th class="ib-r">Antal</th></tr></thead>
          <tbody>
            <tr data-me data-on><td>5</td><td>Lejehus, …</td><td class="ib-r">15 stk.</td></tr>
            <tr><td>9</td><td>Koblingsflange … <span class="ib-o-off">ikke med</span></td><td class="ib-r">20 stk.</td></tr>
          </tbody>
        </table>
      </div>
    </div>
  </li>
</ul>
```

Stilen står i `proto-indkob.css` fra `.ib-orders` til `.ib-o-off` (ca. 25 linjer).

## Toplinjen og filteret

```
← Indkøbslister  /  Test EDA advarsel 2 │ EDA AUTOPARTS LTD.   [ Alle 25 │ Klar 8 │ Uden åben ordre 17 │ Pris afviger 4 ┊ ▤ Fuld tabel ]
└ blå, link ┘   grå  └ titel, h1 ──────┘ └ grå ───────────┘   └ én grå flade med flade knapper ────────────────────────────┘
```

Rækken er 52px høj, pakket fra venstre, med 10px mellem delene.

Venstre side læses som en sti, fordi siden *er* listen: man kom fra oversigten over lister, og man står i én af dem. Derfor er listens navn titlen, og leverandøren er en oplysning om den.

| Del | Element | Udseende |
|---|---|---|
| Tilbage | `<a>` i en `<nav aria-label="Brødkrumme">` | Pil (16px ikon) og ordet "Indkøbslister". 13px, vægt 500, blå (`--accent`), ingen flade og ingen kant. 6px mellem pil og ord. Understreges og bliver mørkere blå (`--accent-2`), når musen er over. Klikfladen er udvidet til 44px høj. |
| Skråstreg | `<span aria-hidden="true">/</span>` | 13px, grå (`--ink-3`), 10px luft på hver side |
| Titel | `<h1>` | Listens navn. 16px på 24px linje, vægt 600, `letter-spacing: -0.01em`, sort (`--ink`) |
| Leverandør | `<span>` | 13px, grå (`--ink-3`), med en 1px lodret streg (`--line`) og 10px luft foran |
| Knaprække | `<div>` | Se nedenfor |

Når der mangler plads:

1. Knaprækken falder ned på sin egen linje (rækken har `flex-wrap: wrap`, 6px mellem linjerne). Det sker under ca. 1020px med de fire filtre og eksemplets navne, og toplinjen bliver så 75px.
2. Først derefter afkortes leverandøren og til sidst titlen med "…" (`flex-shrink` 2 og 1; stien selv krymper ikke).
3. Under 700px skjules leverandøren, og knapperne i rækken må selv ombryde.

Markup, som den står i `IbProto.razor`:

```html
<header class="ib-top">
  <nav class="ib-crumb" aria-label="Brødkrumme">
    <a href="…oversigten…">[pil] Indkøbslister</a><span aria-hidden="true">/</span>
  </nav>
  <h1 class="ib-h" id="ib-h">Test EDA advarsel 2</h1>
  <span class="ib-sup">EDA AUTOPARTS LTD.</span>
  <div class="ib-strip">
    <div class="ib-filt" role="group" aria-label="Vis linjer">
      <button aria-pressed="true">Alle <b>25</b></button>
      <button aria-pressed="false" data-t="ok">Klar <b>8</b></button>
      <button aria-pressed="false" data-t="off">Uden åben ordre <b>17</b></button>
      <button aria-pressed="false" data-t="warn">Pris afviger <b>4</b></button>
    </div>
    <span class="ib-strip-sep" aria-hidden="true"></span>
    <button class="ib-strip-b" aria-pressed="false">[tabel-ikon] Fuld tabel</button>
  </div>
</header>
```

Stilen ligger samlet i `proto-indkob.css` fra `.ib-top` til lige før `.ib-bar` (ca. 30 linjer) plus tre linjer under `@media (hover: hover)` og fem under `@media (max-width: 700px)`. De to ikoner er `IcoBack` og `IcoFull` nederst i `IbProto.razor`.

**Knaprækken** er én grå flade (`--raised`, 5px runding, 2px luft; knapperne indeni har 3px, altså 5 minus luften). Knapperne er 28px høje med en klikflade på 44px, 13px tekst, vægt 500, 12px luft i siderne. I hvile er de grå tekst (`--ink-2`) uden flade; den valgte får hvid flade (`--surface`), sort tekst og skyggen `0 0 0 1px rgb(0 0 0 / 0.06), 0 1px 2px rgb(0 0 0 / 0.08)`. Tallet står halvfedt efter ordet. Et tryk giver `scale(0.97)`. Knaprækken har ingen blå: fyldt blå er forbeholdt Frigiv i bunden.

**Filtrene** vælger, hvilke linjer tabellen viser, ét ad gangen:

| Knap | Viser | Tallets farve |
|---|---|---|
| Alle | alle linjer | sort |
| Klar | linjer med åben ordre | grøn (`--tick`) |
| Uden åben ordre | linjer uden åben ordre | rød (`--bad`), som rækkens prik |
| Pris afviger | linjer, hvor stykprisen afviger fra aftaleprisen, eller hvor der ingen aftalepris er | gul (`--warn`) |

- Et filter med 0 linjer vises ikke.
- Valget ligger i adressen (`?f=klar`, `?f=uden`, `?f=pris`), så en genindlæsning beholder det, og et link kan sendes videre.
- Fluebenene røres ikke af filteret. "N af M linjer valgt" og beløbet i bunden gælder altid hele listen.
- Bliver den valgte linje filtreret væk, hopper detaljerne til første viste linje. `↑`/`↓`/`Home`/`End` går kun mellem de viste.
- "Linje 5 af 25" i detaljerne tæller i hele listen, ikke i de viste.
- Knapperne er en gruppe (`role="group"`, "Vis linjer") af knapper med `aria-pressed`.

**Fuld tabel** står sidst i samme række bag en tynd lodret streg. Stregen er der, fordi knappen ikke er et femte filter: filtrene udelukker hinanden, mens Fuld tabel er til eller fra uanset filter. Siden åbner i Delt, så knappen tilbyder den anden visning: i hvile er den grå og detaljerne står fremme; trykket ind (hvid flade, `aria-pressed="true"`) er detaljerne lagt væk, og tabellen har hele bredden med alle kolonner. Et tryk mere bringer Delt tilbage. Visningen ligger i adressen som `?vis=tabel`. Fluebenene, filteret og den valgte linje bliver stående ved skift.

## Skillelinjen

- En 11px bred gribeflade, hvis synlige streg på 1px ligger præcis på rudens kant. Stregen bliver blå, når musen er over den, eller den trækkes.
- **Standardbredden** på detaljerne er `clamp(340px, max(29%, min(552px, 43.5%)), 720px)`: omkring 550px, nok til at de tre pristal står på én række. På store skærme vokser den til 29 % af siden; på små stopper den ved 43,5 %.

  | Skærm | Tabel | Detaljer |
  | --- | --- | --- |
  | 2000px | 1420 | 580 |
  | 1600px | 1048 | 552 |
  | 1270px | 718 | 552 |
  | 1000px | 565 | 435 |

- Trukket står bredden fast i pixels og huskes i `localStorage`. Indtil da følger den vinduet.
- Detaljerne kan ikke blive smallere end 340px, og tabellen ikke smallere end 520px.
- **Dobbeltklik** går tilbage til standarden. Med fokus på linjen flytter `←`/`→` den 16px, og `Home`/`End` går til yderpunkterne.
- Under 900px lægger detaljerne sig under tabellen, og skillelinjen er væk.

Trækket ligger i JavaScript og skriver direkte til `--detail-w` på elementet. En gengivelse i Blazor pr. musebevægelse ville være alt for tungt for noget, der kun er en layoutændring.

## Kolonnestregerne

Hver overskrift slutter med en lodret streg, der kan trækkes: kort (8px fra top og bund) i hvile, fuld højde og blå, når den peges på eller trækkes.

- Varenavn tager den plads, der er tilbage. Derfor styrer stregerne **til venstre** for Varenavn deres egen kolonne, og stregen på Varenavn og dem **til højre** for den styrer kolonnen efter sig. Så følger stregen altid musen.
- Bredderne huskes i `localStorage`, hver for sig i Delt og Tabel.
- En kolonne kan være mellem 44px og 520px. Tabellens `min-width` sættes til summen af de faste kolonner plus 200px til navnet, så den ruller vandret i stedet for at klemme navnet væk.
- Dobbeltklik giver kolonnen sin oprindelige bredde tilbage. `←`/`→` flytter stregen 16px.

## Frigivelsen

En modal, der spørger, viser forløbet og kvitterer i samme boks. Den er 720px bred (`min(720px, 100vw − 32px)`), har 28px luft, 16px hjørner og ingen kant; dybden er tre skygger oven på hinanden. Baggrunden dæmpes med `rgb(18 22 30 / 0.38)`.

```
┌──────────────────────────────────────────────────────────────┐
│ Frigiv 8 linjer til lagersystemet?                           │
│ Linjerne sendes til lagersystemet og føres på de åbne ordrer.│
│ ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ (fremdrift)  │
│ ○ Ordre 61207  2 linjer · 73 stk.              2.317,75 EUR  │
│     5  Lejehus, 2/3-delt …   [Pris −0,65]  45 stk.  1.428,75 │
│     6  Lejehus, 2/3-delt …   [Pris −0,65]  28 stk.    889,00 │
│ ○ Ordre 61388  8 linjer · 447 stk.             5.288,85 EUR  │
│     …                                            (ruller)    │
│ ┌──────────────────────────────────────────────────────────┐ │
│ │ I alt                                     7.606,60 EUR   │ │
│ │ 8 linjer · 520 stk. · 2 ordrer                           │ │
│ └──────────────────────────────────────────────────────────┘ │
│ ⚠ 3 linjer afviger fra aftaleprisen: −27,60 EUR i alt.       │
│                                  [Annullér] [Frigiv 8 linjer]│
└──────────────────────────────────────────────────────────────┘
```

**Tre trin i samme boks**

1. **Spørg.** Overskrift, én linje forklaring, linjerne grupperet pr. ordre, totalen, advarsler og to knapper. Fokus starter på Annullér (`autofocus`), så Enter ikke frigiver ved et uheld.
2. **Frigiver.** Overskriften bliver "Frigiver til lagersystemet…". Hver ordre får en spinner i sin cirkel og hakkes af en ad gangen; bjælken under overskriften følger med, og knappen viser "Ordre 1 af 2…" uden at ændre bredde (`min-width: 148px`). Esc, klik udenfor og begge knapper er døde imens. Når sidste ordre er hakket af, bliver bjælken grøn, og listen står 500 ms, så det sidste flueben ses lande.
3. **Gennemført.** Spørgsmålet toner ud på 150 ms, og kvitteringen står i dets sted: ring og flueben, "Frigivet til lagersystemet", beløbet i 34px, "8 linjer · 520 stk.", og hver ordre med flueben, linjer og delbeløb. Én knap, **Færdig**, som får fokus.

Spørgsmål og kvittering ligger i samme gittercelle (`grid-area: 1 / 1`), så boksen har spørgsmålets størrelse hele vejen og aldrig hopper. Kvitteringen er `visibility: hidden` og `inert`, indtil den skal vises.

**Linjerne pr. ordre**

- Ordrens overskrift: cirkel, "Ordre 61207", "2 linjer · 73 stk." i grå, delbeløbet til højre i fed. Den er `position: sticky`, så den bliver stående, mens dens linjer ruller.
- Hver linje: linjenummer, varenavn (klippes med …), mærket "Pris −0,65" hvis prisen afviger, antal og beløb. Gitter: `20px minmax(0, 1fr) auto 60px 76px`, 13px tekst, 30px høje.
- En linje fordelt på to ordrer står under begge med sin andel.
- Listen ruller selv over `min(42dvh, 348px)`, så totalen og knapperne altid er synlige. Den kan nås med tastaturet (`tabindex="0"`).

**Totalen** står i en grå boks (`--raised`, 12px hjørner) lige over knapperne: "I alt" og "8 linjer · 520 stk. · 2 ordrer" til venstre, beløbet til højre i 28px, halvfed, med "EUR" i 14px grå. Det er det største i boksen, fordi det er tallet, man siger ja til.

**Advarsler og fejl**

- Gul linje med trekant: "3 linjer afviger fra aftaleprisen: −27,60 EUR i alt." og, hvis valgt, "N linjer har ingen åben ordre at blive ført på."
- Fejl: rød boks over knapperne, "Lagersystemet svarede ikke. Ingen linjer er frigivet.", og knappen hedder "Prøv igen". Fejlen står i modalen (`role="alert"`), ikke i en toast.

**Teknik**

- Et rigtigt `<dialog>` åbnet med `showModal()`: det holder fokus inde og gør resten af siden utilgængelig. Blazor kan ikke kalde `showModal()`, så scriptet har `dialog(el, open)`.
- Esc og klik på baggrunden lukker ikke selv. Scriptet standser `cancel` og trykker i stedet på modalens egen udgang (`[data-esc]`), så Blazor bestemmer, og intet lukker under frigivelsen.
- Under frigivelsen har knapperne `aria-disabled="true"` og ikke `disabled`, så fokus ikke falder ud af modalen.
- Ind og ud er `transition` med `@starting-style` og `allow-discrete` på `display` og `overlay`. Ældre browsere åbner og lukker uden bevægelse.

## Bevægelse

| Hvad | Hvordan | Hvornår |
| --- | --- | --- |
| Flueben | Kassen farves på 120 ms; hakket tegnes på 180 ms med 60 ms forsinkelse (`stroke-dashoffset`) | Hver gang |
| Ordre foldes ud | Pilen drejer 90° (150 ms), og linjerne åbner i højden (200 ms, `--ease-out`) | Klik på en ordre i detaljerne |
| Skift til Delt | Detaljeruden glider 24px ind fra højre og toner frem, 320 ms | Kun efter tryk på knappen |
| Skift til Tabel | De ekstra kolonner glider 8px ind fra venstre, 300 ms, forskudt 20 ms pr. kolonne | Kun efter tryk på knappen |
| Ny linje valgt med mus | Detaljernes indhold toner ind og kommer 8px nedefra eller oppefra, alt efter om linjen ligger længere nede eller oppe, 200 ms | Kun ved klik |
| Ny linje valgt med piletaster | Ingen bevægelse | – |
| Kontakten | Knoppen glider 14px, 180 ms | Hver gang |
| Statusboblen | Toner frem og vokser fra 0,96 på 140 ms efter 250 ms; forsvinder på 80 ms | Mus over ikonet |
| Modalen ind og ud | Vokser fra 0,96 og toner frem på 220 ms; ud på 150 ms. Baggrunden toner med | Åbn og luk |
| Ordre hakkes af | Cirklen fyldes grøn og popper fra 0,8 på 300 ms; hakket tegnes på 260 ms. Bjælken vokser med `scaleX` over 800 ms | Under frigivelsen, én ordre ad gangen |
| Kvitteringen | Grøn skive vokser fra 0,8 (400 ms), ringen tegnes rundt (550 ms), hakket tegnes (320 ms efter 380 ms), én ring breder sig ud (700 ms efter 520 ms), og overskrift, beløb, linje og ordreliste kommer 8px nedefra, forskudt 60 ms | Én gang, når frigivelsen er gået igennem |

Kvitteringen er sidens eneste pynt. Den er sjælden og fortjent, så den må fylde; alt andet er kort.

Alt bruger `cubic-bezier(0.19, 1, 0.22, 1)` og flytter kun `transform` og `opacity` (ring og hak tegnes med `stroke-dashoffset`). Intet bevæger sig ved indlæsning. Med reduceret bevægelse slået til i systemet toner tingene kun frem uden at flytte sig.

## Tastatur og skærmlæsere

- I Delt er varenavnet en knap. `↑`/`↓` flytter den valgte linje, og `Home`/`End` går til første og sidste.
- Fluebenet er en rigtig `<input type="checkbox">` med en klikflade på 44px og navnet "Tag linje 5 med: …".
- Kontakten er en `<input type="checkbox" role="switch">`.
- Skillelinjen og kolonnestregerne har `role="separator"`, `tabindex="0"` og et navn ("Juster bredden på Varenr.").
- Status er aldrig farve alene: ikonets form skifter (fyldt prik over for tom ring), og ordene står i `aria-label` og i detaljerne.

## Faldgruber fundet undervejs

- **Samme `@key` i to grene.** Antal-overskriften stod først i både `@if` og `else` med samme nøgle. Ved skift fra Tabel til Delt mistede den sine attributter og dermed sin bredde. En overskrift, der findes i begge visninger, skal stå ét sted.
- **Stregen skal blive inde i sin egen overskrift.** Stak den 5px ud over kanten, blev den dækket af næste overskrift, og halvdelen af gribefladen virkede ikke.
- **`overflow: hidden` på cellen klipper klikfladen.** Flueben- og statuscellen har `overflow: visible`.
- **Skillelinjen skal kobles på igen**, hver gang Delt kommer tilbage, fordi elementet er nyt. Kolonnestregerne lytter på tabellen og kobles kun på én gang.

## Forkastet

- **Liste, Én ad gangen, Det der mangler**: tre andre retninger fra første runde. Delt blev valgt, fordi tabellen bevarer overblikket, mens detaljerne har plads til pris og ordrer.
- **To knapper, Delt og Tabel, ved siden af hinanden**: erstattet af én knap, der trykkes ind.
- **Toplinjen med tre indrammede kasser** (tilbageknap, tæller med bjælke, DATA-mærke): kasserne konkurrerede med leverandørens navn, og antallet stod to gange.
- **Tallene som ren tekst** ("25 linjer · 8 klar · 17 uden åben ordre"), **som tre store tal til højre**, **som farvede piller** og **som en tofarvet fordelingsbjælke**: alle viste tallene, men ingen kunne bruges til noget. Som filterknapper gør de begge dele.
- **Grøn streg langs toplinjens underkant**, der viste andelen af klare linjer: den stod uforklaret og gentog tallet "Klar".
- **Brødkrumme på sin egen linje over navnet**: kostede en ekstra række (79px mod 52px). Stien står nu på samme række som titlen.
- **Leverandøren som titel og listens navn i gråt bagefter**: det grå navn stod uforklaret. Siden er en liste, så listens navn er titlen.
- **Tilbage som pil alene**, **som grå knap med kant**, **som lyseblå knap**, **som hvid knap med skygge** og **som sort knap**: pilen blev overset, og knapperne blev tungere end titlen. Blå tekst med pil er tydelig nok og vejer mindst.
- **Navnene i to linjer**, **med små ord over ("Leverandør", "Liste")** og **listens navn i et gråt mærke**: fravalgt for stien, som forklarer forholdet uden ekstra ord.
- **Ordrernes linjer altid foldet ud**: en ordre med otte linjer skubbede "Udestående" ud af syne.
- **Én ordre åben ad gangen** (i rammer), **kun den valgte linje med "Vis 7 andre"** og **rullemenu til at vælge ordre**: alle skjulte noget, man ville se, eller kostede et klik for meget ved to ordrer. Fold ud lader én selv vælge.
- **Runde hjørner på 7–9px** i toplinjen: ændret til 5px og 3px, så knapperne står mere firkantede.
- **Knappen "Delt visning", trykket ind fra start**: en knap, der er valgt, når siden åbner, lignede et aktivt filter. Den er vendt om til "Fuld tabel", som er sluppet fra start.
- **Delt visning som blå knap for sig selv til højre**, **som ikon alene** og **som kontakt**: den blå konkurrerede med Frigiv, ikonet alene krævede, at man kendte det, og kontakten ville være den anden på samme skærm. Nu står den fladt i knaprækken, vendt om til "Fuld tabel".
- **Status som farvede piller med tekst**: 17 røde piller i træk overdøvede alt andet.
- **Status som ikon og tekst i Delt**, og **ikonet foran varenavnet uden egen kolonne**: fravalgt for ikonet alene i en smal kolonne. Der er kun to statusser, rækken er farvet, og detaljerne skriver grunden ud.
- **Lyserød baggrund på hele rækken som eneste signal** (den oprindelige tabel): nu er farven svagere og følges af ikonet.
- **Grøn boks "Prisen er som aftalt"** i detaljerne: det almindelige tilfælde skal ikke råbe. Forskel er nu et tredje tal.
- **Ordrer som `61207 (45), 61388 (15)`**: parentesen krævede, at man vidste, hvad den betød.
- **Enheden gentaget i hver celle**: flyttet til overskriften.
- **Fast bredde på detaljerne (440px, senere 29 %)**: erstattet af reglen ovenfor, så små skærme også får plads til pristallene.
- **Frigivelse uden modal** (spørgsmålet åbner over knappen, rækkerne lyser grønt op): hurtigst, men for let at overse, at noget stort lige skete.
- **Hold knappen nede i ét sekund**, med grøn, der breder sig over hele boksen: forhindrer vaneklik, men er langsommere hver gang, og et almindeligt klik gør ingenting.
- **Kvittering alene** (tabel med tal, så ring og flueben): viste ikke, hvad der skete, mens man ventede.
- **Forløb alene** (ordrerne hakkes af, overskriften skifter): manglede et tydeligt øjeblik, hvor det er slut.
- **Modal på 440px med ordrerne som to linjer**: for lidt at sige ja til. Den blev 620px og så 720px, med linjerne under hver ordre.
- **Totalen som sidste række i en tabel**: den druknede. Nu har den sin egen boks og den største skrift.

## Antagelser, der ikke er bekræftet

- Fluebenet betyder "linjen sendes med", og linjer uden åben ordre må gerne vælges.
- "Pris afviger" er mit tilvalg og ikke bestilt. Det tæller også linjer uden aftalepris med.
- Leverandørens og listens navn er taget fra et skærmbillede af den rigtige side. At teksten efter "DATA" dér er listens navn, er et gæt.
- Tabellen under hver ordre viser linjer fra *denne liste*. Skulle den vise ordrens egne linjer fra lagersystemet, findes de data ikke i prototypen.
- Der er ingen "vælg alle viste": om filteret også skal kunne bruges til at sætte flueben, er ikke afgjort.
- Stykprisen er i samme valuta som aftaleprisen.
- "Udestående" er det samlede åbne antal på varen på tværs af ordrer.
- Frigivelsen er en ventetid i prototypen (0,8 sekunder pr. ordre), ikke et kald. At lagersystemet svarer pr. ordre, er et gæt; svarer det kun én gang for det hele, er trinene pynt og bør erstattes af én spinner.
- "Føres på de åbne ordrer" er et gæt på, hvad frigivelsen gør. Modalen siger intet om, hvorvidt den kan fortrydes.
- Linjer uden åben ordre vises kun som en advarsel i modalen, ikke i listen, og deres beløb tæller med i totalen, men ikke i noget delbeløb.
- Sortering på kolonnerne er ikke lavet.
