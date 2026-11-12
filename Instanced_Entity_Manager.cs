using System.Numerics;
using Microsoft.VisualBasic;

public static class InstancedEntityManager
{
    private static readonly TransientEntity<InstancedModelEntity>[] _transientInstModels = new TransientEntity<InstancedModelEntity>[Se3DAlloc.TransientModelAlloc];
    private static readonly LevelEntity<InstancedModelEntity>[] _levelInstModels = new LevelEntity<InstancedModelEntity>[Se3DAlloc.LevelModelAlloc];

    public static ReadOnlySpan<TransientEntity<InstancedModelEntity>> TransientInstModels => _transientInstModels;
    public static ReadOnlySpan<LevelEntity<InstancedModelEntity>> LevelInstModels => _levelInstModels;

    public static LevelEntityPool LvlStcInstModelPool = new LevelEntityPool(Se3DAlloc.LevelModelAlloc);
    public static TransientEntityPool TraStcInstModelPool = new TransientEntityPool(Se3DAlloc.TransientModelAlloc);

    public static ref LevelEntity<InstancedModelEntity> GetInstLevelEntity(int slot) => ref _levelInstModels[slot];
    public static ref TransientEntity<InstancedModelEntity> GetInstTransientEntity(int slot) => ref _transientInstModels[slot];

    public static ref InstancedModelEntity GetInstLevelModelEntity(int slot) => ref _levelInstModels[slot].Base;
    public static ref InstancedModelEntity GetInstTransientModelEntity(int slot) => ref _transientInstModels[slot].Base;

    public static void AssignLvlInstancedModel(int assetInd, Matrix4x4[] matrices, int structIndex)
    {
        var instData = new InstancedModelEntity(assetInd, matrices, matrices.Length);
        _levelInstModels[structIndex] = new LevelEntity<InstancedModelEntity>(instData, structIndex); // struct index is the fixed index
        LvlStcInstModelPool.AddActiveSlot(structIndex);

    }

    public static void AssignTraInstancedModel(int assetInd, Matrix4x4[] matrices, int structIndex, int count)
    {
        var instData = new InstancedModelEntity(assetInd, matrices, count);
        _transientInstModels[structIndex] = new TransientEntity<InstancedModelEntity>(instData, structIndex); // struct index is the fixed index
        TraStcInstModelPool.AddActiveSlot(structIndex);
        TraStcInstModelPool.RemoveFreeSlot(structIndex);

    }

    
}