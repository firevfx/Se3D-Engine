using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities.Collections;
using BepuUtilities;
using BepuUtilities.Memory;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;

using Se3D.PhysicsHandles;
using System.Reflection.Metadata.Ecma335;

public class Se3DPhysicsWorld
{
    public PhysicsSettings settings;
    public readonly int ThreadCount;
    
    public ShapeManager shapeManager;
    public Simulation sim;
    private ThreadDispatcher threadDispatcher;

    const int PerThreadLimit = 128;

    public QuickList<CollisionData>[]? CollisionLists;
    private BufferPool[] WorkerPools;
    private BufferPool SimBuffer;


    public Se3DPhysicsWorld(int threadCount, PhysicsSettings Settings)
    {
        settings = Settings;
        ThreadCount = Math.Clamp(threadCount, 1, Math.Max(1, Environment.ProcessorCount-1));  /// caps the threads to one less than the hardware thread countn to prevent issues and makes sure its minimum 1

        SimBuffer = new BufferPool();
        WorkerPools = new BufferPool[ThreadCount];

        for(int i = 0; i < ThreadCount; i++)
        {
            WorkerPools[i] = new BufferPool();
        }

        SetupWorkerLists(); /// Sets up the worker lists

        var narrowPhase = new PhysicsCore.NarrowPhaseCallbacks(settings, CollisionLists, WorkerPools);

        sim = Simulation.Create(
            SimBuffer, 
            narrowPhase,
            new PhysicsCore.PoseIntegratorCallbacks(settings.Gravity),
            new SolveDescription(8, 1)
        );

        threadDispatcher = new ThreadDispatcher(ThreadCount);

        shapeManager = new ShapeManager();
    }

    public void Step(float dt)
    {
        for (int w = 0; w < ThreadCount; w++)
            CollisionLists[w].Count = 0;

        if (dt <= 0f) //// Skips any deltaTime thats less or equal than 0 given BEPU does not accept negative dt.
            return;

        sim.Timestep(dt, threadDispatcher);

        SyncToPhysics(); /// Syncs the physics to the asset transforms.
    }

    private void SetupWorkerLists()
    {
        CollisionLists = new QuickList<CollisionData>[ThreadCount];
        for (int i = 0; i < ThreadCount; i++)
        {  
            CollisionLists[i] = new QuickList<CollisionData>(PerThreadLimit, WorkerPools[i]);
        }
    }
    
    public void Dispose()
    {
        sim.Dispose();
        threadDispatcher.Dispose();
        for(int b = 0; b < WorkerPools.Length; b++)
        {
            WorkerPools[b].Clear();
        }
    }

    private void SyncToPhysics()
    {
        Se3DArray<DynamicPhysicsHandle> DynHandles = new Se3DArray<DynamicPhysicsHandle>(shapeManager.DynamicHandles);
        ref var activeSet = ref sim.Bodies.ActiveSet;
        for(int i = 0; i < activeSet.Count; i++)
        {
            BodyHandle handle = activeSet.IndexToHandle[i];
            ref RigidPose pose = ref activeSet.SolverStates[i].Motion.Pose;
            var DynHandle = DynHandles[handle.Value];
            int owner = DynHandle.Owner;
            Vector3 bodyPos = pose.Position;
            Quaternion orientation = pose.Orientation;
            Vector3 offset = DynHandle.Offset;
            ref var tempModelEntity = ref (DynHandle.Kind == Kind.Transient
                ? ref ModelEntityManager.GetTransientModelEntity(owner)
                : ref ModelEntityManager.GetLevelModelEntity(owner));
                
            /// Mapping the body shape's center into the object's origin via the offset
            /// Inverse of the creation step.
            Vector3 finalPos = bodyPos - Vector3.Transform(offset, orientation);
            
            ref var entMatrix = ref (DynHandle.Kind == Kind.Level
                ? ref ModelEntityManager.GetLevelModelMatrix(owner)
                : ref ModelEntityManager.GetTransientModelMatrix(owner));

            Vector3 scale = Conversions.GetMatrixScale(in entMatrix);
            entMatrix = Conversions.ConvertToMatrix(finalPos, orientation, scale);
        }
    }
    internal (ConvexHull, Vector3) CreateConvex(ReadOnlySpan<Vector3> points, Vector3 scale)
    {
        /// rents a temporary slice from the SimBuffer to write the points over to safely, before returning it.
        /// This prevents it from editing the original points
        SimBuffer.Take(points.Length, out Buffer<Vector3> bufferSlice);
        try
        {
            for(int p = 0; p < points.Length; p++)
            {
                bufferSlice[p] = points[p] * scale;
            }
            
            ConvexHullHelper.CreateShape(bufferSlice, SimBuffer, out Vector3 center, out ConvexHull hull);  
            return (hull, center);
        }
        finally
        {
            SimBuffer.Return(ref bufferSlice);
        }
    }

    public void SetBodyVelocity(int index, Vector3 vel)
    {
        var handle = shapeManager.DynamicHandles[index].Handle;
        BodyReference body = sim.Bodies[handle];
        body.Velocity.Linear = new Vector3(vel.X, body.Velocity.Linear.Y, vel.Z);
        body.Awake = true;
    }

    public Vector3 GetBodyVelocity(int index)
    {
        var handle = shapeManager.DynamicHandles[index].Handle;
        BodyReference body = sim.Bodies[handle];
        return body.Velocity.Linear; 
    }

    public BodyReference GetBodyReference(int index)
    {
        var handle = GetBodyHandle(index);
        return sim.Bodies[handle];
    }

    public StaticReference GetStaticReference(int index)
    {
        var handle = GetStaticHandle(index);
        return sim.Statics[handle];
    }
    public BodyHandle GetBodyHandle(int index) => shapeManager.DynamicHandles[index].Handle;
    public StaticHandle GetStaticHandle(int index) => shapeManager.StaticHandles[index].Handle;

    public void ChangeBodyPosition(int index, Vector3 newPos)
    {
        var body = GetBodyReference(index);
        body.Pose.Position = newPos;
        body.Awake = true;
    }

    public void ChangeBodyOrientation(int index, Quaternion newRot)
    {
        var body = GetBodyReference(index);
        body.Pose.Orientation = newRot;
        body.Awake = true;
    }



    
}