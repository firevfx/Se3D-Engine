using System.Numerics;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualBasic;

public static class InstancedEntityManager
{
    private static readonly TransientEntity<InstancedModelEntity>[] _transientInstModels = new TransientEntity<InstancedModelEntity>[Se3DAlloc.TransientModelAlloc];
    private static readonly LevelEntity<InstancedModelEntity>[] _levelInstModels = new LevelEntity<InstancedModelEntity>[Se3DAlloc.LevelModelAlloc];

    public static ReadOnlySpan<TransientEntity<InstancedModelEntity>> TransientInstModels => _transientInstModels;
    public static ReadOnlySpan<LevelEntity<InstancedModelEntity>> LevelInstModels => _levelInstModels;

    public static LevelEntityPool LvlStcInstModelPool = new LevelEntityPool(Se3DAlloc.LevelModelAlloc);
    public static TransientEntityPool TraStcInstModelPool = new TransientEntityPool(Se3DAlloc.TransientModelAlloc);

    public static Matrix4x4[] _instancedLevelMatrices = new Matrix4x4[Se3DAlloc.InstancedMatricesBufferAlloc];
    public static Matrix4x4[] _instancedTransientMatrices = new Matrix4x4[Se3DAlloc.InstancedMatricesBufferAlloc];

    public static ReadOnlySpan<Matrix4x4> InstancedLevelMatrices => _instancedLevelMatrices;

    public static ReadOnlySpan<Matrix4x4> InstancedTransientMatrices => _instancedTransientMatrices;


    public static ref LevelEntity<InstancedModelEntity> GetInstLevelEntity(int slot) => ref _levelInstModels[slot];
    public static ref TransientEntity<InstancedModelEntity> GetInstTransientEntity(int slot) => ref _transientInstModels[slot];

    public static ref InstancedModelEntity GetInstLevelModelEntity(int slot) => ref _levelInstModels[slot].Base;
    public static ref InstancedModelEntity GetInstTransientModelEntity(int slot) => ref _transientInstModels[slot].Base;

    /// Amount of instances
    public static int LvlInstTracker; 
    public static int TransientInstTracker;

    ///  Amount of struct entities
    public static int LevelInstEntityAmount;
    public static int TransientInstEntityAmount;

    public static ref Matrix4x4 GetLevelMatrix(int slot) => ref _instancedLevelMatrices[slot];
    public static ref Matrix4x4 GetTransientMatrix(int slot) => ref _instancedTransientMatrices[slot];

    
    public static ReadOnlySpan<Matrix4x4> GetLevelMatrices(int start, int count)
    {
        return InstancedLevelMatrices.Slice(start, count);
    }

    public static ReadOnlySpan<Matrix4x4> GetLevelMatricesFromEntities(int start, int end)
    {
        int matrixStart = GetInstLevelModelEntity(start).MatrixStartIndex;
        int matrixEnd = GetInstLevelModelEntity(end).MatrixEndIndex;
        int matrixCount = matrixEnd - matrixStart + 1;
        return GetLevelMatrices(matrixStart, matrixCount);
    }


    public static void AssignLvlInstancedModel(int assetInd, Matrix4x4[] matrices, int structIndex)
    {
        Span<Matrix4x4> matrixSlice = _instancedLevelMatrices.AsSpan(LvlInstTracker, matrices.Length);
        matrices.CopyTo(matrixSlice);
        var instData = new InstancedModelEntity(assetInd, LvlInstTracker, LvlInstTracker + matrices.Length, matrices.Length);
        _levelInstModels[structIndex] = new LevelEntity<InstancedModelEntity>(instData, structIndex); // struct index is the fixed index
        LvlInstTracker += matrices.Length;
        LevelInstEntityAmount++;
        LvlStcInstModelPool.AddActiveSlot(structIndex);
    }

    public static void AssignTraInstancedModel(int assetInd, Matrix4x4[] matrices, int structIndex, int count)
    {
       
        Span<Matrix4x4> matrixSlice = _instancedLevelMatrices.AsSpan(TransientInstTracker, matrices.Length);
        matrices.CopyTo(matrixSlice);
        var instData = new InstancedModelEntity(assetInd, TransientInstTracker, TransientInstTracker + matrices.Length, count);
        _transientInstModels[structIndex] = new TransientEntity<InstancedModelEntity>(instData, structIndex);
        TransientInstTracker += matrices.Length;
        TransientInstEntityAmount++;
        TraStcInstModelPool.AddActiveSlot(structIndex);
        TraStcInstModelPool.RemoveFreeSlot(structIndex);
    }

    
}