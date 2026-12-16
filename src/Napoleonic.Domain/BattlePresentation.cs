namespace Napoleonic.Domain;

public enum BattleOutcome
{
    AttackerDecisiveVictory,
    AttackerCostlyVictory,
    AttackerTacticalAdvantage,
    DefenderHolds,
    DefenderDecisiveVictory,
    BloodyStalemate
}

public enum BattleBeatKind
{
    Opening,
    DiceClash,
    AttackerCasualties,
    DefenderCasualties,
    DefenderBreaks,
    AttackerRetreats,
    TerritoryCaptured,
    AttackerCheers,
    DefenderCheers,
    Stalemate
}

/// <summary>A presentation instruction derived from the authoritative campaign combat result.</summary>
public sealed record BattleBeat(BattleBeatKind Kind, string Message, int Count = 0);

public sealed record BattlePresentation(
    BattleOutcome Outcome,
    IReadOnlyList<BattleBeat> Beats,
    bool TerritoryCaptured,
    bool AttackerCelebrates,
    bool DefenderCelebrates);

/// <summary>
/// Converts resolved Risk-style combat into a short sequence for the battle-scene renderer.
/// This class never rolls dice or changes campaign state.
/// </summary>
public static class BattlePresentationBuilder
{
    public static BattlePresentation Build(
        string attackerName,
        string defenderName,
        CampaignAttackResult result)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attackerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(defenderName);
        ArgumentNullException.ThrowIfNull(result);

        var combat = result.Combat;
        var captured = result.TerritoryCaptured;
        var outcome = Classify(combat, captured);
        var beats = new List<BattleBeat>
        {
            new(BattleBeatKind.Opening, $"{attackerName} attacks {defenderName}."),
            new(BattleBeatKind.DiceClash,
                $"Dice: {string.Join(", ", combat.AttackerDice)} against {string.Join(", ", combat.DefenderDice)}.")
        };

        if (combat.AttackerLosses > 0)
            beats.Add(new(BattleBeatKind.AttackerCasualties,
                $"{attackerName} loses battalions.", combat.AttackerLosses));

        if (combat.DefenderLosses > 0)
            beats.Add(new(BattleBeatKind.DefenderCasualties,
                $"{defenderName} loses battalions.", combat.DefenderLosses));

        if (captured)
        {
            beats.Add(new(BattleBeatKind.DefenderBreaks, $"{defenderName}'s defence collapses."));
            beats.Add(new(BattleBeatKind.TerritoryCaptured,
                $"{attackerName} captures the territory. Remaining attackers occupy the position.",
                result.TargetBattalions));
            beats.Add(new(BattleBeatKind.AttackerCheers, $"{attackerName} celebrates the victory."));
        }
        else if (outcome == BattleOutcome.BloodyStalemate)
        {
            beats.Add(new(BattleBeatKind.Stalemate,
                "Both sides suffer losses. The defenders retain the territory."));
        }
        else if (outcome == BattleOutcome.DefenderDecisiveVictory)
        {
            beats.Add(new(BattleBeatKind.AttackerRetreats,
                $"{attackerName}'s assault is broken. Survivors retreat."));
            beats.Add(new(BattleBeatKind.DefenderCheers, $"{defenderName} holds the line."));
        }
        else
        {
            beats.Add(new(BattleBeatKind.AttackerRetreats,
                $"{attackerName} withdraws. {defenderName} retains the territory."));
            beats.Add(new(BattleBeatKind.DefenderCheers, $"{defenderName} celebrates the defence."));
        }

        return new BattlePresentation(outcome, beats, captured,
            AttackerCelebrates: captured,
            DefenderCelebrates: !captured && outcome is BattleOutcome.DefenderHolds or BattleOutcome.DefenderDecisiveVictory);
    }

    private static BattleOutcome Classify(CombatResult combat, bool captured)
    {
        if (captured)
            return combat.AttackerLosses == 0
                ? BattleOutcome.AttackerDecisiveVictory
                : BattleOutcome.AttackerCostlyVictory;

        if (combat.AttackerLosses == combat.DefenderLosses)
            return BattleOutcome.BloodyStalemate;

        if (combat.AttackerLosses > combat.DefenderLosses)
            return combat.DefenderLosses == 0
                ? BattleOutcome.DefenderDecisiveVictory
                : BattleOutcome.DefenderHolds;

        return BattleOutcome.AttackerTacticalAdvantage;
    }
}
