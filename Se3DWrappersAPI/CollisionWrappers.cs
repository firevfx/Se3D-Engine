using System.Numerics;
using Se3D.PhysicsHandles;

public class CollisionWrappers
{

}

public struct Se3DObjectCollider
{
    public readonly ShapeType ShapeType;
    public readonly BodyType BodyType;
    private int RawShapeIndex;
    public readonly int ShapeIndex => RawShapeIndex;

    public Se3DObjectCollider(ref Se3DObject obj, ShapeType type, BodyType bodyType)
    {
        ShapeType = type;
        BodyType = bodyType;
        Create(ref obj);
    }

    private void Create(ref Se3DObject obj)
    {
        var world = PhysicsWorld.World;
        ref var entity = ref ModelEntityManager.GetTransientModelEntity(obj.structIndex);
        (Vector3 finalPos, Vector3 finalScale, Vector3 offset) = 
            Se3DPhysicsShapes.CalculateBEPUTransforms(obj.AssetIndex, obj.Position, obj.Rotation, obj.Scale);
        
        int shapeIndex = Se3DPhysicsShapes.ApplySimpleShape(
            world,
            BodyType,
            ShapeType,
            finalPos,
            obj.Rotation,
            finalScale,
            offset, 
            obj.structIndex,
            Kind.Transient
        );
        entity.ShapeIndex = shapeIndex;

        RawShapeIndex = shapeIndex;
        
        /// probably not the best practice
        obj.HasCollisionShape(this);

    }

    internal void ChangeBodyPosition(Vector3 newPos)
    {
        if(BodyType == BodyType.Static) return;

        var world = PhysicsWorld.World;
        world.ChangeBodyPosition(RawShapeIndex, newPos);
    }

    internal void ChangeBodyOrientation(Quaternion newRot)
    {
        if(BodyType == BodyType.Static) return;

        var world = PhysicsWorld.World;
        world.ChangeBodyOrientation(RawShapeIndex, newRot);
    }
}