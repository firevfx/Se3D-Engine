using System.Numerics;
using Se3D.PhysicsHandles;
public class PhysicsShapeSetup
{
    public PhysicsShapeSetup(Se3DPhysicsWorld world, MasterBuffers buffers)
    {
        SetupPhysicsShapes(world, buffers);
        SetupInstancedPhysicsShapes(world, buffers);
    }

    public void SetupPhysicsShapes(Se3DPhysicsWorld world, MasterBuffers buffers)
    {
        Se3DArray<int> lvlStcActiveInd = new Se3DArray<int>(ModelEntityManager.LvlStcModelPool.Pool.ActiveIndices);
        Se3DArray<int> lvlDynActiveInd = new Se3DArray<int>(ModelEntityManager.LvlDynModelPool.Pool.ActiveIndices);

        int lvlStcCutoff = Math.Min(ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff, lvlStcActiveInd.Length);
        for(int i = 0; i < lvlStcCutoff; i++)
        {
            int index = lvlStcActiveInd[i];
            ref var lvlStcModelEnt = ref ModelEntityManager.GetLevelModelEntity(index);
            ref var matrix = ref ModelEntityManager.GetLevelModelMatrix(index);
            Matrix4x4.Decompose(matrix, out Vector3 scale, out Quaternion rot, out Vector3 pos);
            int assetIdx = lvlStcModelEnt.AssetIndex;

            BodyType bodyType = AssetManager.assetProps[assetIdx].type;
            ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
            Kind kind = Kind.Level;
            ref var mesh = ref AssetManager.GetMeshRecord(assetIdx);

            /// assigns shape indices
            int shapeIndex = Se3DPhysicsShapes.ChooseShape(world, buffers, mesh, bodyType, shapeType, pos, rot, scale, index, assetIdx, kind);
            lvlStcModelEnt.ShapeIndex = shapeIndex;
        }

        int lvlDynCutoff = Math.Min(ModelEntityManager.LvlDynModelPool.Pool.ActiveCountCutoff, lvlDynActiveInd.Length);
        for(int i = 0; i < lvlDynCutoff; i++)
        {
            int index = lvlDynActiveInd[i];
            ref var lvlDynModelEnt = ref ModelEntityManager.GetLevelModelEntity(index);
            ref var matrix = ref ModelEntityManager.GetLevelModelMatrix(index);
            Matrix4x4.Decompose(matrix, out Vector3 scale, out Quaternion rot, out Vector3 pos);
            int assetIdx = lvlDynModelEnt.AssetIndex;

            BodyType bodyType = AssetManager.assetProps[assetIdx].type;
            ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
            Kind kind = Kind.Level;
            ref var mesh = ref AssetManager.GetMeshRecord(assetIdx);

            /// assigns shape indices
            int shapeIndex = Se3DPhysicsShapes.ChooseShape(world, buffers, mesh, bodyType, shapeType, pos, rot, scale, index, assetIdx, kind);
            lvlDynModelEnt.ShapeIndex = shapeIndex;
        }
    }

    public void SetupInstancedPhysicsShapes(Se3DPhysicsWorld world, MasterBuffers buffers)
    {
        Se3DArray<int> lvlStcInstActiveInd = new Se3DArray<int>(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveIndices);

        int lvlStcInstCutoff = Math.Min(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveCountCutoff, lvlStcInstActiveInd.Length);
        for(int i = 0; i < lvlStcInstCutoff; i++)
        {
            int index = lvlStcInstActiveInd[i];
            ref var instlvlModelEnt = ref InstancedEntityManager.GetInstLevelModelEntity(index);
            for(int m = instlvlModelEnt.MatrixStartIndex; m < instlvlModelEnt.MatrixEndIndex; m++)
            {
                Matrix4x4 matrix = InstancedEntityManager.GetLevelMatrix(m);
                Matrix4x4.Decompose(matrix, out Vector3 scale, out Quaternion rot, out Vector3 pos);
                int assetIdx = instlvlModelEnt.AssetIndex;

                BodyType bodyType = AssetManager.assetProps[assetIdx].type;
                ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
                Kind kind = Kind.Level;
                ref var mesh = ref AssetManager.GetMeshRecord(assetIdx);
                int shapeIndex = Se3DPhysicsShapes.ChooseShape(world, buffers, mesh, bodyType, shapeType, pos, rot, scale, index, assetIdx, kind);

                /// assigns shape indices
                //instlvlModelEnt.ShapeIndex = shapeIndex; /// Will figute this part out later as to how to store the shape indicies
            }
        
        }
    }

}