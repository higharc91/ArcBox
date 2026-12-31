using ArcBox.Sdk.Content;
using System.Collections.Immutable;
using System.Text.Json;

namespace Tactics.Logic;

/// <summary>A safe, player-facing entry and the conditions that allow the party to read it.</summary>
public sealed record JournalLoreEntry(string Id, string Title, string Category, string Body, string? Date, string? Flag, int? Chapter)
{
    public bool Unlocked(int chapter, IReadOnlySet<string> flags)
        => (Chapter is null || chapter >= Chapter) && (Flag is null || flags.Contains(Flag));
}

public sealed partial class LoreBook
{
    public ImmutableArray<JournalLoreEntry> JournalEntries { get; private init; } = [];

    private static ImmutableArray<JournalLoreEntry> ReadJournal(string lore, ImmutableArray<string> files, IFileSource source)
    {
        var entries = ImmutableArray.CreateBuilder<JournalLoreEntry>();
        foreach (var file in files.Where(f => f.StartsWith("codex/", StringComparison.Ordinal)))
            entries.AddRange(Read(Path.Combine(lore, file), root => List(root, "entries", file, required: true)
                .Select(e => ReadJournalEntry(e, file, "title", "body")).ToArray(), source));
        if (files.Contains("timeline.json"))
            entries.AddRange(Read(Path.Combine(lore, "timeline.json"), root => List(root, "eras", "timeline", required: true)
                .SelectMany(era => List(era, "events", "timeline era", required: true))
                .Select(e => ReadJournalEntry(e, "timeline", "title", "summary", "History")).ToArray(), source));
        if (files.Contains("factions.json"))
            entries.AddRange(Read(Path.Combine(lore, "factions.json"), root => List(root, "factions", "factions", required: true)
                .Select(e => ReadJournalEntry(e, "factions", "name", "summary", "Factions")).ToArray(), source));
        if (entries.GroupBy(e => e.Id, StringComparer.Ordinal).FirstOrDefault(g => g.Count() > 1) is { } duplicate)
            throw new InvalidDataException($"journal: duplicate entry '{duplicate.Key}'.");
        return entries.ToImmutable();
    }

    private static JournalLoreEntry ReadJournalEntry(JsonElement entry, string where, string title, string body, string? category = null)
    {
        string? flag = null;
        int? chapter = null;
        if (entry.TryGetProperty("unlock", out _))
        {
            var unlock = Field(entry, "unlock", where);
            flag = Optional(unlock, "flag", where);
            chapter = unlock.TryGetProperty("chapter", out _) ? Whole(unlock, "chapter", where) : null;
            if (chapter is < 1) throw new BadLore($"{where}: a journal entry must unlock in a positive chapter.");
        }
        return new JournalLoreEntry(Required(entry, "id", where), Required(entry, title, where),
            category ?? Required(entry, "category", where), Required(entry, body, where), Optional(entry, "when", where), flag, chapter);
    }
}
