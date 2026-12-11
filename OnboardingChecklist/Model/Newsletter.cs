namespace OnboardingChecklist.Model;

/// What makes a send-out a newsletter. It is the same send-out as a price
/// mail — recipients, a letter per language, a way out — with one step more:
/// which product groups it is about, and up to which quarter. Those two
/// choices narrow a list of news, and what they leave is both what the step
/// shows and what the mail carries under its letter.
///
/// The news here is made up, as the marketing lists are. A real build asks
/// the system that holds it; the two choices and what they do stay the same.
public static class Newsletter
{
    public record Item(string Group, int Quarter, string Text);

    /// True while the draft is a newsletter. There is one draft at a time, so
    /// there is one of these: set when the draft is started, cleared with it.
    public static bool Active { get; set; }

    public static readonly string[] Groups = ["Lager", "Fragt", "Licenser", "Support", "Implementering", "Vedligehold"];

    /// Quarter counts from the first one that can be chosen: 0 is the quarter
    /// after the one we are in.
    public static readonly Item[] Items =
    [
        new("Lager", 0, "Palleplads får ny pris pr. måned fra 1. januar"),
        new("Lager", 1, "Den nye hal i Taulov åbner for indlagring"),
        new("Lager", 3, "Modtagelsen holder julelukket uge 52"),
        new("Fragt", 0, "Brændstoftillægget justeres"),
        new("Fragt", 0, "Ny rute til Norge to gange om ugen"),
        new("Fragt", 2, "Sommerkøreplan i uge 28–31"),
        new("Licenser", 0, "Prisen pr. bruger reguleres med 2,5 %"),
        new("Licenser", 1, "Ny pakke til under ti brugere"),
        new("Support", 1, "Åbningstiden udvides til kl. 18"),
        new("Support", 2, "Dansk og svensk telefonsupport samles"),
        new("Implementering", 0, "Fase 1 kan nu bookes til marts"),
        new("Implementering", 2, "Fast pris på standardopsætning"),
        new("Vedligehold", 1, "Månedlig service får nyt tjekskema"),
        new("Vedligehold", 3, "Årsgennemgang kan bookes fra oktober"),
    ];

    // ---- the two choices ----

    /// Nothing is chosen for you: which groups a newsletter is about is the
    /// one thing here that has no usual answer.
    private static readonly HashSet<string> chosen = [];

    /// The last quarter that is with. Everything from the first up to and
    /// including it comes along, so the period can never have a hole in it.
    public static int End { get; set; }

    public const int Quarters = 4;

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
    public static bool Untouched => chosen.Count == 0 && End == 0;

    public static void Reset()
    {
        Active = false;
        chosen.Clear();
        End = 0;
    }

    /// What the choices leave: the news the step lists, and the news that is sent.
    public static Item[] Shown => [.. Items.Where(i => i.Quarter <= End && chosen.Contains(i.Group)).OrderBy(i => i.Quarter)];

    /// How much a group would bring in the chosen quarters, chosen or not —
    /// the number that says whether ticking it is worth anything.
    public static int In(string group) => Items.Count(i => i.Quarter <= End && i.Group == group);

    /// How much a quarter holds for the chosen groups — and before any group
    /// is chosen, how much it holds at all, so the track never opens on four
    /// times "nothing".
    public static int InQuarter(int quarter) =>
        Items.Count(i => i.Quarter == quarter && (chosen.Count == 0 || chosen.Contains(i.Group)));

    // ---- quarters ----
    // The four that follow the one we are in. The app runs with invariant
    // culture, so the Danish month names are written out here.

    private static readonly string[] Months = ["jan.", "feb.", "mar.", "apr.", "maj", "jun.", "jul.", "aug.", "sep.", "okt.", "nov.", "dec."];

    private static DateTime First =>
        new DateTime(DateTime.Today.Year, (DateTime.Today.Month - 1) / 3 * 3 + 1, 1).AddMonths(3);

    public static DateTime Start(int quarter) => First.AddMonths(3 * quarter);

    /// "Q1"
    public static string Name(int quarter) => $"Q{(Start(quarter).Month - 1) / 3 + 1}";

    /// "jan.–mar. 2027"
    public static string MonthsOf(int quarter) =>
        $"{Months[Start(quarter).Month - 1]}–{Months[Start(quarter).AddMonths(2).Month - 1]} {Start(quarter).Year}";

    /// "Q1 2027", "Q1–Q3 2027", or with a year on each end when it crosses one.
    public static string Span =>
        End == 0 ? $"{Name(0)} {Start(0).Year}"
        : Start(0).Year == Start(End).Year ? $"{Name(0)}–{Name(End)} {Start(End).Year}"
        : $"{Name(0)} {Start(0).Year} – {Name(End)} {Start(End).Year}";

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
        "Vælg produktgrupper og kvartaler. Listen nedenfor er det, der kommer med i brevet.");

    private static TaskDef[]? four;

    /// A newsletter's steps: the send-out's own, with this one after the
    /// recipients. Who it goes to comes first because it does for a price
    /// mail; what it says comes after what it is about.
    public static TaskDef[] Steps(TaskDef[] steps) =>
        !Active ? steps : four ??= [steps[0], Step, .. steps[1..]];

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
