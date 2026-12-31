namespace Tactics.Presentation.Story;

/// <summary>
/// The card at the end of a chapter (overworld 5d default 13), worded from <see cref="Tactics.Game.TacticsHostView.Chapter"/>
/// ("Chapter I · The Ashen Ford"), for the TV to draw full screen over the world while it shows.
/// </summary>
/// <param name="Kicker">The small line over it: "The end of".</param>
/// <param name="Chapter">"Chapter I".</param>
/// <param name="Title">The arc's title, or empty if the server sent none.</param>
public sealed record ChapterCard(string Kicker, string Chapter, string Title, string? Text = null, string? Region = null)
{
    /// <summary>The card for the server's <paramref name="chapter"/>, or null with none showing.</summary>
    public static ChapterCard? Of(string? chapter, Tactics.Game.ChapterTeaserView? teaser = null)
    {
        if (teaser is not null)
            return new ChapterCard("Next time", teaser.Chapter, teaser.Title, teaser.Text, teaser.Region);
        if (string.IsNullOrWhiteSpace(chapter))
            return null;
        var parts = chapter.Split(" · ", 2, StringSplitOptions.TrimEntries);
        return new ChapterCard("The end of", parts[0], parts.Length > 1 ? parts[1] : "");
    }
}
