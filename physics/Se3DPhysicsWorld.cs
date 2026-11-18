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

public class Se3DPhysicsWorld
{
    public PhysicsSettings settings;
    public readonly int ThreadCount;
    
    public ShapeManager shapeManager;
    public Simulation sim;
    private ThreadDispatcher threadDispatcher;

    const int perThreadLimit = 128;

    public QuickList<CollisionData>[]? CollisionLists;
    private BufferPool[] collisionPools;
    private BufferPool simBuffer;


    public Se3DPhysicsWorld(int threadCount, PhysicsSettings Settings)
    {
        settings = Settings;
        ThreadCount = Math.Clamp(threadCount, 1, Math.Max(1, Environment.ProcessorCount-1));  /// caps the threads to one less than the hardware thread countn to prevent issues and makes sure its minimum 1

        simBuffer = new BufferPool();
        collisionPools = new BufferPool[ThreadCount];

        for(int i = 0; i < ThreadCount; i++)
        {
            collisionPools[i] = new BufferPool();
        }

        SetupWorkerLists(); /// Sets up the worker lists

        var narrowPhase = new PhysicsCore.NarrowPhaseCallbacks(settings, CollisionLists, collisionPools);

        sim = Simulation.Create(
            simBuffer, 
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

    public void SetupWorkerLists()
    {
        CollisionLists = new QuickList<CollisionData>[ThreadCount];
        for (int i = 0; i < ThreadCount; i++)
        {  
            CollisionLists[i] = new QuickList<CollisionData>(perThreadLimit, collisionPools[i]);
        }
    }
    
    public void Dispose()
    {
        sim.Dispose();
        threadDispatcher.Dispose();
        for(int b = 0; b < collisionPools.Length; b++)
        {
            collisionPools[b].Clear();
        }
    }

    public void SyncToPhysics()
    {
        Se3DPoolComponent<DynamicPhysicsHandle> DynHandles = new Se3DPoolComponent<DynamicPhysicsHandle>(shapeManager.DynamicHandles);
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

            Vector3 scale = Conversions.GetMatrixScale(tempModelEntity.transformMatrix);
            Matrix4x4 m = Conversions.ConvertToMatrix(finalPos, orientation, scale);
            tempModelEntity.transformMatrix = m;
        }
    }

    public void SetBodyVelocity(int index, Vector3 vel)
    {
        Se3DPhysicsWorld world = Se3DPhysics.World;
        var handle = world.shapeManager.DynamicHandles[index].Handle;
        BodyReference body = world.sim.Bodies[handle];
        body.Velocity.Linear = new Vector3(vel.X, body.Velocity.Linear.Y, vel.Z);
        body.Awake = true;
    }

    
}