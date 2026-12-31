using ArcBox.Host.Shell;
using Godot;
using Tactics.Presentation.Story;

namespace ArcBox.Host.Games.Tactics;

/// <summary>The card at the end of a chapter (5d default 13): the world dimmed nearly to black, and the chapter's end in the middle.</summary>
public sealed partial class ChapterBoard : Control
{
    private readonly Label _kicker;
    private readonly Label _chapter;
    private readonly Label _title;
    private readonly Label _teaser;
    private readonly TextureRect _art;
    private readonly ColorRect _dim;
    private readonly string _packRoot;
    private readonly Control _words;
    private ChapterCard? _shown;

    public ChapterBoard(string packRoot)
    {
        _packRoot = packRoot;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        _art = new TextureRect { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered, MouseFilter = MouseFilterEnum.Ignore };
        _art.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_art);
        _dim = new ColorRect { MouseFilter = MouseFilterEnum.Ignore };
        _dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_dim);

        _kicker = TvText.Meta("", 24, HudLayer.Muted);
        _chapter = StoryArt.Text("", ArcTheme.Spaced("Black", 12), 110, HudLayer.Gold);
        _title = StoryArt.Text("", ArcTheme.Spaced("Bold", 4), 44, HudLayer.Ink);
        _teaser = StoryArt.Text("", ArcTheme.Spaced("Bold", 1), 30, HudLayer.Ink);
        foreach (var label in new[] { _kicker, _chapter, _title, _teaser })
        {
            label.HorizontalAlignment = HorizontalAlignment.Center;
        }
        _words = ArcTheme.VBox(10, _kicker, _chapter, _title, _teaser);
        AddChild(_words);
        Visible = false;
    }

    /// <summary>Shows <paramref name="card"/>, or hides it for null.</summary>
    public void Show(ChapterCard? card)
    {
        if (card == _shown)
        {
            return;
        }
        _shown = card;
        Visible = card is not null;
        _art.Texture = CardArt(card?.Region);
        _dim.Color = new Color(0.01f, 0.01f, 0.03f, _art.Texture is null ? 0.82f : 0.50f);
        if (card is null)
        {
            return;
        }
        _kicker.Text = card.Kicker.ToUpperInvariant();
        _chapter.Text = card.Chapter.ToUpperInvariant();
        _title.Text = card.Title;
        _teaser.Text = card.Text ?? "";
        _teaser.Visible = card.Text is not null;
        _words.Size = new Vector2(StoryArt.Layout.X, _words.GetCombinedMinimumSize().Y);
        _words.Position = new Vector2(0, (StoryArt.Layout.Y - _words.Size.Y) / 2);
    }

    private Texture2D? CardArt(string? region)
    {
        if (string.IsNullOrEmpty(region) || region != System.IO.Path.GetFileName(region)) return null;
        var path = System.IO.Path.Combine(_packRoot, "chapters", region + ".png");
        if (!System.IO.File.Exists(path)) return null;
        using var image = Image.LoadFromFile(path);
        return image is not null && !image.IsEmpty() ? ImageTexture.CreateFromImage(image) : null;
    }
}
