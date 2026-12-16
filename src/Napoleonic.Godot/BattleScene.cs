using Godot;
using System;
using System.Collections.Generic;

namespace Napoleonic.GodotApp;

/// <summary>
/// Lightweight procedural 2D battle vignette. Casualties and damaged scenery are
/// moved into persistent collections and are deliberately never removed during
/// the battle, so the field visibly remembers what happened.
/// Call PlayBattle with losses from the authoritative campaign combat result.
/// </summary>
public partial class BattleScene : Node2D
{
    [Export] public int StartingVisualSoldiersPerSide { get; set; } = 12;
    [Export] public float CasualtyInterval { get; set; } = 0.42f;

    private readonly List<Soldier> _attackers = new();
    private readonly List<Soldier> _defenders = new();
    private readonly List<Corpse> _fallen = new();
    private readonly List<Ruin> _ruins = new();
    private readonly List<Vector2> _smoke = new();
    private readonly RandomNumberGenerator _rng = new();

    private int _attackerLosses;
    private int _defenderLosses;
    private int _attackerLossesShown;
    private int _defenderLossesShown;
    private bool _captured;
    private bool _playing;
    private bool _finished;
    private bool _attackerVictory;
    private float _elapsed;
    private float _nextCasualty;
    private float _smokeClock;
    private string _headline = "BATTLE IN PROGRESS";
    private string _subline = "Awaiting campaign combat result";

    private readonly Color _attackerColor = new("#263f69");
    private readonly Color _defenderColor = new("#8c3430");
    private readonly Color _groundColor = new("#8b8068");
    private readonly Color _corpseColor = new("#302d2a");

    private sealed class Soldier
    {
        public Vector2 Position;
        public float Phase;
        public bool Retreating;\n        public bool Cheering;
        public Soldier(Vector2 position, float phase) { Position = position; Phase = phase; }
    }

    private sealed record Corpse(Vector2 Position, Color Uniform, float Rotation);
    private sealed record Ruin(Vector2 Position, float Width, float Height, float Damage);

    public override void _Ready()
    {
        _rng.Randomize();
        ResetBattlefield();
        QueueRedraw();
    }

    /// <summary>
    /// Starts the visual replay. Loss counts must be taken from CombatResult;
    /// this scene does not roll dice or decide who wins.
    /// </summary>
    public void PlayBattle(int attackerLosses, int defenderLosses, bool territoryCaptured)
    {
        if (attackerLosses < 0 || defenderLosses < 0)
            throw new ArgumentOutOfRangeException(nameof(attackerLosses), "Casualty counts cannot be negative.");

        ResetBattlefield();
        _attackerLosses = attackerLosses;
        _defenderLosses = defenderLosses;
        _captured = territoryCaptured;
        _attackerVictory = territoryCaptured;
        _playing = true;
        _finished = false;
        _headline = "THE ENGAGEMENT";
        _subline = "The lines advance";
        QueueRedraw();
    }

    private void ResetBattlefield()
    {
        // Reset only when a genuinely new battle scene is started. During a battle,
        // fallen soldiers and wreckage are never cleared or recycled.
        _attackers.Clear();
        _defenders.Clear();
        _fallen.Clear();
        _ruins.Clear();
        _smoke.Clear();
        _attackerLossesShown = 0;
        _defenderLossesShown = 0;
        _elapsed = 0;
        _nextCasualty = CasualtyInterval;
        _smokeClock = 0;
        _playing = false;
        _finished = false;

        var count = Math.Max(Math.Max(4, StartingVisualSoldiersPerSide), Math.Max(_attackerLosses, _defenderLosses) + 3);
        for (var i = 0; i < count; i++)
        {
            _attackers.Add(new Soldier(new Vector2(90 + (i % 4) * 25, 245 + (i / 4) * 28), i * .8f));
            _defenders.Add(new Soldier(new Vector2(520 + (i % 4) * 25, 245 + (i / 4) * 28), i * .7f));
        }

        // Scenery is intentionally simple and procedural; destruction remains visible.
        _ruins.Add(new Ruin(new Vector2(300, 225), 44, 50, 0));
        _ruins.Add(new Ruin(new Vector2(420, 300), 54, 42, 0));
    }

    public override void _Process(double delta)
    {
        if (!_playing)
            return;

        _elapsed += (float)delta;
        _smokeClock += (float)delta;

        // Advance formations until casualties or the final line is reached.
        foreach (var soldier in _attackers)
            soldier.Position.X = Mathf.Min(270, soldier.Position.X + (float)delta * 9f);
        foreach (var soldier in _defenders)
            soldier.Position.X = Mathf.Max(350, soldier.Position.X - (float)delta * 3f);

        if (_elapsed >= _nextCasualty)
        {
            _nextCasualty += CasualtyInterval;
            ApplyNextCasualty();
        }

        if (_smokeClock >= 1.15f)
        {
            _smokeClock = 0;
            if (_ruins.Exists(r => r.Damage > 0))
                _smoke.Add(new Vector2(_rng.RandfRange(280, 455), _rng.RandfRange(195, 315)));
        }

        if (_attackerLossesShown >= _attackerLosses &&
            _defenderLossesShown >= _defenderLosses &&
            _elapsed > Math.Max(2.5f, (_attackerLosses + _defenderLosses) * CasualtyInterval + 0.7f))
            FinishBattle();

        QueueRedraw();
    }

    private void ApplyNextCasualty()
    {
        var attackerPending = _attackerLossesShown < _attackerLosses;
        var defenderPending = _defenderLossesShown < _defenderLosses;
        if (!attackerPending && !defenderPending)
            return;

        // Alternate sides when possible so both sets of losses are legible.
        var takeAttacker = attackerPending &&
            (!defenderPending || _attackerLossesShown <= _defenderLossesShown);

        if (takeAttacker)
        {
            var index = _attackers.Count - 1;
            if (index >= 0)
            {
                var soldier = _attackers[index];
                _fallen.Add(new Corpse(soldier.Position, _attackerColor, _rng.RandfRange(-.35f, .35f)));
                _attackers.RemoveAt(index);
            }
            _attackerLossesShown++;
        }
        else
        {
            var index = _defenders.Count - 1;
            if (index >= 0)
            {
                var soldier = _defenders[index];
                _fallen.Add(new Corpse(soldier.Position, _defenderColor, _rng.RandfRange(-.35f, .35f)));
                _defenders.RemoveAt(index);
            }
            _defenderLossesShown++;
        }

        // Progressive battlefield damage. Once damaged, the ruin stays damaged.
        if (_ruins.Count > 0)
        {
            var ruinIndex = Math.Min(_fallen.Count / 2, _ruins.Count - 1);
            var old = _ruins[ruinIndex];
            _ruins[ruinIndex] = old with { Damage = Math.Min(1f, old.Damage + .22f) };
        }

        _subline = $"Casualties: {_attackerLossesShown} attacking / {_defenderLossesShown} defending";
    }

    private void FinishBattle()
    {
        _playing = false;
        _finished = true;

        if (_captured)
        {
            _headline = "POSITION CAPTURED";
            _subline = "The attackers occupy the ground. The fallen remain on the field.";
            foreach (var soldier in _attackers)
                soldier.Position.X = Mathf.Min(330, soldier.Position.X + 18);
        }
        else if (_attackerLosses > _defenderLosses)
        {
            _headline = "DEFENCE HOLDS";
            _subline = "The attackers withdraw; the defenders hold their position.";
            foreach (var soldier in _attackers)
                soldier.Retreating = true;
        }
        else if (_attackerLosses == _defenderLosses)
        {
            _headline = "BLOODY STALEMATE";
            _subline = "Neither side takes the position. The field remains scarred.";
        }
        else
        {
            _headline = "ATTACKERS HOLD THE FIELD";
            _subline = "The defenders fall back; surviving attackers regroup.";
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        var bounds = new Rect2(0, 0, 640, 420);
        DrawRect(bounds, new Color("#b5a17b"));
        DrawRect(new Rect2(0, 175, 640, 150), _groundColor);
        DrawLine(new Vector2(0, 174), new Vector2(640, 174), new Color("#d2c19a"), 2);

        // Scars and craters remain visible after the action has ended.
        foreach (var ruin in _ruins)
        {
            var rect = new Rect2(ruin.Position - new Vector2(ruin.Width / 2, ruin.Height / 2),
                new Vector2(ruin.Width, ruin.Height));
            DrawRect(rect, Color.Lerp(new Color("#665d4c"), new Color("#282725"), ruin.Damage));
            DrawLine(rect.Position, rect.Position + new Vector2(rect.Size.X, rect.Size.Y),
                new Color("#39332d"), 3 + ruin.Damage * 3);
            if (ruin.Damage > .35f)
                DrawLine(rect.Position + new Vector2(rect.Size.X, 0),
                    rect.Position + new Vector2(0, rect.Size.Y), new Color("#39332d"), 2);
        }

        foreach (var position in _smoke)
        {
            DrawCircle(position, 12, new Color(0.25f, 0.24f, 0.22f, .22f));
            DrawCircle(position + new Vector2(7, -10), 8, new Color(0.3f, 0.29f, 0.27f, .15f));
        }

        foreach (var corpse in _fallen)
        {
            var side = new Vector2(Mathf.Cos(corpse.Rotation), Mathf.Sin(corpse.Rotation));
            DrawLine(corpse.Position - side * 8, corpse.Position + side * 8, _corpseColor, 5);
            DrawCircle(corpse.Position + new Vector2(9, -1), 3.2f, new Color("#c6ad8c"));
            DrawCircle(corpse.Position + new Vector2(1, 5), 2.2f, corpse.Uniform);
        }

        foreach (var soldier in _attackers)
            DrawSoldier(soldier, _attackerColor);
        foreach (var soldier in _defenders)
            DrawSoldier(soldier, _defenderColor);

        DrawRect(new Rect2(0, 0, 640, 64), new Color("#171d26"));
        DrawString(ThemeDB.FallbackFont, new Vector2(20, 27), _headline,
            HorizontalAlignment.Left, -1, 18, new Color("#e8d8bc"));
        DrawString(ThemeDB.FallbackFont, new Vector2(20, 49), _subline,
            HorizontalAlignment.Left, -1, 12, new Color("#c5a46d"));
        DrawString(ThemeDB.FallbackFont, new Vector2(20, 397),
            $"ATTACKERS  {_attackers.Count} alive   {_attackerLossesShown} fallen",
            HorizontalAlignment.Left, -1, 12, _attackerColor.Lightened(.5f));
        DrawString(ThemeDB.FallbackFont, new Vector2(350, 397),
            $"DEFENDERS  {_defenders.Count} alive   {_defenderLossesShown} fallen",
            HorizontalAlignment.Left, -1, 12, _defenderColor.Lightened(.5f));
    }

    private void DrawSoldier(Soldier soldier, Color uniform)
    {
        var p = soldier.Position;
        var direction = soldier.Retreating ? -1 : 1;
        DrawCircle(p + new Vector2(0, -8), 4, new Color("#d7c3a2"));
        DrawLine(p + new Vector2(0, -4), p + new Vector2(0, 8), uniform, 6);
        DrawLine(p + new Vector2(0, 1), p + new Vector2(7 * direction, 7), uniform.Darkened(.15f), 3);
        DrawLine(p + new Vector2(0, 8), p + new Vector2(-4 * direction, 15), new Color("#292a2b"), 3);
        DrawLine(p + new Vector2(0, 8), p + new Vector2(4 * direction, 15), new Color("#292a2b"), 3);
        DrawLine(p + new Vector2(2 * direction, -2), p + new Vector2(13 * direction, -12),
            new Color("#4b4030"), 2);
    }
}
