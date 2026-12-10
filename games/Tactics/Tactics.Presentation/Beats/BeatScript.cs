using System.Collections.Immutable;
using Tactics.Game;
using Tactics.Logic;
using Tactics.Presentation.Audio;
using Tactics.Presentation.Board;

namespace Tactics.Presentation.Beats;

/// <summary>How long things take on the TV, in seconds. An attack stays under about 1 s, a walk a little under the game's patience.</summary>
public static class BeatTiming
{
    /// <summary>One tile of a walk.</summary>
    public const double Step = 0.2;

    /// <summary>A pause between one beat and the next.</summary>
    public const double Rest = 0.1;

    /// <summary>The swing up to the moment of the blow.</summary>
    public const double Windup = 0.22;

    /// <summary>A melee lunge, there and back.</summary>
    public const double Lunge = 0.38;

    /// <summary>A self-targeted cast.</summary>
    public const double Cast = 0.3;

    /// <summary>A shot's shortest flight.</summary>
    public const double FlightBase = 0.1;

    /// <summary>A shot's flight, per tile.</summary>
    public const double FlightPerTile = 0.03;

    /// <summary>A shot's longest flight, wherever the target is.</summary>
    public const double FlightMost = 0.3;

    /// <summary>How long a blow lands for before anything else happens.</summary>
    public const double Impact = 0.24;

    /// <summary>Between the targets of one area effect, whose whole spread stays inside an attack's second.</summary>
    public const double Stagger = 0.06;

    /// <summary>A number rising off a unit. It overruns the beat, and fades over whatever comes next.</summary>
    public const double Pop = 0.75;

    /// <summary>A save's badge, which also overruns.</summary>
    public const double Badge = 0.8;

    /// <summary>What a save holds the beat up for.</summary>
    public const double BadgeHold = 0.2;

    /// <summary>A condition arriving.</summary>
    public const double Condition = 0.12;

    /// <summary>A unit knocked one tile.</summary>
    public const double Slide = 0.18;

    /// <summary>A unit going over an edge.</summary>
    public const double Fall = 0.4;

    /// <summary>A figure falling down.</summary>
    public const double Down = 0.3;

    /// <summary>A unit appearing or leaving.</summary>
    public const double Puff = 0.25;

    /// <summary>A zone being laid.</summary>
    public const double Zone = 0.3;

    /// <summary>A said line's hold on the beat. The voice and the caption run on past it.</summary>
    public const double Said = 0.9;

    /// <summary>The ground shaking before it gives way, for something big.</summary>
    public const double Rumble = 0.4;

    /// <summary>Time to take in what the ground did, for something big.</summary>
    public const double Collapse = 0.7;

    /// <summary>The same, for a spell's one or two tiles.</summary>
    public const double SmallRumble = 0.15;

    /// <summary>The same, for a spell's one or two tiles.</summary>
    public const double SmallCollapse = 0.2;

    /// <summary>Between the tiles of something big: a collapse alters its tiles one event at a time.</summary>
    public const double Ripple = 0.06;

    /// <summary>A connected surface's ripple, compressed on very large fronts.</summary>
    public const double SurfaceRipple = 0.04;

    /// <summary>The longest electrical front, leaving room for its arcs before a second passes.</summary>
    public const double ConductFront = 0.24;

    /// <summary>A fire or frost front: the long flame clip still finishes inside a second.</summary>
    public const double SurfaceFront = 0.10;

    /// <summary>A reaction's minimum hold, including the arrival of its new surface.</summary>
    public const double SurfaceHold = 0.6;

    /// <summary>Steam dissipates beyond its action's beat, without holding up the next turn.</summary>
    public const double Steam = 2.4;

    /// <summary>A boss changing phase.</summary>
    public const double Phase = 0.8;

    /// <summary>Time to see whose turn it is.</summary>
    public const double Turn = 0.2;

    /// <summary>The last beat of a battle, before Results replaces it.</summary>
    public const double Finale = 0.9;

    /// <summary>The least the "AI finished" badge stays up: a timed-out turn can be a single end of turn, over in a moment.</summary>
    public const double AiFinished = 1.5;

    /// <summary>The shortest a beat can be.</summary>
    public const double Least = 0.12;

    /// <summary>How long a looping effect shows, as it has no end of its own. A one-shot plays out: neither holds the beat up.</summary>
    public const double BurstMost = 0.6;
}

/// <summary>Something that happens at <paramref name="At"/> seconds into a beat, for <paramref name="Length"/> seconds.</summary>
public abstract record Cue(double At, double Length);

/// <summary>The unit card follows the target when its action starts, without changing battle state or timing.</summary>
public sealed record FocusCue(double At, UnitId? Unit) : Cue(At, 0);

/// <summary>A HUD readout signal. Playback owns its display lifetime; it adds no combat or FX tail time.</summary>
public sealed record CombatCue(double At, UnitId Actor, AbilityId? Ability = null, UnitId? Target = null,
    RollKind? Kind = null, RollResult? Roll = null, string? Effect = null, int? FinalAc = null, bool? Hit = null, bool? Crit = null, ConditionId? Condition = null, bool Ended = false) : Cue(At, 0);
public sealed record RollMemoryCue(double At, Rolled Rolled) : Cue(At, 0);

/// <summary>The start of a real cast or swing, with its rule event and resolved aiming tiles.</summary>
public sealed record AbilityCue(double At, AbilityUsed Used, Tile From, Tile Toward) : Cue(At, 0);

/// <summary>Visual impact feedback contained in the existing landing pause, with no added beat time.</summary>
public sealed record ImpactCue(double At, double Length, UnitId Unit, int Amount) : Cue(At, Length);

/// <summary>The displayed battle takes this event.</summary>
public sealed record ApplyCue(double At, BattleEvent Event) : Cue(At, 0);

/// <summary>One tile of a walk.</summary>
public sealed record WalkCue(double At, double Length, UnitId Unit, Tile From, Tile To) : Cue(At, Length);

/// <summary>Knocked one tile.</summary>
public sealed record SlideCue(double At, double Length, UnitId Unit, Tile From, Tile To) : Cue(At, Length);

/// <summary>A melee swing: out toward a tile and back, playing an animation.</summary>
public sealed record LungeCue(double At, double Length, UnitId Unit, Tile From, Tile Toward, string Anim) : Cue(At, Length);

/// <summary>A unit plays an animation where it stands, optionally looking at a tile.</summary>
public sealed record PoseCue(double At, double Length, UnitId Unit, string Anim, Tile? From = null, Tile? Toward = null) : Cue(At, Length);

/// <summary>A shot in the air.</summary>
public sealed record FlightCue(double At, double Length, ShotArt Art, Tile From, Tile To) : Cue(At, Length);

/// <summary>An effect on a tile, turned toward another if it's <see cref="FxClip.Aimed"/>.</summary>
public sealed record BurstCue(double At, double Length, FxClip Clip, Tile Tile, Tile? Toward = null) : Cue(At, Length)
{
    /// <summary>Size about the manifest's anchor; smaller fronts keep neighboring figures readable.</summary>
    public float Scale { get; init; } = 1;

    /// <summary>Brightness of this burst, before its clip's blend mode.</summary>
    public float Alpha { get; init; } = 1;

    /// <summary>Slow the clip to its lifetime, gently expand and rise, and fade as steam disperses.</summary>
    public bool Steam { get; init; }
}

/// <summary>A transient hazard, with its ground and over art sorted around the figures.</summary>
public sealed record HazardCue(double At, double Length, string Hazard, Tile Tile) : Cue(At, Length);

/// <summary>How a number pops.</summary>
public enum PopStyle { Damage, Heal, Crit }

/// <summary>A number or word rising off a tile; <paramref name="Row"/> stacks it above another.</summary>
public sealed record PopCue(double At, double Length, UnitId Unit, Tile Tile, string Text, PopStyle Style, int Row = 0) : Cue(At, Length);

/// <summary>A d20 over a unit: the die kept, in gold for a success.</summary>
public sealed record BadgeCue(double At, double Length, UnitId Unit, Tile Tile, int Die, bool Success) : Cue(At, Length);

/// <summary>A unit drops down a level or more: a fall into a chasm starts at the height it left.</summary>
public sealed record FallCue(double At, double Length, UnitId Unit, Tile Tile, int Levels) : Cue(At, Length);

/// <summary>The board shakes.</summary>
public sealed record ShakeCue(double At, double Length) : Cue(At, Length);

/// <summary>A dialogue line.</summary>
public sealed record LineCue(double At, string Speaker, string Line, string? Voice = null) : Cue(At, 0);

/// <summary>A moment worth a screenshot with <c>--shots</c>.</summary>
public sealed record MomentCue(double At, string Label) : Cue(At, 0);

/// <summary>A sound, by its id in sfx/manifest.json, at the moment the picture shows what makes it.</summary>
public sealed record SoundCue(double At, string Id) : Cue(At, 0);

/// <summary>
/// One beat as a timed list of what to show, worked out from its own events and the battle as it stood before them. Things
/// happen in the order the engine emitted them, so nothing gets ahead of what caused it: a bridge can't sink before the walk that triggers it.
/// </summary>
/// <param name="Seq">The beat.</param>
/// <param name="Cues">In time order.</param>
/// <param name="Length">How long the beat holds the stage. A number or a badge may fade on past it.</param>
public sealed record BeatScript(int Seq, ImmutableArray<Cue> Cues, double Length)
{
    private const string Attack = "attack";
    private const string Hurt = "hurt";
    private const string Dodge = "dodge";
    private const string Down = "down";
    private const string Walk = "walk";
    private const string Special = "special";
    private const string Shoot = "shoot";
    private const string Arrow = "projectiles.arrow";
    private const string Spark = "fx.hit.spark";
    private const string Magic = "fx.hit.magic";
    private const string Puff = "fx.poof.white";
    private const string Dust = "fx.dust.earth";
    private const string Heal = "fx.heal.holy";
    private const string Crit = "fx.crit.gold";
    private const string Pillar = "fx.pillar.shadow";
    private const string Miss = "MISS";
    private const string Braced = "BRACED";
    private const string CritWord = "CRIT";

    private static readonly ImmutableHashSet<string> Physical = ["slashing", "piercing", "bludgeoning"];

    /// <summary>The animations that are a blow, which lunge at arm's length. The rest (a spell's poses, a block) stay where they are.</summary>
    private static readonly ImmutableHashSet<string> Blows = [Attack, "thrust", "slam", "spin", "flurry", "bash", "warlock_blade", "cleric_strike", "paladin_strike", "fighter_cut", "fighter_thrust", "fighter_sweep", Special];

    /// <summary>The script for <paramref name="beat"/>. <paramref name="shown"/> is the battle as the player last saw it; <paramref name="live"/> is the newest view.</summary>
    public static BeatScript Of(Beat beat, BattleView shown, BattleView live, FxArt fx, SoundBank? sounds = null) => new Builder(beat, shown, live, fx, sounds).Build();

    internal static ReactionTrigger? OpenSpellOffer(Beat beat)
        => beat.Events.LastOrDefault(e => e is ReactionOffered or Reacted) is ReactionOffered
            { Offer.Cause: { Kind: ReactionTriggerKind.SpellCast } cause } ? cause : null;

    private sealed class Builder(Beat beat, BattleView shown, BattleView live, FxArt fx, SoundBank? sounds)
    {
        private double _creaturePoseUntil;
        private readonly List<Cue> _cues = [];
        private BattleView _view = shown;
        private double _t;
        private double _hold;          // time the next event waits for, kept back so a fall can start with the ground going
        private AbilityUsed? _ability;
        private int _swings;
        private int _hits;
        private readonly Dictionary<UnitId, int> _stackedDamageRows = [];
        private readonly bool _stackedDamageNumbers = beat.Events.Any(e => e switch
        {
            AbilityUsed used => used.Presentation?.Fx?.StartsWith("fx.cleric_", StringComparison.Ordinal) == true || used.Presentation?.Fx?.StartsWith("fx.druid_", StringComparison.Ordinal) == true || used.Presentation?.Fx?.StartsWith("fx.paladin_",StringComparison.Ordinal)==true || used.Presentation?.Fx?.StartsWith("fx.bard_",StringComparison.Ordinal)==true || used.Presentation?.Fx?.StartsWith("fx.ranger_",StringComparison.Ordinal)==true || used.Presentation?.Fx?.StartsWith("fx.fighter_",StringComparison.Ordinal)==true,
            PassiveTriggered proc => fx.Passive(proc.Passive)?.StartsWith("fx.cleric_", StringComparison.Ordinal) == true || fx.Passive(proc.Passive)?.StartsWith("fx.druid_", StringComparison.Ordinal) == true || fx.Passive(proc.Passive)?.StartsWith("fx.paladin_",StringComparison.Ordinal)==true || fx.Passive(proc.Passive)?.StartsWith("fx.bard_",StringComparison.Ordinal)==true || fx.Passive(proc.Passive)?.StartsWith("fx.ranger_",StringComparison.Ordinal)==true || fx.Passive(proc.Passive)?.StartsWith("fx.fighter_",StringComparison.Ordinal)==true,
            _ => false,
        }) || shown.Units.Any(u => u.Id == beat.Actor && (IsDruidForm(u.Sprite)||u.Sprite?.EndsWith("_paladin",StringComparison.Ordinal)==true||u.Sprite?.EndsWith("_fighter",StringComparison.Ordinal)==true));
        private int _rolls;
        private UnitId? _lastAreaDamage;
        private bool _rolled;          // the last thing to advance the clock was a roll, which already spaced this target from the last
        private int _areaEnd = -1;     // the last event of the area effect being played: before it, its targets resolve together
        private int _at;
        private bool _big;             // this beat alters more than a spell's tile or two: all of it is one collapse
        private bool _collapsing;
        private bool _shot;            // this ability's blow arrived through the air
        private bool _voiced;          // this ability's effect has a sound of its own

        private TileReacted? _reaction;
        private double _reactionStart;
        private double _reactionFinish;
        private int _reactionEnd = -1;

        public BeatScript Build()
        {
            _big = beat.Events.OfType<TerrainAltered>().Sum(a => a.Tiles.Length) > 2;
            for (_at = 0; _at < beat.Events.Length; _at++)
            {
                var e = beat.Events[_at];
                if (e is AbilityUsed)
                    _areaEnd = AreaEnd(_at);
                if (!PartOfTheFall(e))
                    Flush();
                if (_reaction is not null)
                    _t = ReactionTime(e);
                Play(e);
                _view = DisplayedBattle.Apply(_view, e, live);
                if (_at == _reactionEnd)
                {
                    _t = _reactionFinish;
                    _reaction = null;
                }
                if (_at == _areaEnd)
                {
                    Moment("area");
                    _t += BeatTiming.Impact;   // the stage holds once, after the last target, as it would for one
                }
            }
            Flush();
            var cues = _cues.OrderBy(c => c.At).ToImmutableArray();
            var last = cues.IsEmpty ? 0 : cues[^1].At;
            return new BeatScript(beat.Seq, cues, Math.Max(Math.Max(Math.Max(_t, last), _creaturePoseUntil), BeatTiming.Least));
        }

        // What the ground going takes with it happens together with it, not after the dust has settled.
        private bool PartOfTheFall(BattleEvent e)
            => e is Fell || (_collapsing && e is TerrainAltered or Downed or Died or UnitOut or ConditionApplied or ConditionRemoved or PassiveTriggered);

        private bool InArea => _reaction is not null || _at <= _areaEnd;

        /// <summary>
        /// The index of the last event of the ability at <paramref name="start"/> on one of its targets if it's an area effect, or
        /// -1. The events don't say which of their units the ability was aimed at, as a passive's effects run inline with nothing
        /// to mark their end, so only what can't be a side effect counts: the units other than the caster that a roll was made
        /// against. A passive's save lands on the target it was triggered by, so it can't add one. An ability with no rolls at all
        /// (a mass heal) is judged by whom it touched before anything else could join in: a passive, or a collision. A weapon
        /// attack whose attacks turn to another foe (<see cref="Retargeted"/>) is never an area: its attacks are swung one by one.
        /// </summary>
        private int AreaEnd(int start)
        {
            var source = ((AbilityUsed)beat.Events[start]).Source;
            var window = beat.Events.Skip(start + 1).TakeWhile(e => e is not (AbilityUsed or TurnEnded or TileReacted)).ToArray();
            if (window.Any(e => e is Retargeted turned && turned.Unit == source))
                return -1;   // one attack after another, each at its own foe (#107)
            var rolled = window.Where((e, i) => !IsConcentrationCheck(window, i)).Select(RolledAgainst).OfType<UnitId>().Where(u => u != source).ToHashSet();
            var targets = rolled.Count > 0
                ? rolled
                : window.TakeWhile(e => e is not (PassiveTriggered or Collided)).Select(Touched).OfType<UnitId>().Where(u => u != source).ToHashSet();
            if (targets.Count < 2)
                return -1;
            var last = Array.FindLastIndex(window, e => (RolledAgainst(e) ?? Touched(e)) is { } unit && targets.Contains(unit));
            return start + 1 + last;
        }

        /// <summary>
        /// True when <c>window[i]</c> is the save a unit makes to keep its concentration after a collision hurt it
        /// (<see cref="Collided"/> for it, then its <see cref="Damaged"/>, then the roll): a side effect of a push, not a target.
        /// </summary>
        private static bool IsConcentrationCheck(BattleEvent[] window, int i)
            => i >= 2 && window[i] is Rolled { Kind: RollKind.Save } save && window[i - 1] is Damaged hurt && hurt.Unit == save.Roller
               && window[i - 2] is Collided hit && hit.Unit == save.Roller;

        private static UnitId? RolledAgainst(BattleEvent e) => e switch
        {
            Rolled { Kind: RollKind.Save } save => save.Roller,
            AttackResolved attack => attack.Target,
            _ => null,
        };

        private static UnitId? Touched(BattleEvent e) => e switch
        {
            Damaged hit => hit.Unit,
            Healed healed => healed.Unit,
            ConditionApplied gained => gained.Unit,
            Downed downed => downed.Unit,
            Died died => died.Unit,
            UnitOut gone => gone.Unit,
            _ => null,
        };

        private void Flush()
        {
            if (_collapsing)
                Moment("collapsed", _hold * 0.7);
            _t += _hold;
            _hold = 0;
            _collapsing = false;
        }

        private Tile? TileOf(UnitId id) => _view.Units.FirstOrDefault(u => u.Id == id)?.At;

        private void Apply(BattleEvent e) => _cues.Add(new ApplyCue(_t, e));

        private void Burst(string? key, Tile? tile, double? at = null, Tile? toward = null, float scale = 1, float alpha = 1, bool steam = false, int? lift = null)
        {
            if (key is not null && tile is { } place && fx.Clip(key) is { } clip)
                _cues.Add(new BurstCue(at ?? _t, steam ? BeatTiming.Steam : clip.Loop ? BeatTiming.BurstMost : clip.Seconds, lift is { } height ? clip with { Lift = height } : clip, place, toward) { Scale = scale, Alpha = alpha, Steam = steam });
        }

        private void Moment(string label, double after = 0) => _cues.Add(new MomentCue(_t + after, label));

        // A sound the pack has, unless the same one has only just gone: an area's targets land a few hundredths apart.
        private void Sound(string? id, double? at = null)
        {
            var when = at ?? _t;
            if (id is not null && sounds is { } bank && bank.Has(id)
                && !_cues.OfType<SoundCue>().Any(s => s.Id == id && Math.Abs(s.At - when) < SoundChoice.SameSoundGap))
                _cues.Add(new SoundCue(when, id));
        }

        private UnitGear GearOf(UnitId id) => sounds?.Gear(_view.Units.FirstOrDefault(u => u.Id == id)?.Sprite) ?? new UnitGear(null, false, null, false, false);

        private void Cry(UnitId id, string what) => Sound(GearOf(id).Family is { } family ? family == "ashmaw" && what == "attack" ? "ashmaw_maul" : $"{family}_{what}" : null);

        private void Play(BattleEvent e)
        {
            switch (e)
            {
                case Moved moved:
                    PlayWalk(moved);
                    break;
                case Pushed pushed:
                    Moment("push-tag");
                    _cues.Add(new CombatCue(_t, pushed.Unit, Effect: "Pushed 1 tile"));
                    var slide = EldritchVolley ? .05 : _ability?.Presentation?.Fx?.StartsWith("fx.druid_",StringComparison.Ordinal) == true ? .06 : BeatTiming.Slide;
                    _cues.Add(new SlideCue(_t, slide, pushed.Unit, pushed.From, pushed.To));
                    Sound("pushed");
                    _t += slide;
                    Apply(e);
                    break;
                case Fell fell:
                    PlayFall(fell);
                    break;
                case PushResisted resisted:
                    Pop(resisted.Unit, Braced, PopStyle.Damage);
                    Sound("collided");
                    _cues.Add(new ShakeCue(_t, BeatTiming.Slide));
                    _t += BeatTiming.Slide;
                    break;
                case Collided collided:
                    Burst(Spark, TileOf(collided.Unit));
                    Sound("collided");
                    _cues.Add(new ShakeCue(_t, BeatTiming.Slide));
                    _t += BeatTiming.Slide;
                    break;
                case Teleported port:
                    Burst(Puff, port.From);
                    Burst(Puff, port.To);
                    Sound("spell_misty_step");
                    _t += BeatTiming.Puff;
                    Apply(e);
                    break;
                case AbilityUsed used:
                    _cues.Add(new CombatCue(_t, used.Source, used.Ability, used.Target.Unit));
                    _cues.Add(new FocusCue(_t, used.Target.Unit));
                    _stackedDamageRows.Clear();
                    (_ability, _swings, _hits, _rolls, _shot, _voiced) = (used, 0, 0, 0, false, false);
                    _lastAreaDamage = null;
                    Swing(used);
                    break;
                case PassiveTriggered passive:
                    var rangerRider=passive.Passive is "ranger.hunters_mark_bonus" or "sharpshooter.high_ground_mastery" or "beastmaster.ferocious_bond";
                    var fighterRider=passive.Passive is "fighter.studied_attacks" or "vanguard.hold_the_line" or "weaponmaster.keen_edge";
                    var rider=rangerRider || fighterRider || passive.Passive is "paladin.smite_damage" or "paladin.smite_damage_2" or "paladin.smite_damage_3" or "crusader.radiant_blades" or "avenger.vengeful_strikes";
                    // An area attack names a tile. Its actual resolved hit supplies this proc's victim.
                    var riderTarget=rangerRider || fighterRider ? beat.Events.Take(_at).OfType<AttackResolved>().LastOrDefault(a=>a.Source==passive.Owner)?.Target : _ability?.Target.Unit;
                    Burst(fx.Passive(passive.Passive),rider&&riderTarget is {} victim?TileOf(victim):TileOf(passive.Owner));
                    Apply(e);
                    break;
                case Retargeted turned when _ability is { } aimed && aimed.Source == turned.Unit:
                    _cues.Add(new FocusCue(_t, turned.Target));
                    _ability = aimed with { Target = new Target(Unit: turned.Target) };   // the next swing goes at it
                    break;
                case Rolled { Kind: RollKind.Attack } attackRoll when _ability is { } again:
                    _cues.Add(new RollMemoryCue(_t, attackRoll));
                    if (_swings > 0 && !InArea || _swings==0 && again.Ability.Value=="vanguard.charge")
                    {
                        _hits = 0;
                        Swing(again,followThrough:again.Ability.Value=="vanguard.charge");   // the next of several attacks in one action; an area's rolls are all one swing
                    }
                    _swings++;
                    break;
                case Rolled { Kind: RollKind.Attack } attackRoll:
                    _cues.Add(new RollMemoryCue(_t, attackRoll));
                    break;
                case Rolled { Kind: RollKind.Save or RollKind.Contest or RollKind.Check } rolled:
                    Moment("roll-save");
                    _cues.Add(new CombatCue(_t, rolled.Context?.Source ?? _ability?.Source ?? rolled.Roller,
                        rolled.Context?.Ability ?? _ability?.Ability, rolled.Roller, rolled.Kind, rolled.Result));
                    Badge(rolled.Roller, rolled.Result);
                    break;
                case ConditionSaved saved:
                    Badge(saved.Unit, saved.Roll);
                    Apply(e);
                    break;
                case AttackResolved resolved:
                    Moment("roll");
                    _cues.Add(new CombatCue(_t, resolved.Source, Target: resolved.Target, Kind: RollKind.Attack, FinalAc: resolved.FinalAc, Hit: resolved.Hit, Crit: resolved.Crit));
                    _cues.Add(new FocusCue(_t, resolved.Target));
                    PlayResolved(resolved);
                    break;
                case Damaged hit:
                    PlayDamage(hit);
                    break;
                case Healed healed:
                    Burst(_ability?.Presentation?.Fx is null ? Heal : null, TileOf(healed.Unit));
                    Sound(_voiced ? null : "healed");
                    Pop(healed.Unit, $"+{healed.Amount}", PopStyle.Heal);
                    Apply(e);
                    Land();
                    break;
                case ConditionApplied or ConditionRemoved:
                    var (conditionUnit, conditionId, ending) = e is ConditionApplied gainedCondition
                        ? (gainedCondition.Unit, gainedCondition.Condition, false)
                        : (((ConditionRemoved)e).Unit, ((ConditionRemoved)e).Condition, true);
                    _cues.Add(new CombatCue(_t, conditionUnit, Effect: Words.Title(conditionId.Value) + (ending ? " ended" : ""), Condition: conditionId, Ended: ending));
                    Apply(e);
                    Sound(e is ConditionApplied gained ? SoundChoice.Condition(gained.Condition.Value) : null);
                    Moment(e is ConditionApplied ? "condition" : "condition-ends", BeatTiming.Condition * 0.8);
                    _t += InArea ? 0 : DruidFormVolley || PaladinWeapon || RangerVolley || RangerCompanionAttack || FighterCadence ? .06 : BeatTiming.Condition;
                    break;
                case ConcentrationBroken broken:
                    Burst(Puff, TileOf(broken.Caster));
                    Sound("concentration_broken");
                    break;
                case Countered countered:
                    Burst(Magic, TileOf(countered.Caster));
                    Sound("countered");
                    _t += BeatTiming.Impact;
                    break;
                case Downed downed:
                    Burst(Dust, TileOf(downed.Unit));
                    Sound("downed");
                    Apply(e);
                    Moment("downed", BeatTiming.Down * 0.8);
                    _t += InArea ? 0 : BeatTiming.Down;
                    break;
                case Died or UnitOut:
                    PlayLoss(e, e is Died d ? d.Unit : ((UnitOut)e).Unit);
                    break;
                case Revived revived:
                    Burst(Heal, TileOf(revived.Unit));
                    Sound("revived");
                    Apply(e);
                    _t += BeatTiming.Puff;
                    break;
                case CountdownTicked:
                    Sound("ui_countdown_tick");
                    Apply(e);
                    _t += InArea ? 0 : DruidFormVolley || PaladinWeapon || RangerVolley || RangerCompanionAttack || FighterCadence ? .06 : BeatTiming.Condition;
                    break;
                case Spawned spawned:
                    Burst(Puff, spawned.At);
                    Sound("spawned");
                    Apply(e);
                    Moment("spawn", BeatTiming.Puff * 0.8);
                    _t += BeatTiming.Puff;
                    break;
                case Despawned or Transformed:
                    Burst(Puff, TileOf(e is Despawned gone ? gone.Unit : ((Transformed)e).Unit));
                    Apply(e);
                    _t += InArea ? 0 : BeatTiming.Puff;
                    break;
                case TileReacted reaction:
                    PlayReaction(reaction);
                    break;
                case ZoneCreated:
                    Sound(_reaction is null ? "zone_created" : null);
                    Apply(e);
                    Moment("zone", BeatTiming.Zone * 0.8);
                    _t += _reaction is null ? BeatTiming.Zone : 0;
                    break;
                case ZoneEnded:
                    Apply(e);
                    _t += InArea ? 0 : DruidFormVolley || PaladinWeapon || RangerVolley || RangerCompanionAttack || FighterCadence ? .06 : BeatTiming.Condition;
                    break;
                case TerrainAltered altered:
                    PlayTerrain(altered);
                    break;
                case TriggerFired fired:
                    Moment($"trigger-{fired.Id}");
                    break;
                case Said said:
                    _cues.Add(new LineCue(_t, said.Speaker, said.Line, said.Voice));
                    _t += BeatTiming.Said;
                    break;
                case PhaseEntered phase:
                    PlayPhase(phase);
                    break;
                case RoundStarted round:
                    Sound(round.Round == 1 ? "battle_start" : "round_start");
                    Apply(e);
                    break;
                case TurnStarted turn:
                    Sound(_view.Units.FirstOrDefault(u => u.Id == turn.Unit)?.Player is null ? "ui_turn_start" : "ui_your_turn");
                    Apply(e);
                    _t += BeatTiming.Turn;
                    break;
                case BattleEnded:
                    Apply(e);
                    _t += BeatTiming.Finale;
                    break;
                case ReactionOffered:
                    Sound("ui_reaction_prompt");
                    Apply(e);
                    _cues.Add(new MomentCue(_t, BeatPlayer.ReactionMoment));
                    break;
                default:
                    Apply(e);
                    break;
            }
        }

        // Only the ordinary consequences of this reaction belong to its front. A new action, round,
        // turn or reaction starts its own clock; sounds and pops never multiply the wait per victim.
        private static bool ReactionConsequence(BattleEvent e) => e is ZoneCreated or ZoneEnded or Rolled
            or Damaged or ConditionApplied or ConditionRemoved or Downed or Died or UnitOut
            or PassiveTriggered or ConcentrationBroken;

        private double Front(int index)
        {
            var count = _reaction!.Tiles.Length;
            var cap = _reaction.Rule == "conduct" ? BeatTiming.ConductFront : BeatTiming.SurfaceFront;
            return index * Math.Min(BeatTiming.SurfaceRipple, cap / Math.Max(1, count - 1));
        }

        private double ReactionTime(BattleEvent e)
        {
            var unit = e is Rolled roll ? roll.Roller : Touched(e);
            var tile = unit is { } id ? TileOf(id) : null;
            var index = tile is { } at ? _reaction!.Tiles.IndexOf(at) : -1;
            return _reactionStart + (index >= 0 ? Front(index) : BeatTiming.SurfaceFront);
        }

        private void PlayReaction(TileReacted reaction)
        {
            Apply(reaction);
            _reaction = reaction;
            _reactionStart = _t;
            _reactionEnd = _at;
            while (_reactionEnd + 1 < beat.Events.Length && ReactionConsequence(beat.Events[_reactionEnd + 1]))
                _reactionEnd++;
            var (effect, sound) = reaction.Rule switch
            {
                "ignite" or "spread" or "burn_web" => ("fx.flames.fire", "spell_fire_aura"),
                "freeze" => ("fx.ice.frost", "spell_ice"),
                "thaw" => ("fx.misty.mist", "smoke_poof"),
                "douse" => ("fx.poof.white", "smoke_poof"),
                "conduct" => ((string?)null, "spell_lightning"),
                _ => (null, (string?)null),
            };
            Sound(sound);
            var tail = fx.Clip(effect ?? "")?.Seconds ?? BeatTiming.SurfaceHold;
            for (var i = 0; i < reaction.Tiles.Length; i++)
            {
                var at = _t + Front(i);
                var tile = reaction.Tiles[i];
                var fire = reaction.Rule is "ignite" or "spread" or "burn_web";
                Burst(effect, tile, at, scale: fire ? 0.8f : 1, alpha: fire ? 0.7f : 1, steam: reaction.Rule is "thaw" or "douse");
                if (reaction.Rule == "freeze")
                    Burst("fx.dust.snow", tile, at + 0.08);
                if (reaction.Rule == "conduct")
                    _cues.Add(new HazardCue(at, BeatTiming.SurfaceHold, "electrified", tile));
            }
            var front = Front(Math.Max(0, reaction.Tiles.Length - 1));
            _reactionFinish = _t + Math.Max(BeatTiming.SurfaceHold, front + tail);
            Moment("reaction-" + reaction.Rule, Math.Min(0.25, front + 0.12));
        }

        private void PlayWalk(Moved moved)
        {
            for (var i = 1; i < moved.Path.Length; i++)
            {
                _cues.Add(new WalkCue(_t, BeatTiming.Step, moved.Unit, moved.Path[i - 1], moved.Path[i]));
                Footstep(moved.Unit, moved.Path[i]);
                _t += BeatTiming.Step;
                Apply(new Moved(moved.Unit, [moved.Path[i - 1], moved.Path[i]]));
            }
        }

        // Armour clanks on every other tile: under each step it would be a rattle. By the tile, as a walk is one event a tile, and
        // steps are square to the grid, so X + Y is odd and even by turns however it turns.
        private void Footstep(UnitId unit, Tile tile)
        {
            var gear = GearOf(unit);
            if (gear.Flies)
            {
                Sound("flap_wings");
            }
            else if (gear.Heavy)
            {
                Sound("step_heavy");
            }
            else
            {
                Sound(sounds?.Step(_view.Map, tile));
                Sound(gear.Armoured && (tile.X + tile.Y) % 2 == 0 ? "step_armor" : null);
            }
        }

        // A blow is the weapon's sound; anything else is a spell gathering, then the sound of what it makes.
        private void SwingSound(AbilityUsed used, string anim)
        {
            if (used.Ability.Value == "grisk.dig_faster") return; // his authored voice bark carries the order
            if (used.Ability.Value is "ashmaw.cinder_roar" or "ashmaw.ash_shake")
            {
                Sound(used.Ability.Value == "ashmaw.cinder_roar" ? "ashmaw_roar" : "ashmaw_shake");
                return;
            }
            if (_view.Units.FirstOrDefault(u => u.Id == used.Source)?.Sprite is "monsters.kobold_foreman" or "creatures.grisk_bounty"
                && used.Ability.Value == "common.attack")
            {
                Sound(sounds?.Has("kobold_pick") == true ? "kobold_pick" : "swing_blunt");
                return;
            }
            var blow = used.Presentation?.Fx is null && used.Presentation?.Projectile is null || Blows.Contains(anim[(anim.LastIndexOf('.') + 1)..]) || used.Ability.Value=="valor.battle_magic";
            Cry(used.Source, "attack");
            Sound(blow ? SoundChoice.Swing(GearOf(used.Source).Weapon) : SoundChoice.IsSpell(used.Presentation?.Fx) ? "spell_cast" : null);
        }

        private void EffectSound(string? key, double? at = null)
        {
            if (key is not null && sounds?.ForEffect(key) is { } effect)
            {
                _voiced = true;
                Sound(effect, at);
            }
        }

        private void Swing(AbilityUsed used,bool followThrough=false)
        {
            if (fx.HasDamageVariants(used.Presentation?.Fx))
            {
                var materials = beat.Events.Skip(_at + 1).TakeWhile(e => e is not AbilityUsed)
                    .OfType<Damaged>().Select(d => d.Type).Distinct().Take(2).ToArray();
                // An area rolls separately for each victim. Mixed outcomes keep a neutral central release.
                if (materials.Length == 1 && used.Presentation is { } presentation)
                    used = used with { Presentation = presentation with { Fx = fx.ForDamage(presentation.Fx, materials[0]) } };
            }
            var from = TileOf(used.Source);
            var aim = used.Target.Unit is { } unit ? TileOf(unit) : used.Target.Tile;
            // The imp's natural hellfire attack has no equipped bow. Infer its existing
            // fire visuals only for the generic basic attack; explicit presentations win.
            var impBolt = used.Ability.Value == "common.attack"
                && _view.Units.Any(u => u.Id == used.Source && u.Sprite is "bosses.imp.crimson" or "bosses.imp.violet")
                && used.Presentation?.Projectile is null && used.Presentation?.Fx is null
                && used.Presentation?.Anim is null or "attack" or "characters.attack" or "bosses.attack";
            if (impBolt) used = used with { Presentation = new("bosses.attack", "fx.flames.hellfire", "projectiles.fireball") };
            var anim = used.Presentation?.Anim ?? Attack;
            // Refreshed creatures select dedicated visual gestures without changing their rules.
            // The shared rules, effects and legacy variant presentations stay intact.
            var sourceUnit = _view.Units.FirstOrDefault(u => u.Id == used.Source);
            var elementalKey = sourceUnit?.Sprite switch
            {
                "bosses.fire_elemental.azure" => "bosses.fire_elemental.ember",
                "bosses.fire_elemental.radiant" => "bosses.fire_elemental.ember",
                "bosses.fire_elemental.shadow" => "bosses.fire_elemental.ember",
                "bosses.air_elemental.storm" => "bosses.air_elemental.gale",
                "bosses.earth_elemental.magma" => "bosses.earth_elemental.stone",
                "bosses.water_elemental.swamp" => "bosses.water_elemental.sea",
                "bosses.troll.frost" or "bosses.troll.ogre" => "bosses.troll.troll",
                "bosses.dragon.black" or "bosses.dragon.blue" or "bosses.dragon.green" or "bosses.dragon.gold" => "bosses.dragon.red",
                _ => sourceUnit?.Sprite,
            };
            (string? Pose, double Length, double Impact) elemental = (elementalKey, used.Ability.Value, anim) switch
            {
                ("bosses.wraith.wraith", "wraith.life_drain", "bosses.special") => ("bosses.cast", .625, .375),
                ("bosses.wraith.shade", "wraith.life_drain", "bosses.special") => ("bosses.cast", .8, .4),
                ("bosses.wraith.spectre", "wraith.life_drain", "bosses.special") => ("bosses.cast", .8, .4),
                ("bosses.troll.troll", "troll.frenzy_roar", "bosses.buff") => ("bosses.buff", .8, .4),
                ("bosses.golem.basalt", "golem.seismic_slam", "bosses.special") => ("bosses.special", 1, .5),
                ("bosses.golem.basalt", "golem.stone_aegis", "bosses.buff") => ("bosses.buff", .8, .4),
                ("bosses.golem.crystal", "golem.seismic_slam", "bosses.special") => ("bosses.special", 1, .5),
                ("bosses.golem.crystal", "golem.stone_aegis", "bosses.buff") => ("bosses.buff", .8, .4),
                ("bosses.golem.temple", "golem.seismic_slam", "bosses.special") => ("bosses.special", 1, .5),
                ("bosses.golem.temple", "golem.stone_aegis", "bosses.buff") => ("bosses.buff", .8, .4),
                ("bosses.water_elemental.sea", "water_elemental.tidal_crush", "bosses.special") => ("bosses.special", .8, .4),
                ("bosses.water_elemental.sea", "water_elemental.undertow", "bosses.special") => ("bosses.cast", .8, .4),
                ("bosses.dragon.red", "dragon.fire_breath", "bosses.special") => ("bosses.special", 1.2, .5),
                ("bosses.dragon.red", "dragon.frightful_roar", "bosses.special") => ("bosses.cast", 1.2, .5),
                ("bosses.dragon.red", "dragon.cataclysm", "bosses.special") => ("bosses.buff", 1.4, .7),
                ("bosses.air_elemental.gale", "air_elemental.whirlwind", "bosses.special") => ("bosses.special", .8, .4),
                ("bosses.air_elemental.gale", "air_elemental.gale_blast", "bosses.special") => ("bosses.cast", .8, .4),
                ("bosses.earth_elemental.stone", "earth_elemental.tremor", "bosses.special") => ("bosses.special", 1, .5),
                ("bosses.earth_elemental.stone", "golem.stone_aegis", "bosses.buff") => ("bosses.buff", .8, .4),
                ("bosses.fire_elemental.ember", "fire_elemental.flame_surge", "bosses.special") => ("bosses.special", .8, .4),
                ("bosses.fire_elemental.ember", "drake.flame_breath", "beasts.special") => ("bosses.cast", 1, .4),
                _ => (null, 0, 0),
            };
            anim = elemental.Pose ?? anim;
            var clip = used.Presentation?.Fx is { } named ? fx.Clip(named) : null;
            var flies = clip is { Flies: true };
            var effect = flies ? null : used.Presentation?.Fx;
            if (from is not { } source)
            {
                Burst(effect, aim);
                return;
            }
            if(!followThrough)_cues.Add(new AbilityCue(_t, used, source, aim ?? source));
            var cancelled = beat.Events.OfType<Countered>().Any(c => c.Caster == used.Source && c.Ability == used.Ability);
            var waiting = OpenSpellOffer(beat) is { } offer && offer.Actor == used.Source && offer.Ability == used.Ability;
            if (cancelled || waiting)
            {
                // A pending or successfully countered incantation gathers; it never detonates before the answer.
                _cues.Add(new PoseCue(_t, BeatTiming.Cast, used.Source, anim, source, aim));
                Sound("spell_cast");
                _t += BeatTiming.Cast;
                return;
            }
            if(used.Ability.Value=="vanguard.charge"&&!followThrough)
            {
                // Brace, then follow real dash events. Its attack roll starts the arriving strike.
                _cues.Add(new PoseCue(_t,.20,used.Source,"characters.fighter_guard",source,aim));
                _t+=.20;
                return;
            }
            // Directed pulls keep their hand gesture facing the target and apply its FX on contact.
            if (elemental.Pose is not null && used.Ability.Value is "water_elemental.undertow" or "wraith.life_drain" && aim is { } pulled && pulled != source)
            {
                _cues.Add(new PoseCue(_t, elemental.Length, used.Source, anim, source, pulled));
                SwingSound(used, anim);
                EffectSound(effect, _t + elemental.Impact);
                Moment("special-contact", elemental.Impact);
                Burst(effect, pulled, at: _t + elemental.Impact);
                _creaturePoseUntil = Math.Max(_creaturePoseUntil, _t + elemental.Length);
                _t += elemental.Impact;
                return;
            }
            if (aim is not { } target || target == source)
            {
                var length = elemental.Pose is not null ? elemental.Length : used.Ability.Value switch
                {
                    "ashmaw.cinder_roar" => 1.2, // six frames at five fps
                    "ashmaw.ash_shake" => 1.0,
                    "grisk.dig_faster" => 0.7,
                    "cleric.word_of_radiance" or "bard.thunderclap" => .24, // brief prayer; real area saves share the release
                    "troll.frenzy_roar" => 0.8,
                    "golem.seismic_slam" => 1.0,
                    "golem.stone_aegis" => 0.8,
                    _ => BeatTiming.Cast,
                };
                // Match UnitPlan's nearest-opponent facing for both the pose and aimed FX.
                var tone = sourceUnit is null ? UnitTone.Neutral : UnitPlan.ToneOf(sourceUnit.Side);
                var facing = elemental.Pose is null ? null : _view.Units.Where(u => tone switch
                    {
                        UnitTone.Party => UnitPlan.ToneOf(u.Side) == UnitTone.Enemy,
                        UnitTone.Enemy => UnitPlan.ToneOf(u.Side) == UnitTone.Party,
                        _ => false,
                    }).OrderBy(u => Math.Abs(u.At.X - source.X) + Math.Abs(u.At.Y - source.Y))
                    .ThenBy(u => u.Id.Value, StringComparer.Ordinal).FirstOrDefault()?.At;
                _cues.Add(new PoseCue(_t, length, used.Source, anim, facing is null ? null : source, facing));
                if (length != BeatTiming.Cast || FighterWeapon && Blows.Contains(anim[(anim.LastIndexOf('.') + 1)..])) SwingSound(used, anim);
                else Sound(SoundChoice.IsSpell(effect) ? "spell_cast" : null);
                // The golem's fists hit halfway through the clip; its recovery continues
                // while the damage/ground effect resolves, rather than kicking dust on the wind-up.
                var seismic = used.Ability.Value == "golem.seismic_slam";
                var impact = elemental.Pose is not null ? elemental.Impact : seismic ? 0.5 : 0;
                EffectSound(effect, _t + impact);
                if (elemental.Pose is not null && sourceUnit?.Sprite is "bosses.water_elemental.sea" or "bosses.dragon.red"
                    or "bosses.dragon.black" or "bosses.dragon.blue" or "bosses.dragon.green" or "bosses.dragon.gold"
                    or "bosses.troll.troll" or "bosses.troll.frost" or "bosses.troll.ogre"
                    or "bosses.air_elemental.storm" or "bosses.earth_elemental.magma" or "bosses.water_elemental.swamp"
                    or "bosses.golem.basalt" or "bosses.golem.crystal" or "bosses.golem.temple"
                    or "bosses.fire_elemental.azure" or "bosses.fire_elemental.radiant" or "bosses.fire_elemental.shadow")
                    Moment("special-contact", impact);
                // The taller flame body exhales from its mouth, above the shared humanoid body anchor.
                Burst(effect, source, at: _t + impact, toward: clip is { Aimed: true } ? facing : null,
                    lift: elemental.Pose is not null ? used.Ability.Value switch
                    {
                        "drake.flame_breath" => 30,
                        "dragon.fire_breath" => 42,
                        _ => (int?)null,
                    } : null);
                if (seismic || elemental.Pose is not null) _creaturePoseUntil = Math.Max(_creaturePoseUntil, _t + length);
                _t += seismic || elemental.Pose is not null ? impact : length;
                return;
            }

            var reach = Math.Max(Math.Abs(target.X - source.X), Math.Abs(target.Y - source.Y));
            // The sapling's attached vine and the red dragon's jaws are physical reach weapons.
            var naturalReach = used.Ability.Value == "common.attack" && reach <= 2
                && _view.Units.Any(u => u.Id == used.Source && u.Sprite is "bosses.sapling.spring" or "bosses.sapling.autumn" or "bosses.sapling.blossom" or "bosses.dragon.red"
                    or "bosses.dragon.black" or "bosses.dragon.blue" or "bosses.dragon.green" or "bosses.dragon.gold")
                && used.Presentation?.Projectile is null && used.Presentation?.Fx is null
                && anim is "attack" or "characters.attack" or "bosses.attack";
            // Basic ranged attacks infer their projectile from the equipped weapon.
            var plain = !naturalReach && reach > 1 && used.Presentation?.Projectile is null && !flies && anim.EndsWith(Attack, StringComparison.Ordinal);
            if ((plain ? GearOf(used.Source).Weapon == "sling" ? "projectiles.rock" : Arrow : used.Presentation?.Projectile ?? (flies ? used.Presentation?.Fx : null)) is { } key && fx.Shot(key) is { } shot)
            {
                anim = plain ? RangerVolley ? "characters.ranger_draw" : Shoot : anim;
                var flight = Math.Min(BeatTiming.FlightBase + BeatTiming.FlightPerTile * reach, BeatTiming.FlightMost);
                // The authored caster volley winds up once, then releases the remaining real attack rolls as quick rays.
                var ray = (key is "fx.wizard_scorching_ray_shot.fire" or "fx.sorcerer_scorching_ray_shot.fire") && _swings > 0;
                var windup = ray ? .04 : BeatTiming.Windup;
                if (ray) flight = .12;
                if (key == "fx.warlock_eldritch_blast_shot.force")
                {
                    // One charged release, then held-palm follow-up bolts for the engine's real beam rolls.
                    windup = _swings == 0 ? .10 : .02;
                    flight = _swings == 0 ? .12 : .04;
                    if (_swings > 0) anim = "characters.warlock_release";
                }
                if(RangerVolley)
                {
                    windup=_swings==0?.20:.03;flight=_swings==0?.10:.06;
                    if(_swings>0)anim="characters.ranger_release";
                }
                // The boulder and natural hellfire release on their authored hand pose at 0.4 s.
                var boulder = used.Ability.Value == "troll.boulder_toss";
                if (boulder || impBolt) windup = 0.4;
                var length = boulder || impBolt ? Math.Max(0.8, windup + flight) : windup + flight;
                _cues.Add(new PoseCue(_t, length, used.Source, anim, source, target));
                if (boulder || impBolt) _creaturePoseUntil = Math.Max(_creaturePoseUntil, _t + length);
                _cues.Add(new FlightCue(_t + windup, flight, shot, source, target));
                if (boulder) Moment("boulder-release", windup);
                Cry(used.Source, "attack");
                var leaving = SoundChoice.Launch(key, GearOf(used.Source).Weapon);
                Sound(leaving, leaving == "spell_cast" ? _t : _t + windup);     // a spell gathers; a shot goes when it's loosed
                EffectSound(flies ? used.Presentation?.Fx : null, _t + windup);
                _shot = SoundChoice.IsArrow(key);
                _t += windup + flight;
            }
            else if ((reach <= 1 || naturalReach) && Blows.Contains(anim[(anim.LastIndexOf('.') + 1)..]))
            {
                if(FighterWeapon)
                {
                    // Finish the previous four-frame cut before the next actual attack roll's gesture.
                    _t=Math.Max(_t,_creaturePoseUntil);
                    if(used.Ability.Value=="common.attack")anim="characters.fighter_cut";
                    _cues.Add(new LungeCue(_t,.22,used.Source,source,target,anim));
                    _creaturePoseUntil=Math.Max(_creaturePoseUntil,_t+.22);
                    SwingSound(used,anim);_t+=.10; // contact is authored frame two
                }
                else if(PaladinWeapon)
                {
                    _cues.Add(new LungeCue(_t,.30,used.Source,source,target,"characters.paladin_strike"));
                    _creaturePoseUntil=Math.Max(_creaturePoseUntil,_t+.30);
                    SwingSound(used,"characters.paladin_strike");_t+=.10;
                    if(_view.Units.Any(u=>u.Id==used.Source&&u.Conditions.Contains("elemental_weapon")))Burst("fx.paladin_elemental_strike.fire",source);
                }
                else if (DruidFormVolley)
                {
                    var length = .35; // all five authored beast attack frames
                    _cues.Add(new LungeCue(_t,length,used.Source,source,target,anim));
                    _creaturePoseUntil = Math.Max(_creaturePoseUntil,_t+length);
                    SwingSound(used,anim);
                    _t += .14; // the authored bite/swipe impact is frame two
                }
                else
                {
                var length = used.Ability.Value is "ashmaw.maul" or "ashmaw.party_maul" ? 1.0
                    : _view.Units.FirstOrDefault(u => u.Id == used.Source)?.Sprite switch
                    {
                        "monsters.kobold_foreman" or "creatures.grisk_bounty" => 0.75,
                        "bosses.troll.troll" or "bosses.golem.granite" or "bosses.mimic.oak" or "bosses.hound.tan" or "bosses.hound.black" or "bosses.hound.grey" or "bosses.sapling.spring"
                            or "bosses.air_elemental.gale" or "bosses.earth_elemental.stone" or "bosses.fire_elemental.ember" or "bosses.water_elemental.sea" or "bosses.air_elemental.storm" or "bosses.earth_elemental.magma" or "bosses.water_elemental.swamp"
                            or "bosses.golem.basalt" or "bosses.golem.crystal" or "bosses.golem.temple"
                            or "bosses.fire_elemental.azure" or "bosses.fire_elemental.radiant" or "bosses.fire_elemental.shadow"
                            or "beasts.bat.vampire" or "beasts.bear.undead" or "beasts.slime.crystal"
                            or "beasts.spider.phase" or "beasts.wolf.alpha" or "bestiary.crab.deep"
                            or "bestiary.scorpion.black" or "bestiary.warg.rider" or "bosses.mimic.ironbound"
                            or "bosses.troll.frost" or "bosses.troll.ogre"
                            or "bosses.sapling.autumn" or "bosses.sapling.blossom" or "bosses.wraith.shade" or "bosses.wraith.spectre" => 0.8,
                        "bosses.wraith.wraith" => .6,
                        "bosses.dragon.red" or "bosses.dragon.black" or "bosses.dragon.blue" or "bosses.dragon.green" or "bosses.dragon.gold" => 1.0,
                        _ => BeatTiming.Lunge,
                    };
                _cues.Add(new LungeCue(_t, length, used.Source, source, target, anim));
                if (length != BeatTiming.Lunge) _creaturePoseUntil = Math.Max(_creaturePoseUntil, _t + length);
                SwingSound(used, anim);
                _t += length == BeatTiming.Lunge ? BeatTiming.Windup : sourceUnit?.Sprite switch
                {
                    "bosses.dragon.red" or "bosses.dragon.black" or "bosses.dragon.blue" or "bosses.dragon.green" or "bosses.dragon.gold" => .5,
                    "bosses.wraith.wraith" => .3,
                    _ => .4,
                };
                }
            }
            else
            {
                _cues.Add(new PoseCue(_t, BeatTiming.Windup, used.Source, anim, source, target));
                SwingSound(used, anim);
                _t += BeatTiming.Windup;
            }
            EffectSound(effect);
            if (clip is { Aimed: true })
                Burst(effect, source, toward: target);
            else
                Burst(effect, target);
            Moment("attack", -0.1);
        }

        private void Badge(UnitId unit, RollResult roll)
        {
            if (TileOf(unit) is not { } tile)
                return;
            _cues.Add(new BadgeCue(_t, BeatTiming.Badge, unit, tile, roll.Kept, roll.Success));
            Sound("ui_dice_roll");
            Moment("save", 0.1);
            _t += _reaction is not null ? 0 : RangerVolley || RangerCompanionAttack || FighterCadence ? .05 : DruidFormVolley || PaladinWeapon ? .08 : _rolls++ == 0 ? BeatTiming.BadgeHold : BeatTiming.Stagger;   // a second roll is an area's: they resolve together
            _rolled = true;
        }

        private void PlayResolved(AttackResolved resolved)
        {
            if (resolved.Crit)
            {
                Burst(Crit, TileOf(resolved.Target));
                Sound("attack_crit");
                Pop(resolved.Target, CritWord, PopStyle.Crit, 1);
            }
            else if (!resolved.Hit)
            {
                var row=_stackedDamageNumbers?_stackedDamageRows.GetValueOrDefault(resolved.Target)*2:0;
                Pop(resolved.Target, Miss, PopStyle.Damage,row);
                if(_stackedDamageNumbers)_stackedDamageRows[resolved.Target]=row/2+1;
                Sound("attack_miss");
                _cues.Add(new PoseCue(_t, BeatTiming.Impact, resolved.Target, Dodge));
                _t += DruidFormVolley || PaladinWeapon || RangerVolley || RangerCompanionAttack || FighterCadence ? .08 : EldritchVolley ? .08 : InArea ? BeatTiming.Stagger : BeatTiming.Impact;
            }
        }

        private static bool IsDruidForm(string? key) => key is "beasts.wolf.druid" or "beasts.wolf.druid_dire" or "beasts.bear.druid" or "beasts.bear.druid_elder";

        private bool DruidFormVolley => _ability?.Ability.Value == "common.attack"
            && IsDruidForm(_view.Units.FirstOrDefault(u => u.Id == _ability.Source)?.Sprite);

        private bool PaladinWeapon => _ability is {} used && (used.Ability.Value is "crusader.searing_smite" or "avenger.soul_of_vengeance"
            || used.Ability.Value=="common.attack" && _view.Units.Any(u=>u.Id==used.Source&&u.Sprite?.EndsWith("_paladin",StringComparison.Ordinal)==true));
        private bool RangerVolley => _ability?.Ability.Value=="common.attack" && _view.Units.Any(u=>u.Id==_ability.Source && u.Sprite?.EndsWith("_ranger",StringComparison.Ordinal)==true);
        // The refreshed party hound keeps all eight bite frames. Its save/condition badges
        // resolve during that recovery instead of extending an ordinary attack past .8 s.
        private bool RangerCompanionAttack => _ability?.Ability.Value=="common.attack"
            && _view.Units.Any(u=>u.Id==_ability.Source && UnitPlan.ToneOf(u.Side)==UnitTone.Party
                && u.Sprite is "monsters.hound" or "bosses.hound.tan" or "bosses.hound.black" or "bosses.hound.grey");
        private bool FighterWeapon => _ability is {} used && (used.Presentation?.Fx?.StartsWith("fx.fighter_",StringComparison.Ordinal)==true
            || used.Ability.Value=="common.attack" && used.Presentation?.Fx is null && used.Presentation?.Projectile is null
            && (used.Presentation?.Anim is null or "attack" or "characters.attack")
            && _view.Units.Any(u=>u.Id==used.Source&&u.Sprite?.EndsWith("_fighter",StringComparison.Ordinal)==true));
        private bool FighterCadence => FighterWeapon || beat.Events.OfType<PassiveTriggered>().Any(p=>p.Passive is "fighter.indomitable" or "vanguard.unbreakable");
        private bool EldritchVolley => _ability?.Ability.Value == "warlock.eldritch_blast";

        private void PlayDamage(Damaged hit)
        {
            if(FighterWeapon && _ability?.Ability.Value=="common.attack" && _hits==0 && Physical.Contains(hit.Type??""))
                Burst("fx.fighter_weapon_hit.steel",TileOf(hit.Unit));
            if (DruidFormVolley)
            {
                var sprite = _view.Units.First(u=>u.Id==_ability!.Source).Sprite;
                var form = sprite switch { "beasts.wolf.druid"=>"wolf_bite", "beasts.wolf.druid_dire"=>"dire_wolf_bite",
                    "beasts.bear.druid"=>"bear_claw", "beasts.bear.druid_elder"=>"elder_bear_claw", _=>null };
                if(form is not null) Burst("fx.druid_form_"+form+".steel",TileOf(hit.Unit));
            }
            if (_ability?.Ability.Value == "stormcaller.chain_tempest")
                Burst("fx.druid_chain_tempest_bounce.storm",TileOf(hit.Unit));
            if (hit.Amount > 0) _cues.Add(new ImpactCue(_t, BeatTiming.Impact, hit.Unit, hit.Amount));
            if (_reaction is null && fx.HasDamageVariants(_ability?.Presentation?.Fx))
                Burst(fx.ForDamage(_ability?.Presentation?.Fx, hit.Type), TileOf(hit.Unit), scale: .5f, alpha: .4f);
            else
                Burst(_reaction?.Rule == "conduct" ? "fx.shock.storm" : hit.Type is { } type && !Physical.Contains(type) ? Magic : Spark, TileOf(hit.Unit));
            if (hit.Amount > 0)
            {
                // Split fire/radiant damage and domain procs must not overwrite one another's numbers.
                // Reserve row 1 for the critical label, as in the Eldritch volley.
                var row = _stackedDamageNumbers ? _stackedDamageRows.GetValueOrDefault(hit.Unit) * 2
                    : EldritchVolley ? Math.Max(0, _swings - 1) * 2 + _hits : 0;
                Pop(hit.Unit, $"-{hit.Amount}", PopStyle.Damage, row);
                if (_stackedDamageNumbers) _stackedDamageRows[hit.Unit] = row / 2 + 1;
            }
            var length = _view.Units.FirstOrDefault(u => u.Id == hit.Unit)?.Sprite switch
            {
                "monsters.ashmaw" or "creatures.ashmaw_bounty" => 0.5,
                "monsters.kobold_foreman" or "creatures.grisk_bounty" => 2.0 / 3,
                _ => BeatTiming.Impact,
            };
            _cues.Add(new PoseCue(_t, length, hit.Unit, Hurt));
            if (length != BeatTiming.Impact) _creaturePoseUntil = Math.Max(_creaturePoseUntil, _t + length);
            Sound(SoundChoice.Impact(hit.Type, GearOf(hit.Unit).Armoured, _shot));
            Cry(hit.Unit, "hurt");
            Moment("hit", 0.08);
            Apply(hit);
            if (!InArea || _lastAreaDamage != hit.Unit) Land();
            else _rolled = false;
            if (InArea) _lastAreaDamage = hit.Unit;
        }

        // A blow takes its moment; the rest of an area effect's targets follow close behind it.
        private void Land()
        {
            if (_reaction is not null)
                return;
            if (!InArea)
                _t += RangerVolley || FighterCadence ? (_hits++ == 0 ? .08 : .02) : PaladinWeapon ? (_hits++ == 0 ? .10 : .03) : DruidFormVolley ? (_hits++ == 0 ? .12 : .04) : EldritchVolley ? (_hits++ == 0 ? .08 : .02) : _hits++ == 0 ? BeatTiming.Impact : BeatTiming.Stagger;
            else if (!_rolled)
                _t += BeatTiming.Stagger;
            _rolled = false;
        }

        private void Pop(UnitId unit, string text, PopStyle style, int row = 0)
        {
            if (TileOf(unit) is { } tile)
                _cues.Add(new PopCue(_t, BeatTiming.Pop, unit, tile, text, style, row));
        }

        private void PlayFall(Fell fell)
        {
            if (TileOf(fell.Unit) is not { } tile)
                return;
            _cues.Add(new FallCue(_t, BeatTiming.Fall, fell.Unit, tile, fell.Levels));
            Sound(fell.IntoDeep ? "fell_deep" : "fell");
            if (!fell.IntoDeep)
                Burst(Dust, tile, _t + BeatTiming.Fall);
            if (_hold < BeatTiming.Fall)
                _hold = BeatTiming.Fall;
        }

        private void PlayLoss(BattleEvent e, UnitId unit)
        {
            var length = _view.Units.FirstOrDefault(u => u.Id == unit)?.Sprite switch
            {
                "monsters.ashmaw" or "creatures.ashmaw_bounty" => 4.0 / 3,
                "monsters.kobold_foreman" or "creatures.grisk_bounty" => 1.0,
                _ => BeatTiming.Down,
            };
            _cues.Add(new PoseCue(_t, length, unit, Down));
            var fallen = _t + (length != BeatTiming.Down ? length : _reaction is not null ? BeatTiming.Condition : BeatTiming.Down);
            if (length != BeatTiming.Down) _creaturePoseUntil = Math.Max(_creaturePoseUntil, fallen);
            Cry(unit, "death");
            Sound("died", fallen);
            Burst(Puff, TileOf(unit), fallen);
            _cues.Add(new ApplyCue(fallen, e));
            _t = InArea ? _t : fallen;     // in an area they all fall together, and the others carry on
        }

        private void PlayTerrain(TerrainAltered altered)
        {
            if (_collapsing)
            {
                _t += BeatTiming.Ripple;
            }
            else
            {
                var rumble = _big ? BeatTiming.Rumble : BeatTiming.SmallRumble;
                Sound("terrain_shift");
                _cues.Add(new ShakeCue(_t, rumble + (_big ? BeatTiming.Collapse : BeatTiming.Slide)));
                _t += rumble;
                _collapsing = _big;
            }
            foreach (var tile in altered.Tiles)
                Burst(Dust, tile);
            Apply(altered);
            Moment(_big ? "collapse" : "terrain", 0.04);
            _hold = _big ? BeatTiming.Collapse : BeatTiming.SmallCollapse;
        }

        private void PlayPhase(PhaseEntered phase)
        {
            _cues.Add(new PoseCue(_t, BeatTiming.Phase, phase.Unit, Special));
            _cues.Add(new ShakeCue(_t, BeatTiming.Phase * 0.6));
            Burst(Pillar, TileOf(phase.Unit));
            Moment("phase", BeatTiming.Phase * 0.5);
            // A threshold phase triggered inline must not delay the remaining area targets.
            if (!InArea) _t += BeatTiming.Phase;
        }
    }

    /// <summary>The way a step from one tile to another goes, for a unit's facing.</summary>
    internal static System.Numerics.Vector2 Way(Tile from, Tile to) => new(to.X - from.X, to.Y - from.Y);

    internal const string WalkAnim = Walk;
    internal const string HurtAnim = Hurt;
}
