using System.Numerics;

public static class PhysicsEntityManager
{
    private static readonly TransientEntity<ModelEntity>[] _transientPhysicsModels = new TransientEntity<ModelEntity>[Se3DAlloc.TransientModelAlloc];
    private static readonly LevelEntity<ModelEntity>[] _levelPhysicsModels = new LevelEntity<ModelEntity>[Se3DAlloc.LevelModelAlloc];

    public static ReadOnlySpan<TransientEntity<ModelEntity>> TransientPhysicsModels => _transientPhysicsModels;
    public static ReadOnlySpan<LevelEntity<ModelEntity>> LevelPhysicsModels => _levelPhysicsModels;

    public static LevelEntityPool LvlPhysicsModelPool = new LevelEntityPool(Se3DAlloc.LevelModelAlloc);
    public static TransientEntityPool TraPhysicsModelPool = new TransientEntityPool(Se3DAlloc.TransientModelAlloc);

    
}