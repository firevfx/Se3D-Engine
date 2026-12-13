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

    //public int FreeDynSlotTracker = 0;
    //public int FreeStcSlotTracker = 0;

    public int HighStcSlotTracker = 0;
    public int HighDynSlotTracker = 0;

    public ReadOnlySpan<StaticPhysicsHandle> StaticHandles => _stcHandles.AsSpan(0, HighStcSlotTracker);
    public ReadOnlySpan<DynamicPhysicsHandle> DynamicHandles => _dynHandles.AsSpan(0, HighDynSlotTracker);
    
    public int LevelAlloc;
    public int TransientAlloc;

    public void RemoveDynamicHandle(int i) => _dynHandles[i] = default;
    public void RemoveStaticHandle(int i) => _stcHandles[i] = default;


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
        if(handle.Value + 1 > HighDynSlotTracker) HighDynSlotTracker = handle.Value + 1;
        //FreeDynSlotTracker++;
        return handle.Value;
    }

    public int StoreStaticHandle(int i, StaticHandle handle, Kind kind)
    {
        _stcHandles[handle.Value] = new StaticPhysicsHandle(i, handle, kind);
        if(handle.Value + 1 > HighStcSlotTracker) HighStcSlotTracker = handle.Value + 1;
        //FreeStcSlotTracker++;
        return handle.Value;
    }

}