using System.Numerics;

internal static class PhysicsWorld
{
    internal static Se3DPhysicsWorld World;

    internal static void Set(Se3DPhysicsWorld world)
    {
        World = world;
    }
}