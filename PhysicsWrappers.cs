using System.Numerics;

using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities;
using BepuUtilities.Memory;

using Se3D.PhysicsHandles;


public static class Se3DPhysics
{
    public static Se3DPhysicsWorld World;

    public static BodyHandle GetBodyHandle(int index)
    {
        return World.shapeManager.DynamicHandles[index].Handle;
    }

    public static StaticHandle GetStaticHandle(int index)
    {
        return World.shapeManager.StaticHandles[index].Handle;
    }

    public static void ChangeBodyPosition(Vector3 newPos, int index)
    {
        BodyHandle handle = GetBodyHandle(index);
        BodyReference body= World.sim.Bodies[handle];
        body.Pose.Position = newPos;
        body.Awake = true;
    }

    public static void ChangeBodyOrientation(Quaternion newRot, int index)
    {
        BodyHandle handle = GetBodyHandle(index);
        BodyReference body = World.sim.Bodies[handle];
        body.Pose.Orientation = newRot;
        body.Awake = true;
    }

    public static Vector3 GetBodyVelocity(int index)
    {
        BodyHandle handle = GetBodyHandle(index);
        BodyReference body = World.sim.Bodies[handle];
        return body.Velocity.Linear; 
    }

}