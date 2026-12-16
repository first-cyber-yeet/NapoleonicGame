namespace Napoleonic.Domain;

public sealed record Territory(
    string Id,
    string Name,
    string OwnerFactionId,
    int Battalions,
    TerrainType Terrain)
{
    public Territory WithOwner(string factionId, int battalions) =>
        this with { OwnerFactionId = factionId, Battalions = battalions };

    public Territory WithBattalions(int battalions) =>
        this with { Battalions = battalions };
}

public enum TerrainType
{
    Plains,
    Forest,
    Hills,
    Mountains,
    Urban,
    Marsh,
    Desert,
    Tundra
}
