using System.Numerics;
using BepuPhysics;

public interface IModel
{
    
}

public struct ModelEntity
{
    public Matrix4x4 transformMatrix;
    //public int[] matSlots { get; set; } = null!;
    public int ShapeIndex { get; set; }
    public int AssetIndex;
    public ModelEntity(Matrix4x4 tMatrix, int assetInd)
    {
        transformMatrix = tMatrix;
        AssetIndex = assetInd;
        ShapeIndex = -1;
    }
    
}


public readonly record struct MaterialEntity
{
    public readonly int Albedo;
    public readonly int Metallic; /// Right now the static lightmap takes the Metalness Slot, so not using this yet
    public readonly int Normal;
    public readonly int Emission;
    public MaterialEntity(int albedo, int normal, int emission)
    {
        Albedo = albedo;
        Normal = normal;
        Emission = emission;
    }

    public MaterialEntity()
    {
        Albedo = 0;
        Metallic = -1;
        Normal = -1;
        Emission = -1;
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
    public int MatrixStartIndex { get; init; }
    public int MatrixEndIndex { get; init; }
    public int Count { get; set; }
    //public int[] ShapeIndices { get; set; }
    public int AssetIndex;
    public InstancedModelEntity(int assetInd, int start, int end, int count)
    {
        MatrixStartIndex = start;
        MatrixEndIndex = end;
        Count = count;
        AssetIndex = assetInd;
    }
}
