using System.Numerics;
public abstract class BaseModelManager<T> where T : struct
{
    private static TransientEntity<T>[] _transientModels { get; }
    private static LevelEntity<T>[] _levelModels { get; }

    public static ReadOnlySpan<TransientEntity<T>> TransientModels => _transientModels;
    public static ReadOnlySpan<LevelEntity<T>> LevelModels => _levelModels;

    public static ref LevelEntity<T> GetLevelEntity(int slot) => ref _levelModels[slot];
    public static ref TransientEntity<T> GetTransientEntity(int slot) => ref _transientModels[slot];

    public static ref T GetLevelModelEntity(int slot) => ref _levelModels[slot].Base;
    public static ref T GetTransientModelEntity(int slot) => ref _transientModels[slot].Base;

    //public static ref Matrix4x4 GetLevelModelMatrix(int slot) => ref _levelModels[slot].Base.transformMatrix;
    //public static ref Matrix4x4 GetTransientModelMatrix(int slot) => ref _transientModels[slot].Base.transformMatrix;
}