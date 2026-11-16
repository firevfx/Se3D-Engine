using System.Numerics;


public struct AssetProperties
{
    public EntityMobility mobility { get; set; }
    public ShapeType shape { get; set; }
    public BodyType type { get; set; }
}

public enum EntityMobility
{
    Static,
    Dynamic
}
