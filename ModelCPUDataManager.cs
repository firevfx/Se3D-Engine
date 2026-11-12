using System.Numerics;

public struct Bounds
{
    public Vector3 BaseCenter; /// (max + min) / 2, indicating the middle of the mesh. Used to calculate its local offset if the origin/pivot is NOT at the center
    public Vector3 BaseSize; /// max - min, storing the raw size in units before an object scale is applied
}

public static class ModelDataManager
{
    public static Bounds[] bounds = new Bounds[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];
    public static ReadOnlySpan<Bounds> ModelBounds => bounds;

    public static ref Bounds GetBounds(int slot) => ref bounds[slot];
    
    public static void AddBounds(int slot, Vector3 max, Vector3 min)
    {
        Vector3 baseCenter = (max + min) / 2;
        Vector3 baseSize = max - min;
        bounds[slot] = new Bounds { BaseCenter = baseCenter, BaseSize = baseSize };
        Console.WriteLine($"Center: {baseCenter}, Size: {baseSize}");
    }
}



