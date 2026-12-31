using System.Text.Json;
using Tactics.Logic;
using static Tactics.Game.Tests.ExplorationTests;
using static Tactics.Game.Tests.StoryTests;
using static Tactics.Game.Tests.StoryVoteTests;
using static Tactics.Game.Tests.TacticsGameTests;

namespace Tactics.Game.Tests;

public sealed class CampaignJournalTests
{
    private const string Stranger = "codex_hooded_stranger";

    [Theory]
    [InlineData("ch1_skarrow_slain", "ch1_ford_assault", "by force")]
    [InlineData("ch1_skarrow_spared", "ch1_river_crossing", "made peace")]
    public void A_saved_campaign_reads_the_ford_choice_before_returning_to_the_world(string flag, string battle, string response)
    {
        var saved = Saved(NearStart()) with { Flags = [flag], Beats = [Mayor, FordChoice, battle], StorySeq = 12 };
        var s = NewSession(saved);

        Assert.Equal("campaign_recap", s.Host.Story!.Scene);
        Assert.True(s.Host.Story.Line!.Synthesize);
        Assert.Null(s.Game.Document.World!.Story);
        Until(s, () => s.Host.Story?.Line?.Text.Contains(response, StringComparison.Ordinal) == true, "the saved choice");
        Assert.True(s.Host.Story!.Seq > saved.StorySeq);
        Until(s, () => s.Game.Phase == TacticsPhase.Exploration, "walking after the recap");
        Assert.Equal(saved.Beats, s.Game.Document.World!.Beats);
        Assert.Equal(saved.At, s.Game.Document.World!.At);
    }

    [Fact]
    public void Locked_codex_entries_never_reach_the_phones_and_reads_belong_to_one_member()
    {
        var saved = Saved(NearStart()) with { Flags = [], Beats = [] };
        var before = NewSession(saved);
        for (var i = 0; i < 4; i++)
        {
            Assert.False(Data(before, i).GetProperty("journal").TryGetProperty("knowledge", out _));
            before.Send(i, "journalKnowledge", new { open = true });
            Assert.DoesNotContain(Stranger, Data(before, i).GetRawText());
            Assert.DoesNotContain("codex_the_fall_truth", Data(before, i).GetRawText());
        }
        before.Send(1, "codexRead", new { id = Stranger });
        Assert.All(before.Game.Document.Members.Values, m => Assert.True(m.CodexRead.IsDefaultOrEmpty));

        var unlocked = NewSession(saved with { Flags = ["ch1_met_maud"] });
        for (var i = 0; i < 4; i++)
        {
            unlocked.Send(i, "journalKnowledge", new { open = true });
            Assert.True(Entry(unlocked, i).GetProperty("isNew").GetBoolean());
        }
        unlocked.Send(1, "codexRead", new { id = Stranger });
        Assert.False(Entry(unlocked, 1).GetProperty("isNew").GetBoolean());
        Assert.True(Entry(unlocked, 0).GetProperty("isNew").GetBoolean());
        Assert.DoesNotContain("codex_the_fall_truth", Data(unlocked, 1).GetRawText());
        Assert.True(JsonSerializer.SerializeToUtf8Bytes(unlocked.Screen(1)).Length < 64 * 1024);

        var again = new Session(document: unlocked.Lease.Document, game: new TacticsGame(Rules, lore: Lore));
        again.Harness.StartCampaign(again.Lease);
        again.Send(1, "journalKnowledge", new { open = true });
        Assert.False(Entry(again, 1).GetProperty("isNew").GetBoolean());
        again.Send(1, "journalKnowledge", new { open = false });
        Assert.False(Data(again, 1).GetProperty("journal").TryGetProperty("knowledge", out _));
    }

    private static Session NewSession(WorldSave world)
    {
        var s = new Session(document: DocumentAt(world), game: new TacticsGame(Rules, lore: Lore));
        s.Harness.StartCampaign(s.Lease);
        return s;
    }

    private static JsonElement Entry(Session s, int player)
        => Data(s, player).GetProperty("journal").GetProperty("knowledge").GetProperty("codex")
            .EnumerateArray().Single(entry => entry.GetProperty("id").GetString() == Stranger);
}
