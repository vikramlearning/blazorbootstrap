namespace BlazorBootstrap.Demo.RCL.Components.Pages.Home;

/// <summary>
/// One quote from a developer, taken as written from the project's public GitHub issues and discussions.
/// </summary>
/// <param name="Text">The quote as written; "…" marks text that was left out.</param>
/// <param name="Author">The author's GitHub login.</param>
/// <param name="Kind">Where it was said: "Issue", "Issue comment", "Discussion" and so on.</param>
/// <param name="Date">When it was said.</param>
/// <param name="Url">The comment, issue or discussion on GitHub.</param>
/// <param name="Picture">The author's GitHub profile picture, a copy stored in <c>wwwroot/images/quotes</c>.</param>
public sealed record HomeQuote(string Text, string Author, string Kind, DateOnly Date, string Url, string Picture)
{
    /// <summary>
    /// The author's GitHub profile page.
    /// </summary>
    public string ProfileUrl => $"https://github.com/{Author}";

    /// <summary>
    /// The stored picture's URL, served by the demo RCL so the page makes no request to GitHub.
    /// </summary>
    public string PictureUrl => $"_content/BlazorBootstrap.Demo.RCL/images/quotes/{Picture}";
}

/// <summary>
/// The quotes the home page's "What developers say" section shows, in display order (work item 26121101, D-009).
/// The first <see cref="FeaturedCount" /> are always shown; the rest open with "Show all".
/// To remove a quote at its author's request, delete its entry here and its picture in <c>wwwroot/images/quotes</c>.
/// </summary>
public static class HomeQuotes
{
    #region Fields and Constants

    /// <summary>
    /// How many quotes the home page shows before "Show all".
    /// </summary>
    public const int FeaturedCount = 3;

    /// <summary>
    /// Every published quote, in display order.
    /// </summary>
    public static readonly IReadOnlyList<HomeQuote> All = new HomeQuote[]
    {
        new("First of all, I appreciate your work on this library, it's quickly become my favorite go-to.", "thatplatypus", "Issue", new DateOnly(2024, 4, 24), "https://github.com/vikramlearning/blazorbootstrap/issues/688", "thatplatypus.png"),
        new("Many thanks Vikram, The professionalism and speed of the fix is most impressive.", "BrianBCC", "Issue comment", new DateOnly(2024, 3, 15), "https://github.com/vikramlearning/blazorbootstrap/issues/606#issuecomment-1999263691", "brianbcc.png"),
        new("I'm very impressed with the BlazorBootstrap component library. It's truly awesome!", "Sharafudeen", "Discussion", new DateOnly(2026, 12, 4), "https://github.com/vikramlearning/blazorbootstrap/discussions/1431", "sharafudeen.png"),
        new("We are using the project and it is tremendously helpful. I'd love to volunteer some time to review & contribute to some to PR's if it would be helpful.", "pwelp", "Discussion", new DateOnly(2026, 2, 17), "https://github.com/vikramlearning/blazorbootstrap/discussions/1249", "pwelp.jpg"),
        new("We've been using Blazor.Bootstrap at our company for a while … We'd be happy to give this back.", "mhspelt", "Discussion", new DateOnly(2024, 8, 1), "https://github.com/vikramlearning/blazorbootstrap/discussions/825", "mhspelt.png"),
        new("I see you've got DarkMode support now in 3.1.0. This is awesome, thank you so much. Looking forward to getting this installed on our system.", "talanw", "Issue comment", new DateOnly(2024, 10, 22), "https://github.com/vikramlearning/blazorbootstrap/issues/564#issuecomment-2428813286", "talanw.png"),
        new("This is a beautiful component suite! … Many thanks", "Duelbat", "Issue", new DateOnly(2023, 3, 15), "https://github.com/vikramlearning/blazorbootstrap/issues/164", "duelbat.png"),
        new("Great work! Thanks for adding the feature! Looks perfect now!", "stinus", "Issue comment", new DateOnly(2023, 11, 1), "https://github.com/vikramlearning/blazorbootstrap/issues/171#issuecomment-1789349504", "stinus.png"),
        new("I think all the components are great, thank you very much for your great contribution.", "Malori331977", "Discussion comment", new DateOnly(2024, 2, 1), "https://github.com/vikramlearning/blazorbootstrap/discussions/524#discussioncomment-8336361", "malori331977.png"),
        new("…it works as described, great project I love it . Merry Christmas", "iron-dom", "Issue comment", new DateOnly(2023, 12, 21), "https://github.com/vikramlearning/blazorbootstrap/issues/454#issuecomment-1866207095", "iron-dom.jpg"),
        new("I like your project which I use in complement of MudBlazor because I prefer the ChartJs charts. I hope this project will go as far as it can ! Good work and continue like this !", "Eagleleader", "Discussion comment", new DateOnly(2024, 8, 6), "https://github.com/vikramlearning/blazorbootstrap/discussions/823#discussioncomment-10251208", "eagleleader.jpg"),
        new("…our benefactors and creators of this beautiful project \"BlazorBootstrap\"… I remain confident in those who have already done so much work…", "MaMon1963", "Issue comment", new DateOnly(2025, 5, 20), "https://github.com/vikramlearning/blazorbootstrap/issues/1026#issuecomment-2895829706", "mamon1963.png"),
        new("Hello Vikram, I love Blazor and Blazor Bootstrap!!!", "raski66-git", "Discussion comment", new DateOnly(2024, 11, 12), "https://github.com/vikramlearning/blazorbootstrap/discussions/894#discussioncomment-11227798", "raski66-git.png"),
        new("First off, gvreddy04, Thank you for such an awesome library! You rock.", "robinexcalibur", "Discussion comment", new DateOnly(2024, 9, 16), "https://github.com/vikramlearning/blazorbootstrap/discussions/779#discussioncomment-10661233", "robinexcalibur.png"),
        new("Your work on this library is awesome, thank you for it !", "rjaud49", "Discussion", new DateOnly(2023, 2, 17), "https://github.com/vikramlearning/blazorbootstrap/discussions/154", "rjaud49.png"),
        new("…Thanks for creating this awesome framework!", "tim-rue", "Issue", new DateOnly(2023, 9, 14), "https://github.com/vikramlearning/blazorbootstrap/issues/355", "tim-rue.png"),
        new("First, thank you for this great library. It really helps a lot.", "digitalsigi", "Issue", new DateOnly(2026, 3, 27), "https://github.com/vikramlearning/blazorbootstrap/issues/1278", "digitalsigi.png"),
        new("Awesome work Vikram, Congratulations!", "ecospecifier", "Discussion comment", new DateOnly(2024, 11, 10), "https://github.com/vikramlearning/blazorbootstrap/discussions/927#discussioncomment-11205563", "ecospecifier.jpg"),
        new("Thanks Vikram, sterling work.", "curtic00", "Discussion comment", new DateOnly(2024, 11, 11), "https://github.com/vikramlearning/blazorbootstrap/discussions/894#discussioncomment-11214111", "curtic00.png"),
        new("Thank you for your awesome library!", "marcominerva", "Discussion", new DateOnly(2025, 2, 20), "https://github.com/vikramlearning/blazorbootstrap/discussions/1047", "marcominerva.png"),
    };

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// The quotes shown before "Show all".
    /// </summary>
    public static IEnumerable<HomeQuote> Featured => All.Take(FeaturedCount);

    /// <summary>
    /// The quotes "Show all" reveals.
    /// </summary>
    public static IEnumerable<HomeQuote> More => All.Skip(FeaturedCount);

    #endregion
}
