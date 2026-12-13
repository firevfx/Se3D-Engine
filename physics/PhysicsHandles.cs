using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities;
using BepuUtilities.Memory;
using System.Numerics;

namespace Se3D.PhysicsHandles
{
    public struct DynamicPhysicsHandle
    {
        public BodyHandle Handle;
        public int Owner;
        public Kind Kind;
        public Vector3 Offset;
        public ShapeType Shape;

        public DynamicPhysicsHandle(int owner, BodyHandle handle, Kind _kind, Vector3 offset)
        {
            Owner = owner;
            Handle = handle;
            Kind = _kind;
            Offset = offset;
        }
    }

    public struct StaticPhysicsHandle
    {
        public StaticHandle Handle;
        public int Owner;
        public Kind kind;

        public StaticPhysicsHandle(int owner, StaticHandle handle, Kind _kind)
        {
            Owner = owner;
            Handle = handle;
            kind = _kind;
        }
    }

    public enum Kind
    {
        Level,
        Transient
    }
}