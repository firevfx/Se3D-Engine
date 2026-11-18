using System.Numerics;
using Se3D.PhysicsHandles;
using Se3D.ObjectWrappers;

public class CollisionWrappers
{
    public struct Se3DObjectCollider
    {
        public readonly ShapeType ShapeType;
        public readonly BodyType BodyType;
    
        public Se3DObjectCollider(ref Se3DObject obj, ShapeType type, BodyType bodyType)
        {
            ShapeType = type;
            BodyType = bodyType;
            Create(ref obj);
        }

        private void Create(ref Se3DObject obj)
        {
            ref var entity = ref ModelEntityManager.GetTransientModelEntity(obj.structIndex);
            var world = Se3DPhysics.World;
           
            (Vector3 finalPos, Vector3 finalScale, Vector3 offset) = 
                Se3DPhysicsShapes.CalculateBEPUTransforms(obj.AssetIndex, obj.Position, obj.Rotation, obj.Scale);
            
            int shapeIndex = Se3DPhysicsShapes.ChooseShape(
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
            obj.HasCollisionShape();

        }
    }
}