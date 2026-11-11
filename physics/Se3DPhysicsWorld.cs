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
        Se3DPoolComponent<LevelEntity<ModelEntity>> lvlModels = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels); 
        Se3DPoolComponent<TransientEntity<ModelEntity>> traModels = new Se3DPoolComponent<TransientEntity<ModelEntity>>(ModelEntityManager.TransientModels); 
        Se3DPoolComponent<DynamicPhysicsHandle> lvlDynHandles = new Se3DPoolComponent<DynamicPhysicsHandle>(shapeManager.LevelPhysicsShapes.DynamicHandles);
        Se3DPoolComponent<DynamicPhysicsHandle> traDynHandles = new Se3DPoolComponent<DynamicPhysicsHandle>(shapeManager.TransientPhysicsShapes.DynamicHandles);
        for(int i = 0; i < lvlDynHandles.Length; i++)
        {
            BodyHandle handle = lvlDynHandles[i].Handle;
            BodyReference bodyRef = sim.Bodies[handle];
            if(!bodyRef.Awake) continue;
            int owner = lvlDynHandles[i].Owner;
            Vector3 position = bodyRef.Pose.Position;
            Quaternion orientation = bodyRef.Pose.Orientation;
            var tempModelEntity = lvlModels[owner].Base;
            Vector3 scale = Conversions.GetMatrixScale(tempModelEntity.transformMatrix);
            Matrix4x4 m = Conversions.ConvertToMatrix(position, orientation, scale);
            ModelEntityManager.SetLevelMatrix(owner, m);
        }

        for(int i = 0; i < traDynHandles.Length; i++)
        {            
            int owner = traDynHandles[i].Owner;
            BodyHandle handle = traDynHandles[i].Handle;
            BodyReference bodyRef = sim.Bodies[handle];
            Vector3 position = bodyRef.Pose.Position;
            Quaternion orientation = bodyRef.Pose.Orientation;
            var tempModelEntity = traModels[owner].Base;
            Vector3 scale = Conversions.GetMatrixScale(tempModelEntity.transformMatrix);
            Matrix4x4 m = Conversions.ConvertToMatrix(position, orientation, scale);
            ModelEntityManager.SetTransientMatrix(owner, m);
        }
    }

    
}