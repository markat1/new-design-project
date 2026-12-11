namespace OnboardingChecklist.Model;

public enum AppPage { Sent, Quote, Newsletter }

/// Which top-level page the side menu is on. Separate from MailDraft so
/// the step flow's own state doesn't get tangled up with app navigation.
public class AppState
{
    public AppPage Page { get; set; } = AppPage.Sent;

    /// The page the one draft is written on, which depends on what it is.
    public AppPage DraftPage => Newsletter.Active ? AppPage.Newsletter : AppPage.Quote;

    /// Set when a quote has just been sent, so the list opens on it instead of
    /// leaving the reader to find the row themselves.
    public string? SelectOnArrival { get; set; }
}
