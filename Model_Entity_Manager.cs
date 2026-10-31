using System.Numerics;

public static class ModelEntityManager
{
    private static readonly TransientEntity<ModelEntity>[] _transientModels = new TransientEntity<ModelEntity>[Se3DAlloc.TransientModelAlloc];
    private static readonly LevelEntity<ModelEntity>[] _levelModels = new LevelEntity<ModelEntity>[Se3DAlloc.LevelModelAlloc];

    public static ReadOnlySpan<TransientEntity<ModelEntity>> TransientModels => _transientModels;
    public static ReadOnlySpan<LevelEntity<ModelEntity>> LevelModels => _levelModels;

    public static LevelEntityPool LvlStcModelPool = new LevelEntityPool(Se3DAlloc.LevelModelAlloc);
    public static LevelEntityPool LvlDynModelPool = new LevelEntityPool(Se3DAlloc.LevelModelAlloc);

    public static TransientEntityPool TraStcModelPool = new TransientEntityPool(Se3DAlloc.TransientModelAlloc);
    public static TransientEntityPool TraDynModelPool = new TransientEntityPool(Se3DAlloc.TransientModelAlloc);

    public static LevelEntityPool LvlPhysicsModelPool = new LevelEntityPool(Se3DAlloc.LevelModelAlloc);
    public static TransientEntityPool TraPhysicsModelPool = new TransientEntityPool(Se3DAlloc.TransientModelAlloc);


    public static void BumpTransientGeneration(int slot) => _transientModels[slot].GenerationCounter++;
    

    public static void AssignStcLevelModel(Matrix4x4 Matrix, int fixedIndex)
    {
        LvlStcModelPool.AddActiveSlot(fixedIndex);
        StoreLevelAsset(Matrix, fixedIndex);
        
    }

    public static void AssignDynLevelModel(Matrix4x4 Matrix, int fixedIndex)
    {
        LvlDynModelPool.AddActiveSlot(fixedIndex);
        StoreLevelAsset(Matrix, fixedIndex);
        
    }

    public static void AssignStcTransientModel(Matrix4x4 Matrix, int structIndex)
    {
        TraStcModelPool.RemoveFreeSlot(structIndex);
        TraStcModelPool.AddActiveSlot(structIndex);
        StoreTransientAsset(Matrix, structIndex);
    }

    public static void AssignDynTransientModel(Matrix4x4 Matrix, int structIndex)
    {
        TraDynModelPool.RemoveFreeSlot(structIndex);
        TraDynModelPool.AddActiveSlot(structIndex);
        StoreTransientAsset(Matrix, structIndex);
    }


    public static void AssignPhysicsLevelModel(Matrix4x4 Matrix, int fixedIndex)
    {
        StoreLevelAsset(Matrix, fixedIndex);
        LvlPhysicsModelPool.AddActiveSlot(fixedIndex);
    }

    public static void AssignPhysicsTransientModel(Matrix4x4 Matrix, int structIndex)
    {
        StoreTransientAsset(Matrix, structIndex);
        TraPhysicsModelPool.AddActiveSlot(structIndex);
    }



  
    public static void StoreLevelAsset(Matrix4x4 matrix, int fixedIndex)
    {
        var modelData = new ModelEntity(matrix);
        _levelModels[fixedIndex] = new LevelEntity<ModelEntity>(modelData, fixedIndex);
    }

    public static void StoreTransientAsset(Matrix4x4 matrix, int structIndex)
    {
        int gen = _transientModels[structIndex].GenerationCounter;
        var modelData = new ModelEntity(matrix);
        _transientModels[structIndex] = new TransientEntity<ModelEntity>(modelData, structIndex);
        _transientModels[structIndex].GenerationCounter = gen;
        
    }


    public static void SetLevelMatrix(int slot, Matrix4x4 matrix)
    {
        var entity = _levelModels[slot].Base;
        entity.transformMatrix = matrix;
        _levelModels[slot].Base = entity;
    }

}

