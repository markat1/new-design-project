namespace OnboardingChecklist.Model;

/// What makes a send-out a newsletter. It is the same send-out as a price
/// mail — recipients, a letter per language, a way out — with one step more:
/// which product groups it is about, and for which period. Those two
/// choices narrow a list of news, and what they leave is both what the step
/// shows and what the mail carries under its letter.
///
/// The news here is made up, as the marketing lists are. A real build asks
/// the system that holds it; the two choices and what they do stay the same.
public static class Newsletter
{
    /// Month counts from the first one that can be chosen: 0 is the first
    /// month of the quarter after the one we are in.
    public record Item(string Group, int Month, string Text)
    {
        public int Quarter => Month / 3;
    }

    /// True while the draft is a newsletter. There is one draft at a time, so
    /// there is one of these: set when the draft is started, cleared with it.
    public static bool Active { get; set; }

    public static readonly string[] Groups = ["Lager", "Fragt", "Licenser", "Support", "Implementering", "Vedligehold"];

    public static readonly Item[] Items =
    [
        new("Lager", 0, "Palleplads får ny pris pr. måned fra 1. januar"),
        new("Lager", 4, "Den nye hal i Taulov åbner for indlagring"),
        new("Lager", 11, "Modtagelsen holder julelukket uge 52"),
        new("Fragt", 0, "Brændstoftillægget justeres"),
        new("Fragt", 1, "Ny rute til Norge to gange om ugen"),
        new("Fragt", 6, "Sommerkøreplan i uge 28–31"),
        new("Licenser", 2, "Prisen pr. bruger reguleres med 2,5 %"),
        new("Licenser", 3, "Ny pakke til under ti brugere"),
        new("Support", 5, "Åbningstiden udvides til kl. 18"),
        new("Support", 8, "Dansk og svensk telefonsupport samles"),
        new("Implementering", 2, "Fase 1 kan nu bookes til marts"),
        new("Implementering", 7, "Fast pris på standardopsætning"),
        new("Vedligehold", 4, "Månedlig service får nyt tjekskema"),
        new("Vedligehold", 9, "Årsgennemgang kan bookes fra oktober"),
    ];

    // ---- the two choices ----

    /// Nothing is chosen for you: which groups a newsletter is about is the
    /// one thing here that has no usual answer.
    private static readonly HashSet<string> chosen = [];

    /// The period, as its first and last month. That is the whole answer:
    /// the quarters above the two fields are a faster way to fill them in,
    /// not a second answer beside them.
    public static int From { get; private set; }
    public static int To { get; private set; } = 2;

    public const int Quarters = 4;
    public const int MonthCount = Quarters * 3;

    /// Moving one end past the other takes the other along, so the period
    /// is never backwards and there is nothing to report as wrong.
    public static void SetFrom(int month)
    {
        From = Math.Clamp(month, 0, MonthCount - 1);
        if (To < From) To = From;
    }

    public static void SetTo(int month)
    {
        To = Math.Clamp(month, 0, MonthCount - 1);
        if (From > To) From = To;
    }

    /// A press on a quarter. One quarter chosen and another pressed: the
    /// period runs from the one to the other. Anything else: that quarter
    /// alone. So one press is a quarter and two are a stretch of them.
    public static void PickQuarter(int quarter)
    {
        var single = From % 3 == 0 && To == From + 2 ? From / 3 : -1;
        if (single >= 0 && single != quarter)
        {
            From = Math.Min(single, quarter) * 3;
            To = Math.Max(single, quarter) * 3 + 2;
        }
        else
        {
            From = quarter * 3;
            To = quarter * 3 + 2;
        }
    }

    /// 2 when the whole quarter is inside the period, 1 when part of it is, 0 when none.
    public static int Covers(int quarter) =>
        From <= quarter * 3 && To >= quarter * 3 + 2 ? 2
        : To >= quarter * 3 && From <= quarter * 3 + 2 ? 1 : 0;

    private static bool Inside(Item item) => item.Month >= From && item.Month <= To;

    public static bool Has(string group) => chosen.Contains(group);

    public static int Count => chosen.Count;

    public static void Toggle(string group)
    {
        if (!chosen.Remove(group)) chosen.Add(group);
    }

    public static void All(bool on)
    {
        chosen.Clear();
        if (on) foreach (var group in Groups) chosen.Add(group);
    }

    public static bool Done => chosen.Count > 0;

    public const string Problem = "Vælg mindst én produktgruppe.";

    /// As it was when the draft was started, so starting over loses nothing.
    public static bool Untouched => chosen.Count == 0 && From == 0 && To == 2;

    public static void Reset()
    {
        Active = false;
        chosen.Clear();
        From = 0;
        To = 2;
    }

    /// What the choices leave: the news the step lists, and the news that is sent.
    public static Item[] Shown => [.. Items.Where(i => Inside(i) && chosen.Contains(i.Group)).OrderBy(i => i.Month)];

    /// How much a group would bring in the chosen period, chosen or not —
    /// the number that says whether ticking it is worth anything.
    public static int In(string group) => Items.Count(i => Inside(i) && i.Group == group);

    /// How much a quarter holds for the chosen groups — and before any group
    /// is chosen, how much it holds at all, so the track never opens on four
    /// times "nothing".
    public static int InQuarter(int quarter) =>
        Items.Count(i => i.Quarter == quarter && (chosen.Count == 0 || chosen.Contains(i.Group)));

    // ---- months and quarters ----
    // The twelve months of the four quarters that follow the one we are in.
    // The app runs with invariant culture, so the Danish month names are
    // written out here.

    private static readonly string[] Months = ["jan.", "feb.", "mar.", "apr.", "maj", "jun.", "jul.", "aug.", "sep.", "okt.", "nov.", "dec."];

    private static DateTime First =>
        new DateTime(DateTime.Today.Year, (DateTime.Today.Month - 1) / 3 * 3 + 1, 1).AddMonths(3);

    public static DateTime MonthStart(int month) => First.AddMonths(month);

    /// "jan."
    public static string MonthShort(int month) => Months[MonthStart(month).Month - 1];

    /// "jan. 2027"
    public static string MonthName(int month) => $"{MonthShort(month)} {MonthStart(month).Year}";

    /// "Q1"
    public static string Name(int quarter) => $"Q{(MonthStart(quarter * 3).Month - 1) / 3 + 1}";

    /// "jan.–mar. 2027"
    public static string MonthsOf(int quarter) =>
        $"{MonthShort(quarter * 3)}–{MonthShort(quarter * 3 + 2)} {MonthStart(quarter * 3).Year}";

    /// The period in the fewest words that are still true: "Q1 2027" or
    /// "Q1–Q3 2027" when it is whole quarters, "feb.–aug. 2027" when it is
    /// not, and a year on each end when it crosses one.
    public static string Span
    {
        get
        {
            var whole = From % 3 == 0 && To % 3 == 2;
            var (a, b) = whole ? (Name(From / 3), Name(To / 3)) : (MonthShort(From), MonthShort(To));
            var (y1, y2) = (MonthStart(From).Year, MonthStart(To).Year);
            return a == b && y1 == y2 ? $"{a} {y1}"
                : y1 == y2 ? $"{a}–{b} {y2}"
                : $"{a} {y1} – {b} {y2}";
        }
    }

    /// "Lager, Fragt" — and past two, "Lager, Fragt +2", so it fits a line in the side menu.
    public static string GroupsText
    {
        get
        {
            var names = Groups.Where(chosen.Contains).ToList();
            return names.Count <= 2 ? string.Join(", ", names) : $"{names[0]}, {names[1]} +{names.Count - 2}";
        }
    }

    /// The step's line in the side menu.
    public static string? Summary => chosen.Count == 0 ? null : $"{GroupsText} · {Span}";

    public static string Tally(int n) => n == 1 ? "1 nyhed" : $"{n} nyheder";

    // ---- the step ----

    public const string StepKey = "content";

    private static readonly TaskDef Step = new(StepKey, "Indhold", true,
        "Hvad skal nyhedsbrevet handle om?",
        "Vælg en periode og de produktgrupper, det gælder. Listen nedenfor er det, der kommer med i brevet.");

    private static TaskDef[]? four;

    /// A newsletter's steps: this one, then the send-out's own. It comes
    /// first because it is the one thing a price mail does not have: started
    /// on the recipients, a newsletter looked like a price mail.
    public static TaskDef[] Steps(TaskDef[] steps) =>
        !Active ? steps : four ??= [Step, .. steps];

    // ---- the letters ----
    // A newsletter starts from its own three letters, not from the price mail's.

    private static readonly Template[] Letters =
    [
        new(Templates.Da, "Dansk", "Nyt fra os i 2027",
            """
            Hej {navn}

            Her er det nye hos os de kommende kvartaler, samlet til {firma}. Jeres prisliste er vedhæftet som altid.

            Venlig hilsen
            """),

        new(Templates.Sv, "Svensk", "Nytt från oss 2027",
            """
            Hej {navn}

            Här är det som är nytt hos oss de kommande kvartalen, samlat till {firma}. Er prislista är bifogad som vanligt.

            Vänliga hälsningar
            """),

        new(Templates.En, "Engelsk", "What is new from us in 2027",
            """
            Hi {navn}

            Here is what is new with us over the coming quarters, gathered for {firma}. Your price sheet is attached as always.

            Kind regards
            """),
    ];

    public static Template Letter(string lang) => Letters.FirstOrDefault(t => t.Code == lang) ?? Letters[^1];

    // ---- what went out ----
    // Copied at send time under the send-out's number, like the sheet lines
    // and the letters: what was sent stays what was sent.

    private static readonly Dictionary<string, (Item[] Items, string Span)> sent = [];

    public static void Keep(string reference)
    {
        if (Active) sent[reference] = (Shown, Span);
    }

    public static (Item[] Items, string Span)? Kept(string reference) =>
        sent.TryGetValue(reference, out var kept) ? kept : null;
}
