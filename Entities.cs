using System.Numerics;
using BepuPhysics;

public interface IModelEntity {}

public struct ModelEntity : IModelEntity
{
    public Matrix4x4 TransformMatrix;
    //public int[] matSlots { get; set; } = null!;
    public int ShapeIndex { get; set; }
    public int AssetIndex;
    public ModelEntity(Matrix4x4 tMatrix, int assetInd)
    {
        TransformMatrix = tMatrix;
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
    public int FixedStructIndex;
    public LevelEntity(T baseEnt, int fixedInd)
    {
        Base = baseEnt;
        FixedStructIndex = fixedInd;
        
    }
}

public struct TransientEntity<T> where T : struct
{
    public T Base;
    public int GenerationCounter; // To fight against stale references
    public int StructIndex;
    public TransientEntity(T baseEnt, int structIndex)
    {
        Base = baseEnt;
        GenerationCounter = 0;
        StructIndex = structIndex;
    }

}

public struct InstancedModelEntity : IModelEntity // Covers a POOL of instanced objects rather than one instanced objects as it needs a big transform matrix for everything.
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

public struct AnimatedEntity : IModelEntity
{
    public Matrix4x4 transformMatrix;
    public int ShapeIndex;
    public int MeshStart;
    public int MeshCount;

    public AnimatedEntity(ref Matrix4x4 m, int start, int count)
    {
        transformMatrix = m;
        MeshStart = start;
        MeshCount = count;
    }
}
