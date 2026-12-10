using System.Globalization;
using ArcBox.Host.Core;

namespace ArcBox.Host.Shell;

/// <summary>
/// App arguments after <c>--</c> on the Godot command line (all optional):
/// <c>--server=&lt;url&gt;</c>, <c>--new-room</c>, <c>--shots=&lt;dir&gt;</c>, <c>--quit-after=&lt;seconds&gt;</c>,
/// <c>--preset=ultra|high|low</c>, <c>--res=&lt;w&gt;x&lt;h&gt;</c>, and the dev-only <c>--redline-demo[=step]</c>
/// (play a scripted REDLINE race into the TV without a server, from a step such as <c>qualifying</c> or <c>reveal</c>;
/// <c>--redline-demo-winner=PER</c> crowns another player's
/// car, e.g. one whose country plays the theme only) and <c>--autostart=&lt;gameId&gt;[:&lt;players&gt;]</c>
/// (select that game and start it once enough players are in; for scripted runs), and <c>--perf</c> (F3 overlay on
/// from the start, logged every 5 s), and <c>--audio-log</c> (print <c>AUDIO &lt;bus&gt; &lt;name&gt;</c> for every sound played),
/// the dev-only <c>--tactics-demo[=&lt;map&gt;[:changed]]</c> (show a battle's board, without a server; <c>encounter:&lt;id&gt;[:size]</c> uses its real units and starting zones),
/// the dev-only <c>--world-demo[=&lt;region&gt;|hilly[:&lt;block tiles&gt;]]</c> (draw a whole region in blocks, pan over it and print what it cost;
/// <c>--world-demo=things</c> is the art check for things to interact with instead: every kind in every state, then each event, no server),
/// the dev-only <c>--walk-log</c> (print a <c>WALK</c> line for each step shown, and <c>WALKAT</c> lines with where the party is drawn),
/// the dev-only <c>--drop-signals</c> (never send a host signal, so a game runs on its fallback timers),
/// the dev-only <c>--story-demo[=&lt;step&gt;]</c> (play the story's panels and voice over the world from the real lore, without a server),
/// the dev-only <c>--story-log</c> (print a <c>STORY</c> line for each line of a scene the TV says or shows),
/// the dev-only <c>--beat-log</c> (print a <c>BEAT</c> line with each Tactics beat's timing)
/// and the dev-only <c>--demo=campaign-lobby</c> (show the lobby with a built-in campaign and roster, without a server).
/// </summary>
public sealed record AppArgs
{
    /// <summary><c>--demo=campaign-lobby</c>: the lobby with <see cref="Shell.CampaignLobbyDemo"/>'s sample state.</summary>
    public const string DemoCampaignLobby = "campaign-lobby";

    public string? Server { get; init; }
    public bool NewRoom { get; init; }
    public string? ShotsDir { get; init; }
    public double? QuitAfterSeconds { get; init; }
    public string? Preset { get; init; }
    public (int Width, int Height)? Resolution { get; init; }

    /// <summary>Dev only: run the scripted REDLINE race instead of connecting.</summary>
    public bool RedlineDemo { get; init; }

    /// <summary>Dev only: the demo step to start from (e.g. "reveal"), or null for the whole script.</summary>
    public string? RedlineDemoFrom { get; init; }

    /// <summary>Dev only: the demo race winner's driver code (a player's car), or null for the script's own.</summary>
    public string? RedlineDemoWinner { get; init; }

    /// <summary>Dev only: the board to show instead of connecting (<c>Tactics.Presentation.Board.DemoBattle</c>), or null.</summary>
    public string? TacticsDemo { get; init; }

    /// <summary>Dev only: <c>--meridian-demo[=&lt;scenario&gt;]</c> plays a recorded Meridian game with no server.</summary>
    public string? MeridianDemo { get; init; }

    public string? FxDemo { get; init; }

    /// <summary>Dev only: the region to draw and measure instead of connecting (<c>Tactics.Presentation.World.DemoRegion</c>), or null.</summary>
    public string? WorldDemo { get; init; }

    /// <summary>Dev only: <c>name@x,y;…</c>, places to look at with <see cref="WorldDemo"/> instead of walking it, or null.</summary>
    public string? WorldLooks { get; init; }

    /// <summary>Dev only: <c>x,y;x,y;…</c>, corners of a walk for <see cref="WorldDemo"/> to take and time in place of its own, or null.</summary>
    public string? WorldRoute { get; init; }

    /// <summary>Dev only: print a <c>WALK</c> line for each step the TV shows.</summary>
    public bool WalkLog { get; init; }

    /// <summary>Dev only: the TV never sends a host signal, to prove a game doesn't need them.</summary>
    public bool DropSignals { get; init; }

    /// <summary>Dev only: print a <c>BEAT</c> line for each Tactics beat played.</summary>
    public bool BeatLog { get; init; }

    /// <summary>Dev only: print a <c>STORY</c> line for each line of a Tactics scene the TV says or shows.</summary>
    public bool StoryLog { get; init; }

    /// <summary>Dev only: play the scripted story (<c>Tactics.Presentation.Story.StoryDemo</c>) instead of connecting, from this step; "" for the start.</summary>
    public string? StoryDemo { get; init; }

    /// <summary>Dev only: a built-in screen to show instead of connecting (<see cref="DemoCampaignLobby"/>), or null.</summary>
    public string? Demo { get; init; }

    /// <summary><c>--perf</c>: start with the F3 performance overlay on, and log it every 5 s.</summary>
    public bool Perf { get; init; }

    /// <summary><c>--audio-log</c>: print <c>AUDIO &lt;bus&gt; &lt;name&gt;</c> for every sound played (no sound card needed).</summary>
    public bool AudioLog { get; init; }

    /// <summary>Dev only: select and start this game by itself once enough players have joined.</summary>
    public AutoStartSpec? AutoStart { get; init; }

    /// <summary>Arguments that were not understood (reported once at start-up, never fatal).</summary>
    public IReadOnlyList<string> Unknown { get; init; } = [];

    /// <summary>Parses <c>OS.GetCmdlineUserArgs()</c>.</summary>
    public static AppArgs Parse(string[] userArgs)
    {
        var args = new AppArgs();
        var unknown = new List<string>();
        foreach (var raw in userArgs)
        {
            var (key, value) = Split(raw);
            switch (key)
            {
                case "--server" when !string.IsNullOrWhiteSpace(value) && Uri.TryCreate(value, UriKind.Absolute, out _):
                    args = args with { Server = value.TrimEnd('/') };
                    break;
                case "--new-room" when value is null:
                    args = args with { NewRoom = true };
                    break;
                case "--shots" when !string.IsNullOrWhiteSpace(value):
                    if (System.IO.Path.IsPathFullyQualified(value))
                        args = args with { ShotsDir = value };
                    else
                        unknown.Add($"--shots requires an absolute path: {value}");
                    break;
                case "--quit-after" when double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var s) && s > 0:
                    args = args with { QuitAfterSeconds = s };
                    break;
                case "--preset" when RenderPresets.Normalise(value) is { } preset:
                    args = args with { Preset = preset };
                    break;
                case "--redline-demo":
                    args = args with { RedlineDemo = true, RedlineDemoFrom = string.IsNullOrWhiteSpace(value) ? null : value };
                    break;
                case "--redline-demo-winner" when !string.IsNullOrWhiteSpace(value):
                    args = args with { RedlineDemoWinner = value.Trim().ToUpperInvariant() };
                    break;
                case "--fx-demo" when !string.IsNullOrWhiteSpace(value):
                    args = args with { FxDemo = value };
                    break;
                case "--meridian-demo":
                    args = args with { MeridianDemo = string.IsNullOrWhiteSpace(value) ? "the_passenger" : value };
                    break;
                case "--tactics-demo":
                    args = args with { TacticsDemo = string.IsNullOrWhiteSpace(value) ? "river_crossing" : value };
                    break;
                case "--world-demo":
                    args = args with { WorldDemo = string.IsNullOrWhiteSpace(value) ? "wood" : value };
                    break;
                case "--world-looks" when !string.IsNullOrWhiteSpace(value):
                    args = args with { WorldLooks = value };
                    break;
                case "--world-route" when !string.IsNullOrWhiteSpace(value):
                    args = args with { WorldRoute = value };
                    break;
                // Consumed by the dev-only WorldDemo directly.
                case "--world-story-flags" when !string.IsNullOrWhiteSpace(value):
                case "--world-party-walk" when value is null:
                    break;
                case "--walk-log" when value is null:
                    args = args with { WalkLog = true };
                    break;
                case "--drop-signals" when value is null:
                    args = args with { DropSignals = true };
                    break;
                case "--beat-log" when value is null:
                    args = args with { BeatLog = true };
                    break;
                case "--story-log" when value is null:
                    args = args with { StoryLog = true };
                    break;
                case "--story-demo":
                    args = args with { StoryDemo = value ?? "" };
                    break;
                case "--demo" when value == DemoCampaignLobby:
                    args = args with { Demo = value };
                    break;
                case "--perf" when value is null:
                    args = args with { Perf = true };
                    break;
                case "--audio-log" when value is null:
                    args = args with { AudioLog = true };
                    break;
                case "--autostart" when AutoStartSpec.TryParse(value, out var auto):
                    args = args with { AutoStart = auto };
                    break;
                case "--res" when TryParseResolution(value, out var res):
                    args = args with { Resolution = res };
                    break;
                default:
                    unknown.Add(raw);
                    break;
            }
        }
        return args with { Unknown = unknown };
    }

    private static (string Key, string? Value) Split(string raw)
    {
        var i = raw.IndexOf('=');
        return i < 0 ? (raw, null) : (raw[..i], raw[(i + 1)..]);
    }

    private static bool TryParseResolution(string? value, out (int, int) res)
    {
        res = default;
        var parts = value?.Split('x', 'X');
        if (parts is not { Length: 2 }
            || !int.TryParse(parts[0], CultureInfo.InvariantCulture, out var w)
            || !int.TryParse(parts[1], CultureInfo.InvariantCulture, out var h)
            || w < 320 || h < 240)
        {
            return false;
        }
        res = (w, h);
        return true;
    }
}
