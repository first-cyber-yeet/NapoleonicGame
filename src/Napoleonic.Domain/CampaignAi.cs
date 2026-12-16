namespace Napoleonic.Domain;

/// <summary>Difficulty tuning for the first campaign AI.</summary>
public enum AiDifficulty
{
    Easy,
    Normal,
    Hard
}

/// <summary>
/// A deterministic, rules-bound Risk-style campaign opponent. It evaluates only public
/// campaign state and issues the same deployments and attacks available to the player.
/// </summary>
public sealed class CampaignAi
{
    private readonly AiDifficulty _difficulty;

    public CampaignAi(AiDifficulty difficulty = AiDifficulty.Normal) => _difficulty = difficulty;

    public string? ChooseReinforcementRegion(CampaignState state, string factionId)
    {
        ArgumentNullException.ThrowIfNull(state);
        var candidates = state.RegionIds
            .Where(id => state.GetOwner(id) == factionId)
            .Select(id => new
            {
                Id = id,
                Threat = state.GetRegion(id).NeighbourIds.Count(n => state.GetOwner(n) != factionId),
                EnemyPressure = state.GetRegion(id).NeighbourIds
                    .Where(n => state.GetOwner(n) != factionId)
                    .Sum(n => state.GetBattalions(n)),
                FriendlySupport = state.GetRegion(id).NeighbourIds
                    .Where(n => state.GetOwner(n) == factionId)
                    .Sum(n => state.GetBattalions(n)),
                Troops = state.GetBattalions(id),
                StrategicValue = state.GetRegion(id).NeighbourIds.Count
            })
            .Where(x => x.Threat > 0)
            .OrderByDescending(x => x.EnemyPressure - x.FriendlySupport * 0.45 - x.Troops * 0.8 + x.Threat * 1.5 + x.StrategicValue * 0.15)
            .ThenBy(x => x.Id, StringComparer.Ordinal)
            .FirstOrDefault();

        // If every region is safe, reinforce the weakest garrison.
        return candidates?.Id ?? state.RegionIds
            .Where(id => state.GetOwner(id) == factionId)
            .OrderBy(id => state.GetBattalions(id))
            .ThenBy(id => id, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    public (string SourceId, string TargetId)? ChooseAttack(CampaignState state, string factionId)
    {
        ArgumentNullException.ThrowIfNull(state);
        var aggression = _difficulty switch
        {
            AiDifficulty.Easy => 1.25,
            AiDifficulty.Hard => -1.0,
            _ => 0.0
        };

        return state.RegionIds
            .Where(id => state.GetOwner(id) == factionId && state.GetBattalions(id) >= 3)
            .SelectMany(sourceId => state.GetRegion(sourceId).NeighbourIds
                .Where(targetId => state.GetOwner(targetId) != factionId)
                .Select(targetId => new
                {
                    SourceId = sourceId,
                    TargetId = targetId,
                    Attackers = state.GetBattalions(sourceId),
                    Defenders = state.GetBattalions(targetId),
                    TargetNeighbours = state.GetRegion(targetId).NeighbourIds,
                    SourceNeighbours = state.GetRegion(sourceId).NeighbourIds
                }))
            .Select(x => new
            {
                x.SourceId,
                x.TargetId,
                Score = x.Attackers - x.Defenders * 1.55
                    + x.TargetNeighbours.Count(n => state.GetOwner(n) == factionId) * 0.35
                    - x.TargetNeighbours.Count(n => state.GetOwner(n) != factionId) * 0.15
                    + x.SourceNeighbours.Count(n => state.GetOwner(n) == factionId) * 0.1
            })
            .Where(x => x.Score >= aggression)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.TargetId, StringComparer.Ordinal)
            .Select(x => ((string SourceId, string TargetId)?)(x.SourceId, x.TargetId))
            .FirstOrDefault();
    }
}
