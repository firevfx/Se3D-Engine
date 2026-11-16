using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities;
using BepuUtilities.Memory;
using System.Numerics;

/// physics handles namespace
using Se3D.PhysicsHandles;



public class ShapeManager
{
    private DynamicPhysicsHandle[] _dynHandles;
    private StaticPhysicsHandle[] _stcHandles;

    public int FreeDynSlotTracker = 0;
    public int FreeStcSlotTracker = 0;

    public ReadOnlySpan<DynamicPhysicsHandle> DynamicHandles => _dynHandles.AsSpan(0, FreeDynSlotTracker);
    public ReadOnlySpan<StaticPhysicsHandle> StaticHandles => _stcHandles.AsSpan(0, FreeDynSlotTracker);

    public int LevelAlloc;
    public int TransientAlloc;


    public ShapeManager()
    {
        LevelAlloc = Se3DAlloc.LevelModelAlloc;
        TransientAlloc = Se3DAlloc.TransientModelAlloc;
        _dynHandles = new DynamicPhysicsHandle[LevelAlloc + TransientAlloc];
        _stcHandles = new StaticPhysicsHandle[LevelAlloc + TransientAlloc];
    }

    public int StoreDynamicHandle(int i, BodyHandle handle, Kind kind, Vector3 offset)
    {
        _dynHandles[handle.Value] = new DynamicPhysicsHandle(i, handle, kind, offset);
        FreeDynSlotTracker++;
        return FreeDynSlotTracker-1;
    }

    public int StoreStaticHandle(int i, StaticHandle handle, Kind kind)
    {
        _stcHandles[FreeStcSlotTracker] = new StaticPhysicsHandle(i, handle, kind);
        FreeStcSlotTracker++;
        return FreeStcSlotTracker-1;
    }

}