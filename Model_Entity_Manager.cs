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

    public static ref LevelEntity<ModelEntity> GetLevelEntity(int slot) => ref _levelModels[slot];
    public static ref TransientEntity<ModelEntity> GetTransientEntity(int slot) => ref _transientModels[slot];

    public static ref ModelEntity GetLevelModelEntity(int slot) => ref _levelModels[slot].Base;
    public static ref ModelEntity GetTransientModelEntity(int slot) => ref _transientModels[slot].Base;


    // Amount of struct entities
    public static int LevelEntityAmount;
    public static int TransientEntityAmount;

    public static void BumpTransientGeneration(int slot) => _transientModels[slot].GenerationCounter++;
    

    public static void AssignStcLevelModel(Matrix4x4 Matrix, int fixedIndex, int assetInd)
    {
        LvlStcModelPool.AddActiveSlot(fixedIndex);
        StoreLevelAsset(Matrix, fixedIndex, assetInd);
        LevelEntityAmount++;
    }

    public static void AssignDynLevelModel(Matrix4x4 Matrix, int fixedIndex, int assetInd)
    {
        LvlDynModelPool.AddActiveSlot(fixedIndex);
        StoreLevelAsset(Matrix, fixedIndex, assetInd);
        LevelEntityAmount++;
        
    }

    public static int AssignStcTransientModel(Matrix4x4 Matrix, int assetInd)
    {
        int freeSlot = TraStcModelPool.FindFreeSlot();
        TraStcModelPool.RemoveFreeSlot(freeSlot);
        TraStcModelPool.AddActiveSlot(freeSlot);
        StoreTransientAsset(Matrix, freeSlot, assetInd);
        TransientEntityAmount++;
        return freeSlot;
    }

    public static int AssignDynTransientModel(Matrix4x4 Matrix, int assetInd)
    {
        int freeSlot = TraDynModelPool.FindFreeSlot();
        TraDynModelPool.RemoveFreeSlot(freeSlot);
        TraDynModelPool.AddActiveSlot(freeSlot);
        StoreTransientAsset(Matrix, freeSlot, assetInd);
        TransientEntityAmount++;
        return freeSlot;
    }


    public static void StoreLevelAsset(Matrix4x4 matrix, int fixedStructIndex, int assetIndex)
    {
        var modelData = new ModelEntity(matrix, assetIndex);
        _levelModels[fixedStructIndex] = new LevelEntity<ModelEntity>(modelData, fixedStructIndex);
    }

    public static void StoreTransientAsset(Matrix4x4 matrix, int structIndex, int assetIndex)
    {
        int gen = _transientModels[structIndex].GenerationCounter;
        var modelData = new ModelEntity(matrix, assetIndex);
        _transientModels[structIndex] = new TransientEntity<ModelEntity>(modelData, structIndex);
        Console.WriteLine($"StructIndex: {structIndex}, AssetIndex: {assetIndex}");
        _transientModels[structIndex].GenerationCounter = gen;
        
    }


    public static void SetLevelMatrix(int slot, Matrix4x4 matrix)
    {
        var entity = GetLevelEntity(slot).Base;
        entity.transformMatrix = matrix;
        _levelModels[slot].Base = entity;
    }

    public static void SetTransientMatrix(int slot, Matrix4x4 matrix)
    {
        var entity = GetTransientEntity(slot).Base;
        entity.transformMatrix = matrix;
        _transientModels[slot].Base = entity;
    }

}

