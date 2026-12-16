using Napoleonic.Domain;
using Xunit;

namespace Napoleonic.Domain.Tests;

public sealed class CampaignStateTests
{
    private static CampaignState CreateCampaign() => CampaignState.Create(
        [
            new Faction("a", "France"),
            new Faction("b", "Austria")
        ],
        [
            new CampaignRegion("west", "West", "a", 5, "plains", ["east"]),
            new CampaignRegion("east", "East", "b", 2, "hills", ["west"])
        ],
        "a");

    [Fact]
    public void CampaignStartsWithPlayerTurnAndReinforcements()
    {
        var campaign = CreateCampaign();
        Assert.Equal("a", campaign.ActiveFactionId);
        Assert.Equal(3, campaign.ReinforcementsRemaining);
        Assert.Equal(1, campaign.TurnNumber);
    }

    [Fact]
    public void DeploymentConsumesPoolAndAddsGarrison()
    {
        var campaign = CreateCampaign();
        campaign.Deploy("west", 2);
        Assert.Equal(7, campaign.GetBattalions("west"));
        Assert.Equal(1, campaign.ReinforcementsRemaining);
    }

    [Fact]
    public void AttackCanCaptureAndMovesArmyButLeavesOneBehind()
    {
        var campaign = CreateCampaign();
        var result = campaign.Attack("west", "east", [6, 6, 6], [1, 1]);
        Assert.True(result.TerritoryCaptured);
        Assert.Equal("a", campaign.GetOwner("east"));
        Assert.Equal(1, campaign.GetBattalions("west"));
        Assert.Equal(4, campaign.GetBattalions("east"));
    }

    [Fact]
    public void NonAdjacentAttackIsRejected()
    {
        var campaign = CampaignState.Create(
            [new Faction("a", "A"), new Faction("b", "B")],
            [
                new CampaignRegion("one", "One", "a", 3, "plains", []),
                new CampaignRegion("two", "Two", "b", 2, "plains", [])
            ],
            "a");
        Assert.Throws<InvalidOperationException>(() => campaign.Attack("one", "two", [6], [1]));
    }

    [Fact]
    public void AdjacencyMustBeSymmetric()
    {
        Assert.Throws<ArgumentException>(() => CampaignState.Create(
            [new Faction("a", "A"), new Faction("b", "B")],
            [
                new CampaignRegion("one", "One", "a", 3, "plains", ["two"]),
                new CampaignRegion("two", "Two", "b", 2, "plains", [])
            ],
            "a"));
    }

    [Fact]
    public void EndTurnRunsAiAndReturnsControlToPlayer()
    {
        var campaign = CreateCampaign();
        var before = campaign.GetBattalions("east");

        campaign.EndTurn(new Random(1234));

        Assert.Equal("a", campaign.ActiveFactionId);
        Assert.Equal(2, campaign.TurnNumber);
        Assert.Equal(3, campaign.ReinforcementsRemaining);
        Assert.True(campaign.GetBattalions("east") >= before + 3);
    }

    [Fact]
    public void AiPlannerChoosesAnExposedBorderForReinforcements()
    {
        var campaign = CreateCampaign();
        var ai = new CampaignAi(AiDifficulty.Normal);

        Assert.Equal("east", ai.ChooseReinforcementRegion(campaign, "b"));
    }

    [Fact]
    public void AiCanOnlySelectAnAdjacentEnemyAsAttackTarget()
    {
        var campaign = CampaignState.Create(
            [new Faction("a", "A"), new Faction("b", "B")],
            [
                new CampaignRegion("west", "West", "a", 3, "plains", ["east", "rear"]),
                new CampaignRegion("east", "East", "b", 1, "plains", ["west"]),
                new CampaignRegion("rear", "Rear", "a", 1, "plains", ["west"])
            ],
            "a");
        var ai = new CampaignAi(AiDifficulty.Hard);
        var choice = ai.ChooseAttack(campaign, "a");

        Assert.NotNull(choice);
        Assert.Equal("west", choice.Value.SourceId);
        Assert.Equal("east", choice.Value.TargetId);
    }
}
