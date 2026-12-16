namespace Napoleonic.Domain;

/// <summary>
/// Describes losses from one dice-comparison round. Territory capture is a campaign-state
/// decision and must only occur after the defender's remaining battalions reach zero.
/// </summary>
public sealed record CombatResult(
    IReadOnlyList<int> AttackerDice,
    IReadOnlyList<int> DefenderDice,
    int AttackerLosses,
    int DefenderLosses);

public static class CombatResolver
{
    public static CombatResult Resolve(
        IReadOnlyList<int> attackerDice,
        IReadOnlyList<int> defenderDice,
        int attackerBattalions,
        int defenderBattalions,
        int attackerBonus = 0,
        int defenderBonus = 0)
    {
        ArgumentNullException.ThrowIfNull(attackerDice);
        ArgumentNullException.ThrowIfNull(defenderDice);

        if (attackerBattalions < 2)
            throw new ArgumentOutOfRangeException(nameof(attackerBattalions), "An attack requires at least two battalions in the source territory.");
        if (defenderBattalions < 1)
            throw new ArgumentOutOfRangeException(nameof(defenderBattalions));
        if (attackerDice.Count is < 1 or > 3 || attackerDice.Count > attackerBattalions - 1)
            throw new ArgumentException("Attacker may roll one to three dice, but must leave one battalion behind.", nameof(attackerDice));
        if (defenderDice.Count is < 1 or > 2 || defenderDice.Count > defenderBattalions)
            throw new ArgumentException("Defender may roll one or two dice, up to its garrison size.", nameof(defenderDice));
        if (attackerDice.Any(die => die is < 1 or > 6) || defenderDice.Any(die => die is < 1 or > 6))
            throw new ArgumentException("Dice values must be between 1 and 6.");

        var attack = attackerDice.OrderDescending().ToArray();
        var defense = defenderDice.OrderDescending().ToArray();
        var attackerLosses = 0;
        var defenderLosses = 0;

        for (var i = 0; i < Math.Min(attack.Length, defense.Length); i++)
        {
            if (attack[i] + attackerBonus > defense[i] + defenderBonus)
                defenderLosses++;
            else
                attackerLosses++; // Defender wins ties.
        }

        return new CombatResult(attack, defense, attackerLosses, defenderLosses);
    }
}
