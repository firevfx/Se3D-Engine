using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities;
using BepuUtilities.Memory;
using System.Numerics;

public struct CollisionData
{
    public Vector3 ContactPoint;
    public Vector3 ContactNormal;
    public CollidableReference a;
    public CollidableReference b;

}