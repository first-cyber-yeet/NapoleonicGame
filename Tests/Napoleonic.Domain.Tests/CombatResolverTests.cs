using Napoleonic.Domain;
using Xunit;

namespace Napoleonic.Domain.Tests;

public sealed class CombatResolverTests
{
    [Fact]
    public void DefenderWinsWhenDiceTie()
    {
        var result = CombatResolver.Resolve([5], [5], attackerBattalions: 4, defenderBattalions: 2);

        Assert.Equal(1, result.AttackerLosses);
        Assert.Equal(0, result.DefenderLosses);
    }

    [Fact]
    public void HigherAttackerDieCausesDefenderLoss()
    {
        var result = CombatResolver.Resolve([6], [4], attackerBattalions: 3, defenderBattalions: 1);

        Assert.Equal(0, result.AttackerLosses);
        Assert.Equal(1, result.DefenderLosses);
    }

    [Fact]
    public void DiceAreSortedBeforeComparison()
    {
        var result = CombatResolver.Resolve([4, 6], [4, 5], attackerBattalions: 5, defenderBattalions: 2);

        Assert.Equal(new[] { 6, 4 }, result.AttackerDice);
        Assert.Equal(new[] { 5, 4 }, result.DefenderDice);
        Assert.Equal(1, result.AttackerLosses);
        Assert.Equal(1, result.DefenderLosses);
    }

    [Fact]
    public void BonusCanChangeTheOutcome()
    {
        var result = CombatResolver.Resolve([4], [5], attackerBattalions: 3, defenderBattalions: 1, attackerBonus: 1);

        Assert.Equal(1, result.DefenderLosses);
    }

    [Fact]
    public void AttackerCannotRollWithEveryBattalion()
    {
        Assert.Throws<ArgumentException>(() =>
            CombatResolver.Resolve([6, 5, 4], [3], attackerBattalions: 3, defenderBattalions: 1));
    }

    [Fact]
    public void DiceOutsideStandardRangeAreRejected()
    {
        Assert.Throws<ArgumentException>(() =>
            CombatResolver.Resolve([7], [3], attackerBattalions: 2, defenderBattalions: 1));
    }
}
