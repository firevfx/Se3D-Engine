using System.Numerics;


public sealed class ShapeManager
{
    public ShapeSet LevelPhysicsShapes;
    public ShapeSet TransientPhysicsShapes;

    public ShapeManager()
    {
        LevelPhysicsShapes = new ShapeSet(Se3DAlloc.LevelModelAlloc, Se3DAlloc.TransientModelAlloc);
        TransientPhysicsShapes = new ShapeSet(Se3DAlloc.LevelModelAlloc, Se3DAlloc.TransientModelAlloc);
    }

}