using System.Numerics;

using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities;
using BepuUtilities.Memory;

using Se3D.PhysicsHandles;


public class PhysicsWrappers
{
    public Se3DPhysicsWorld World => PhysicsWorld.World;
    
    public void ChangeBodyPosition(in Se3DObjectCollider collider, Vector3 newPos) => World.ChangeBodyPosition(collider.ShapeIndex, newPos);
    public void ChangeBodyOrientation( in Se3DObjectCollider collider, Quaternion newRot) => World.ChangeBodyOrientation(collider.ShapeIndex, newRot);

    public void SetVelocity(in Se3DObjectCollider collider, Vector3 vel)
    {
        int shapeInd = collider.ShapeIndex;
        World.SetBodyVelocity(shapeInd, vel);
    }

    public Vector3 GetVelocity(in Se3DObjectCollider collider)
    {
        int shapeInd = collider.ShapeIndex;
        return World.GetBodyVelocity(shapeInd);
    }


}