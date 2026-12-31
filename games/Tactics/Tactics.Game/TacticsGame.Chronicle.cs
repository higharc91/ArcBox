using System.Collections.Immutable;
using System.Text.Json;
using ArcBox.Sdk;
using Tactics.Logic;

namespace Tactics.Game;

public sealed partial class TacticsGame
{
    private sealed record StorySummary(string Id, string Title, ImmutableArray<ChronicleLine> Lines, Action Finish);

    private bool _recapOnMuster;
    private StorySummary? _summary;
    private int _summaryLine;
    private ChapterTeaserView? _teaser;
    private readonly HashSet<string> _knowledgeReaders = new(StringComparer.Ordinal);

    private bool HasKnowledge => !Lore.JournalEntries.IsEmpty;

    private void ReadJournalKnowledge(ProfileId profile, JsonElement? data)
    {
        if (_phase != TacticsPhase.Exploration || !HasKnowledge || _doc.For(profile) is null) return;
        if (data is { ValueKind: JsonValueKind.Object } input && input.TryGetProperty("open", out var open)
            && open.ValueKind == JsonValueKind.True)
            _knowledgeReaders.Add(profile.Value);
        else
            _knowledgeReaders.Remove(profile.Value);
    }

    private ImmutableArray<ChronicleLine> Chronicle()
    {
        if (_doc.World is not { } world) return [];
        var lines = ImmutableArray.CreateBuilder<ChronicleLine>();
        var flags = StoryFlags();
        var beats = Lore.Arcs.Where(a => !a.SideAdventure).SelectMany(a => a.Beats.Select(b => (a.Chapter, Beat: b)))
            .ToDictionary(b => b.Beat.Id, StringComparer.Ordinal);
        foreach (var id in world.Beats)
        {
            if (!beats.TryGetValue(id, out var entry)) continue;
            var choice = entry.Beat.Choices.FirstOrDefault(c => !c.Sets.IsEmpty && c.Sets.All(flags.Contains) && c.Recap is not null);
            if (entry.Beat.Recap is { } recap && choice is null)
                lines.Add(new(entry.Beat.Id, entry.Chapter, recap, false));
            if (choice?.Recap is { } chosen)
                lines.Add(new(choice.Id, entry.Chapter, chosen, true));
        }
        return lines.ToImmutable();
    }

    private IEnumerable<JournalLoreEntry> UnlockedCodex()
    {
        var flags = StoryFlags();
        var reached = Math.Max(_doc.World?.ChapterReached ?? 0, _doc.Shops?.Chapter ?? 0);
        var chapter = Math.Max(_region?.Def.Chapter ?? 0, reached);
        return Lore.JournalEntries.Where(entry => entry.Unlocked(chapter, flags));
    }

    private JournalKnowledgeView JournalKnowledge(ProfileId profile)
    {
        var read = _doc.For(profile)?.CodexRead ?? [];
        var codex = UnlockedCodex().Select(e => new JournalEntryView(e.Id, e.Title, e.Category, e.Body, e.Date,
            read.IsDefaultOrEmpty || !read.Contains(e.Id))).ToImmutableArray();
        return new(codex, Chronicle());
    }

    private void ReadCodex(ProfileId profile, string? id)
    {
        if (id is null || _phase != TacticsPhase.Exploration || _doc.For(profile) is not { } member
            || !UnlockedCodex().Any(e => e.Id == id)) return;
        var read = member.CodexRead.IsDefault ? ImmutableArray<string>.Empty : member.CodexRead;
        if (read.Contains(id)) return;
        _doc = _doc with { Members = _doc.Members.SetItem(profile.Value, member with { CodexRead = read.Add(id) }) };
        Save();
    }

    private static ImmutableArray<ChronicleLine> Recent(ImmutableArray<ChronicleLine> lines)
    {
        if (lines.Length <= 4) return lines;
        var firstDecision = lines.FirstOrDefault(l => l.Choice);
        var recent = lines.TakeLast(4).ToImmutableArray();
        // Keep the choice that opened the chapter even after several later discoveries.
        return firstDecision is null || recent.Contains(firstDecision) ? recent : recent.SetItem(0, firstDecision);
    }

    private bool ShowRecap()
    {
        var history = Chronicle();
        if (history.IsEmpty) return false;
        var chapter = history[^1].Chapter;
        BeginSummary(new("campaign_recap", "Previously on Wardenflame", Recent([.. history.Where(l => l.Chapter == chapter)]), AfterMuster));
        return true;
    }

    private void ShowChapterChronicle()
    {
        var chapter = StoryArc!.Chapter;
        var summary = Recent([.. Chronicle().Where(l => l.Chapter == chapter)]);
        if (summary.IsEmpty)
            ShowChapterTeaser();
        else
            BeginSummary(new("chapter_chronicle", $"Chronicle · Chapter {Numeral(chapter)}", summary, ShowChapterTeaser));
    }

    private void ShowChapterTeaser()
    {
        var next = Lore.Arcs.FirstOrDefault(a => !a.SideAdventure && a.Chapter == StoryArc!.Chapter + 1 && a.Teaser is not null);
        if (next is null)
        {
            ToExploration();
            return;
        }
        _teaser = new($"Chapter {Numeral(next.Chapter)}", next.Region, next.Title, next.Teaser!);
        _telling = StoryStates.Card;
        _lineDue = _ctx.Now + Tell.Card;
        _ctx.SetTimer(Timers.Line, Tell.Card);
    }

    private void BeginSummary(StorySummary summary)
    {
        _summary = summary;
        _summaryLine = 0;
        _phase = TacticsPhase.Story;
        _telling = StoryStates.Lines;
        PlaySummaryLine();
    }

    private void PlaySummaryLine()
    {
        _storySeq++;
        _doc = _doc with { World = _doc.World! with { StorySeq = _storySeq } };
        KeepWorld();
        Save();
        var duration = Tell.Line(null, _summary!.Lines[_summaryLine].Text);
        _lineDue = _ctx.Now + duration;
        _ctx.SetTimer(Timers.Line, duration);
    }

    private SceneLine? SummaryLine()
    {
        if (_summary is not { } summary) return null;
        var line = summary.Lines[_summaryLine];
        return new($"{summary.Id}.{line.Id}", SceneDef.Narrator, line.Text, SceneLine.DefaultMood);
    }

    private void AdvanceSummary(StorySummary summary)
    {
        if (++_summaryLine < summary.Lines.Length)
        {
            PlaySummaryLine();
            return;
        }
        _summary = null;
        summary.Finish();
    }
}
