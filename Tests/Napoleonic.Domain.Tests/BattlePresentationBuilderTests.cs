using Napoleonic.Domain;
using Xunit;

namespace Napoleonic.Domain.Tests;

public sealed class BattlePresentationBuilderTests
{
    private static CampaignAttackResult Result(int attackerLosses, int defenderLosses, bool captured) =>
        new("a", "d",
            new CombatResult([6, 4], [5, 3], attackerLosses, defenderLosses),
            captured, captured ? "attacker" : "defender",
            sourceBattalions: captured ? 1 : 4,
            targetBattalions: captured ? 3 : 2);

    [Fact]
    public void ZeroLossCaptureProducesDecisiveAttackerVictoryAndCheers()
    {
        var scene = BattlePresentationBuilder.Build("French", "Austrian", Result(0, 2, true));

        Assert.Equal(BattleOutcome.AttackerDecisiveVictory, scene.Outcome);
        Assert.True(scene.AttackerCelebrates);
        Assert.Contains(scene.Beats, beat => beat.Kind == BattleBeatKind.TerritoryCaptured);
        Assert.Contains(scene.Beats, beat => beat.Kind == BattleBeatKind.AttackerCheers);
    }

    [Fact]
    public void CaptureAfterAttackerLossesIsCostlyVictory()
    {
        var scene = BattlePresentationBuilder.Build("French", "Austrian", Result(1, 2, true));

        Assert.Equal(BattleOutcome.AttackerCostlyVictory, scene.Outcome);
        Assert.True(scene.TerritoryCaptured);
    }

    [Fact]
    public void EqualCasualtiesWithoutCaptureAreStalemate()
    {
        var scene = BattlePresentationBuilder.Build("French", "Austrian", Result(1, 1, false));

        Assert.Equal(BattleOutcome.BloodyStalemate, scene.Outcome);
        Assert.Contains(scene.Beats, beat => beat.Kind == BattleBeatKind.Stalemate);
        Assert.False(scene.AttackerCelebrates);
        Assert.False(scene.DefenderCelebrates);
    }

    [Fact]
    public void AttackerLosingAllComparisonsTriggersDefenderVictory()
    {
        var scene = BattlePresentationBuilder.Build("French", "Austrian", Result(2, 0, false));

        Assert.Equal(BattleOutcome.DefenderDecisiveVictory, scene.Outcome);
        Assert.True(scene.DefenderCelebrates);
        Assert.Contains(scene.Beats, beat => beat.Kind == BattleBeatKind.AttackerRetreats);
    }
}
