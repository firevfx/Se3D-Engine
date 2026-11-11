using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities;
using BepuUtilities.Memory;
using System.Numerics;

public struct DynamicPhysicsHandle
{
    public BodyHandle Handle;
    public int Owner;
    public Kind kind;

    public DynamicPhysicsHandle(int owner, BodyHandle handle, Kind _kind)
    {
        Owner = owner;
        Handle = handle;
        kind = _kind;
    }
}

public struct StaticPhysicsHandle
{
    public StaticHandle Handle;
    public int Owner;
    public Kind kind;

    public StaticPhysicsHandle(int owner, StaticHandle handle, Kind _kind)
    {
        Owner = owner;
        Handle = handle;
        kind = _kind;
    }
}

public enum Kind
{
    Level,
    Transient
}

public class ShapeSet
{
    private DynamicPhysicsHandle[] _dynHandles;
    private StaticPhysicsHandle[] _stcHandles;

    public int FreeDynSlotTracker = 0;
    public int FreeStcSlotTracker = 0;

    public ReadOnlySpan<DynamicPhysicsHandle> DynamicHandles => _dynHandles.AsSpan(0, FreeDynSlotTracker);
    public ReadOnlySpan<StaticPhysicsHandle> StaticHandles => _stcHandles.AsSpan(0, FreeDynSlotTracker);

    public int LevelAlloc;
    public int TransientAlloc;


    public ShapeSet(int levelAlloc, int transientAlloc)
    {
        LevelAlloc = levelAlloc;
        TransientAlloc = transientAlloc;
        _dynHandles = new DynamicPhysicsHandle[LevelAlloc + TransientAlloc];
        _stcHandles = new StaticPhysicsHandle[LevelAlloc + TransientAlloc];
    }

    public void StoreDynamicHandle(int i, BodyHandle handle)
    {
        _dynHandles[FreeDynSlotTracker] = new DynamicPhysicsHandle(i, handle);
        FreeDynSlotTracker++;
    }

    public void StoreStaticHandle(int i, StaticHandle handle)
    {
        _stcHandles[FreeStcSlotTracker] = new StaticPhysicsHandle(i, handle);
        FreeStcSlotTracker++;
    }

}