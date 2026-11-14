using System.Numerics;

namespace Se3D.AssetProperties
{
    public struct AssetProperties
    {
        public EntityMobility mobility { get; init; }
        public ShapeType shape { get; init; }
        public BodyType type { get; init; }
    }

    public enum EntityMobility
    {
        Static,
        Dynamic
    }

    public enum ShapeType
    {
        None,
        Box,
        Plane,
        Sphere,
        Capsule,
        Cylinder
    }

    public enum BodyType
    {
        Static,
        Dynamic,
        Kinematic,
        Trigger,
        SoftBody
    }


}