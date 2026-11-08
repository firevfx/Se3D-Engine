using System.Numerics;
using BepuPhysics;

public struct ModelEntity
{
    public Matrix4x4 transformMatrix;
    public int[] matSlots { get; set; } = null!;
    public int shapeInd { get; set; }
    public int AssetIndex;
    public ModelEntity(Matrix4x4 tMatrix, int assetInd)
    {
        transformMatrix = tMatrix;
        AssetIndex = assetInd;
    }

    public void UpdateMatrix(Matrix4x4 m)
    {
        transformMatrix = m;
    }

    public void UpdateMatrixPos(Vector3 pos)
    {
        transformMatrix.Translation = pos;
    }

}


public readonly record struct MaterialEntity
{
    readonly int Albedo;
    readonly int Metallic; /// Right now the static lightmap takes the Metalness Slot, so not using this yet
    readonly int Normal;
    readonly int Emission;
    readonly Raylib_cs.Color colorKey;
    public MaterialEntity(int albedo, int normal, int emission, Raylib_cs.Color colorKeyVal)
    {
        Albedo = albedo;
        Normal = normal;
        Emission = emission;
        colorKey = colorKeyVal;

    }

    public MaterialEntity()
    {
        Albedo = 0;
        Metallic = -1;
        Normal = -1;
        Emission = -1;
        colorKey = Raylib_cs.Color.White;
    }

}

public struct LevelEntity<T> where T : struct
{
    public T Base;
    public int fixedIndex;
    public LevelEntity(T baseEnt, int fixedInd)
    {
        Base = baseEnt;
        fixedIndex = fixedInd;
        
    }
}

public struct TransientEntity<T> where T : struct
{
    public T Base;
    public int GenerationCounter; // To fight against stale references
    public int structInd;
    public TransientEntity(T baseEnt, int structIndex)
    {
        Base = baseEnt;
        GenerationCounter = 0;
        structInd = structIndex;
    }

}

public struct InstancedModelEntity // Covers a POOL of instanced objects rather than one instanced objects as it needs a big transform matrix for everything.
{
    public Matrix4x4[] transformMatrices { get; set; }
    public int Count { get; set; }
    public int[] shapeInds { get; set; }
    public int AssetIndex;
    public InstancedModelEntity(int assetInd, Matrix4x4[] transforms, int count)
    {
        transformMatrices = transforms;
        Count = count;
        AssetIndex = assetInd;
    }
}
