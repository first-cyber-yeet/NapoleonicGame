using Napoleonic.Domain;
using Xunit;

namespace Napoleonic.Domain.Tests;

public sealed class CampaignStateTests
{
    private static CampaignState CreateCampaign() => CampaignState.Create(
        [
            new Faction("a", "France", "#315A91"),
            new Faction("b", "Austria", "#D7D1C4")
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
        Assert.Equal(3, campaign.GetBattalions("west"));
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
            [new Faction("a", "A", "#112233"), new Faction("b", "B", "#445566")],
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
            [new Faction("a", "A", "#112233"), new Faction("b", "B", "#445566")],
            [
                new CampaignRegion("one", "One", "a", 3, "plains", ["two"]),
                new CampaignRegion("two", "Two", "b", 2, "plains", [])
            ],
            "a"));
    }

    [Fact]
    public void EndTurnAdvancesFactionAndTurnCounter()
    {
        var campaign = CreateCampaign();
        campaign.EndTurn();
        Assert.Equal("b", campaign.ActiveFactionId);
        campaign.EndTurn();
        Assert.Equal("a", campaign.ActiveFactionId);
        Assert.Equal(2, campaign.TurnNumber);
    }
}
