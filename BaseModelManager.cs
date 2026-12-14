using System.Numerics;

public abstract class BaseModelManager<T> where T : struct, IModelEntity
{
    private static readonly TransientEntity<T>[] _transientModels = new TransientEntity<T>[Se3DAlloc.TransientModelAlloc];
    private static readonly LevelEntity<T>[] _levelModels = new LevelEntity<T>[Se3DAlloc.LevelModelAlloc];

    public static ref LevelEntity<T> GetLevelEntity(int slot) => ref _levelModels[slot];
    public static ref TransientEntity<T> GetTransientEntity(int slot) => ref _transientModels[slot];

    public static ref T GetLevelModelEntity(int slot) => ref _levelModels[slot].Base;
    public static ref T GetTransientModelEntity(int slot) => ref _transientModels[slot].Base;

    public static Matrix4x4[] _levelMatrices = new Matrix4x4[Se3DAlloc.InstancedMatricesBufferAlloc];
    public static Matrix4x4[] _transientMatrices = new Matrix4x4[Se3DAlloc.InstancedMatricesBufferAlloc];

    public virtual ref Matrix4x4 GetLevelModelMatrix(int slot) => ref _levelMatrices[slot];
    public virtual ref Matrix4x4 GetTransientModelMatrix(int slot) => ref _transientMatrices[slot];


    // Amount of struct entities
    public static int LevelEntityAmount;
    public static int TransientEntityAmount;

    public abstract void BumpTransientGeneration(int slot);
    
    public abstract void AssignStcLevelModel(Matrix4x4 Matrix, int fixedIndex, int assetInd);
   
    public abstract void AssignDynLevelModel(Matrix4x4 Matrix, int fixedIndex, int assetInd);
    
    public abstract int AssignStcTransientModel(Matrix4x4 Matrix, int assetInd);
   
    public abstract int AssignDynTransientModel(Matrix4x4 Matrix, int assetInd);
   
    public abstract void StoreLevelAsset(Matrix4x4 matrix, int fixedStructIndex, int assetIndex);
    
    public abstract void StoreTransientAsset(Matrix4x4 matrix, int structIndex, int assetIndex);
   
}

