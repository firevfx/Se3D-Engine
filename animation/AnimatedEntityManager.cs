using System.Numerics;

public static class AnimatedEntityManager
{
    private static readonly TransientEntity<AnimatedEntity>[] _transientModels = new TransientEntity<AnimatedEntity>[Se3DAlloc.TransientModelAlloc];
    private static readonly LevelEntity<AnimatedEntity>[] _levelModels = new LevelEntity<AnimatedEntity>[Se3DAlloc.LevelModelAlloc];


    public static LevelEntityPool LvlDynAnimatedPool = new LevelEntityPool(Se3DAlloc.LevelModelAlloc);
    public static TransientEntityPool TraDynAnimatedPool = new TransientEntityPool(Se3DAlloc.TransientModelAlloc);

    public static ref LevelEntity<AnimatedEntity> GetLevelEntity(int slot) => ref _levelModels[slot];
    public static ref TransientEntity<AnimatedEntity> GetTransientEntity(int slot) => ref _transientModels[slot];

    public static ref AnimatedEntity GetLevelModelEntity(int slot) => ref _levelModels[slot].Base;
    public static ref AnimatedEntity GetTransientModelEntity(int slot) => ref _transientModels[slot].Base;

    public static ref Matrix4x4 GetLevelModelMatrix(int slot) => ref _levelModels[slot].Base.transformMatrix;
    public static ref Matrix4x4 GetTransientModelMatrix(int slot) => ref _transientModels[slot].Base.transformMatrix;


    // Amount of struct entities
    public static int LevelEntityAmount;
    public static int TransientEntityAmount;

    public static void BumpTransientGeneration(int slot) => _transientModels[slot].GenerationCounter++;
    
    public static void AssignDynLevelModel(Matrix4x4 Matrix, int fixedIndex, int meshStart, int meshCount)
    {
        LvlDynAnimatedPool.AddActiveSlot(fixedIndex);
        StoreLevelAsset(Matrix, fixedIndex, meshStart, meshCount);
        LevelEntityAmount++;
        
    }


    public static int AssignDynTransientModel(Matrix4x4 Matrix, int meshStart, int meshCount)
    {
        int freeSlot = TraDynAnimatedPool.FindFreeSlot();
        TraDynAnimatedPool.RemoveFreeSlot(freeSlot);
        TraDynAnimatedPool.AddActiveSlot(freeSlot);
        StoreTransientAsset(Matrix, freeSlot, meshStart, meshCount);
        TransientEntityAmount++;
        return freeSlot;
    }


    public static void StoreLevelAsset(Matrix4x4 matrix, int fixedStructIndex, int meshStart, int meshCount)
    {
        var modelData = new AnimatedEntity(ref matrix, meshStart, meshCount);
        _levelModels[fixedStructIndex] = new LevelEntity<AnimatedEntity>(modelData, fixedStructIndex);
    }

    public static void StoreTransientAsset(Matrix4x4 matrix, int structIndex, int meshStart, int meshCount)
    {
        int gen = _transientModels[structIndex].GenerationCounter;
        var modelData = new AnimatedEntity(ref matrix, meshStart, meshCount);
        _transientModels[structIndex] = new TransientEntity<AnimatedEntity>(modelData, structIndex);
        _transientModels[structIndex].GenerationCounter = gen;
        
    }

}

