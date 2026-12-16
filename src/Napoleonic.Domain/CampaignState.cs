namespace Napoleonic.Domain;

/// <summary>A political faction as it exists in the campaign's chosen start date.</summary>
public sealed record Faction(string Id, string Name, string ColorHex);

/// <summary>
/// A playable modern-inspired region. Geometry is deliberately stored separately so map
/// data can be replaced without changing campaign rules.
/// </summary>
public sealed record CampaignRegion(
    string Id,
    string Name,
    string InitialOwnerId,
    int InitialBattalions,
    string Terrain,
    IReadOnlyList<string> NeighbourIds,
    string? HistoricalNote = null);

public sealed record CampaignAttackResult(
    string SourceRegionId,
    string TargetRegionId,
    CombatResult Combat,
    bool TerritoryCaptured,
    string NewOwnerId,
    int SourceBattalions,
    int TargetBattalions);

/// <summary>Pure campaign rules. The Godot layer is responsible for rolling and displaying dice.</summary>
public sealed class CampaignState
{
    private readonly Dictionary<string, Faction> _factions;
    private readonly Dictionary<string, CampaignRegion> _definitions;
    private readonly Dictionary<string, string> _owners;
    private readonly Dictionary<string, int> _garrisons;
    private readonly List<string> _turnOrder;

    public int TurnNumber { get; private set; } = 1;
    public int ActiveFactionIndex { get; private set; }
    public string PlayerFactionId { get; }
    public string ActiveFactionId => _turnOrder[ActiveFactionIndex];
    public int ReinforcementsRemaining { get; private set; }
    public IReadOnlyCollection<Faction> Factions => _factions.Values;
    public IReadOnlyCollection<string> RegionIds => _definitions.Keys;

    private CampaignState(
        IEnumerable<Faction> factions,
        IEnumerable<CampaignRegion> regions,
        string playerFactionId)
    {
        _factions = factions.ToDictionary(f => f.Id);
        _definitions = regions.ToDictionary(r => r.Id);
        _owners = _definitions.ToDictionary(pair => pair.Key, pair => pair.Value.InitialOwnerId);
        _garrisons = _definitions.ToDictionary(pair => pair.Key, pair => pair.Value.InitialBattalions);
        _turnOrder = _factions.Keys.OrderBy(id => id, StringComparer.Ordinal).ToList();
        PlayerFactionId = playerFactionId;
        ValidateSetup();
        ActiveFactionIndex = _turnOrder.IndexOf(playerFactionId);
        ReinforcementsRemaining = CalculateReinforcements(playerFactionId);
    }

    public static CampaignState Create(
        IEnumerable<Faction> factions,
        IEnumerable<CampaignRegion> regions,
        string playerFactionId)
    {
        ArgumentNullException.ThrowIfNull(factions);
        ArgumentNullException.ThrowIfNull(regions);
        return new CampaignState(factions, regions, playerFactionId);
    }

    public string GetOwner(string regionId) => _owners[regionId];
    public int GetBattalions(string regionId) => _garrisons[regionId];
    public CampaignRegion GetRegion(string regionId) => _definitions[regionId];
    public int GetTerritoryCount(string factionId) =>
        _owners.Count(pair => pair.Value == factionId);
    public int GetTotalBattalions(string factionId) =>
        _owners.Where(pair => pair.Value == factionId).Sum(pair => _garrisons[pair.Key]);

    public bool AreAdjacent(string firstRegionId, string secondRegionId) =>
        _definitions.TryGetValue(firstRegionId, out var first) &&
        first.NeighbourIds.Contains(secondRegionId, StringComparer.Ordinal);

    public void Deploy(string regionId, int battalions)
    {
        EnsurePlayerTurn();
        if (battalions <= 0 || battalions > ReinforcementsRemaining)
            throw new ArgumentOutOfRangeException(nameof(battalions), "Deployment must be positive and within the remaining reinforcement pool.");
        EnsureRegion(regionId);
        if (GetOwner(regionId) != PlayerFactionId)
            throw new InvalidOperationException("Reinforcements can only be deployed in your own regions.");

        _garrisons[regionId] = checked(_garrisons[regionId] + battalions);
        ReinforcementsRemaining -= battalions;
    }

    public CampaignAttackResult Attack(
        string sourceRegionId,
        string targetRegionId,
        IReadOnlyList<int> attackerDice,
        IReadOnlyList<int> defenderDice,
        int attackerBonus = 0,
        int defenderBonus = 0)
    {
        EnsurePlayerTurn();
        EnsureRegion(sourceRegionId);
        EnsureRegion(targetRegionId);
        if (GetOwner(sourceRegionId) != PlayerFactionId)
            throw new InvalidOperationException("Attacks must originate in one of your own regions.");
        if (GetOwner(targetRegionId) == PlayerFactionId)
            throw new InvalidOperationException("You cannot attack your own region.");
        if (!AreAdjacent(sourceRegionId, targetRegionId))
            throw new InvalidOperationException("The target region is not adjacent.");
        if (_garrisons[sourceRegionId] < 2)
            throw new InvalidOperationException("At least two battalions are required to attack.");

        var combat = CombatResolver.Resolve(attackerDice, defenderDice,
            _garrisons[sourceRegionId], _garrisons[targetRegionId], attackerBonus, defenderBonus);

        _garrisons[sourceRegionId] -= combat.AttackerLosses;
        _garrisons[targetRegionId] -= combat.DefenderLosses;

        var captured = _garrisons[targetRegionId] == 0;
        if (captured)
        {
            _owners[targetRegionId] = _owners[sourceRegionId];
            var moving = _garrisons[sourceRegionId] - 1;
            _garrisons[sourceRegionId] = 1;
            _garrisons[targetRegionId] = moving;
        }

        return new CampaignAttackResult(sourceRegionId, targetRegionId, combat, captured,
            GetOwner(targetRegionId), _garrisons[sourceRegionId], _garrisons[targetRegionId]);
    }

    public void EndTurn()
    {
        EnsurePlayerTurn();
        // AI factions are temporarily skipped until their decision-making task is implemented.
        ActiveFactionIndex = (ActiveFactionIndex + 1) % _turnOrder.Count;
        if (ActiveFactionIndex == 0)
            TurnNumber++;
        while (ActiveFactionId != PlayerFactionId)
        {
            ActiveFactionIndex = (ActiveFactionIndex + 1) % _turnOrder.Count;
            if (ActiveFactionIndex == 0)
                TurnNumber++;
        }
        ReinforcementsRemaining = CalculateReinforcements(PlayerFactionId);
    }

    private int CalculateReinforcements(string factionId) =>
        Math.Max(3, GetTerritoryCount(factionId) / 3);

    private void EnsurePlayerTurn()
    {
        if (ActiveFactionId != PlayerFactionId)
            throw new InvalidOperationException("This prototype only allows the human faction to issue commands.");
    }

    private void EnsureRegion(string regionId)
    {
        if (!_definitions.ContainsKey(regionId))
            throw new KeyNotFoundException($"Unknown region '{regionId}'.");
    }

    private void ValidateSetup()
    {
        if (_factions.Count < 2)
            throw new ArgumentException("A campaign requires at least two factions.");
        if (_factions.Values.Any(f => string.IsNullOrWhiteSpace(f.Id) || string.IsNullOrWhiteSpace(f.Name)))
            throw new ArgumentException("Faction IDs and names must be non-empty.");
        if (!_factions.ContainsKey(PlayerFactionId))
            throw new ArgumentException("The selected player faction does not exist.");
        if (_definitions.Count == 0)
            throw new ArgumentException("A campaign requires at least one region.");
        if (_definitions.Values.Any(r => !_factions.ContainsKey(r.InitialOwnerId)))
            throw new ArgumentException("Every region must have a valid initial owner.");
        if (_definitions.Values.Any(r => r.InitialBattalions < 1))
            throw new ArgumentException("Every region must start with at least one battalion.");
        foreach (var region in _definitions.Values)
        {
            foreach (var neighbourId in region.NeighbourIds)
            {
                if (!_definitions.TryGetValue(neighbourId, out var neighbour))
                    throw new ArgumentException($"Region '{region.Id}' references missing neighbour '{neighbourId}'.");
                if (!neighbour.NeighbourIds.Contains(region.Id, StringComparer.Ordinal))
                    throw new ArgumentException($"Adjacency must be symmetric: '{region.Id}' and '{neighbourId}'.");
            }
        }
        if (_factions.Values.Any(f => string.IsNullOrWhiteSpace(f.ColorHex) ||
            !GodotColorValidator.IsHexColor(f.ColorHex)))
            throw new ArgumentException("Faction colours must be #RRGGBB hex values.");
    }
}

/// <summary>Small engine-independent colour validation helper.</summary>
internal static class GodotColorValidator
{
    public static bool IsHexColor(string value) =>
        value.Length == 7 && value[0] == '#' && value[1..].All(Uri.IsHexDigit);
}
