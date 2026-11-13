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




public static class PhysicsCore
{
    
    public struct NarrowPhaseCallbacks : INarrowPhaseCallbacks
    {
        public PhysicsSettings Settings;
        public QuickList<CollisionData>[]? PerWorkerCollisionLists;
        public BufferPool[] bufferPools;

        public void Initialize(Simulation simulation)
        {
        }

        public NarrowPhaseCallbacks(PhysicsSettings settings, QuickList<CollisionData>[]? lists, BufferPool[]? pools)
        {
            Settings = settings;
            PerWorkerCollisionLists = lists;
            bufferPools = pools;
        }

        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool AllowContactGeneration(int workerIndex, CollidableReference a, CollidableReference b, ref float speculativeMargin)
        {
            return a.Mobility == CollidableMobility.Dynamic || b.Mobility == CollidableMobility.Dynamic;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool AllowContactGeneration(int workerIndex, CollidablePair pair, int childIndexA, int childIndexB)
        {
            //This is similar to the top level broad phase callback above. It's called by the narrow phase before generating subpairs between children in parent shapes. 
            //This only gets called in pairs that involve at least one shape type that can contain multiple children, like a Compound.
            return true;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ConfigureContactManifold<TManifold>(int workerIndex, CollidablePair pair, ref TManifold manifold, out PairMaterialProperties pairMaterial) where TManifold : unmanaged, IContactManifold<TManifold>
        {
            UpdateCollisionData(workerIndex, pair, ref manifold);

            pairMaterial.FrictionCoefficient = 1f;
            pairMaterial.MaximumRecoveryVelocity = 10f; // My comment: originally 2f, change later if needed
            pairMaterial.SpringSettings = new SpringSettings(30, 1);
            //For the purposes of the demo, contact constraints are always generated.
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ConfigureContactManifold(int workerIndex, CollidablePair pair, int childIndexA, int childIndexB, ref ConvexContactManifold manifold)
        {
            return true;
        }

        public void UpdateCollisionData<TManifold>(int workerIndex, CollidablePair pair, ref TManifold manifold) where TManifold : unmanaged, IContactManifold<TManifold>
        {
            if(manifold.Count > 0)
            {
                CollidableReference objectA = pair.A;
                CollidableReference objectB = pair.B;
                for(int i = 0; i < manifold.Count; i++)
                {
                    manifold.GetContact(i, out Vector3 offset, out Vector3 normal, out float depth, out int featureId);
                    CollisionData data = new CollisionData();
                    data.a = objectA;
                    data.b = objectB;
                    data.ContactPoint = offset;
                    data.ContactNormal = normal;
                    PerWorkerCollisionLists[workerIndex].Add(data, bufferPools[workerIndex]);
                }
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < PerWorkerCollisionLists.Length; i++)
            {
                PerWorkerCollisionLists[i].Dispose(bufferPools[i]); 
                bufferPools[i].Clear();
            }
        }
    }

    //Note that the engine does not require any particular form of gravity- it, like all the contact callbacks, is managed by a callback.
    public struct PoseIntegratorCallbacks : IPoseIntegratorCallbacks
    {
        public void Initialize(Simulation simulation)
        {
        
        }

        public readonly AngularIntegrationMode AngularIntegrationMode => AngularIntegrationMode.Nonconserving;

        public readonly bool AllowSubstepsForUnconstrainedBodies => false;

        public readonly bool IntegrateVelocityForKinematics => false;

        public Vector3 Gravity;

        public PoseIntegratorCallbacks(Vector3 gravity) : this()
        {
            Gravity = gravity;
        }

        Vector3Wide gravityWideDt;

        public void PrepareForIntegration(float dt)
        {
            //No reason to recalculate gravity * dt for every body; just cache it ahead of time.
            gravityWideDt = Vector3Wide.Broadcast(Gravity * dt);
        }

        public void IntegrateVelocity(Vector<int> bodyIndices, Vector3Wide position, QuaternionWide orientation, BodyInertiaWide localInertia, Vector<int> integrationMask, int workerIndex, Vector<float> dt, ref BodyVelocityWide velocity)
        {
            velocity.Linear += gravityWideDt;
        }

    }

    public static void SetupPhysicsPool()
    {   
        
    }

    public static void Run()
    {
        var bufferPool = new BufferPool();
       
        var simulation = Simulation.Create(bufferPool, new NarrowPhaseCallbacks(), new PoseIntegratorCallbacks(new Vector3(0.0f, -9.81f, 0.0f)), new SolveDescription(8, 1));

        //Drop a ball on a big static box.
        var sphere = new Sphere(1); /// radious of 1
        var sphereInertia = sphere.ComputeInertia(1); // mass of 1, mainly for dynamic objects
        TypedIndex sphereShapeIndex = simulation.Shapes.Add(sphere);          // 1. register the shape, get an index

        BodyDescription ballDescription = BodyDescription.CreateDynamic(      // 2. describe the body
            new Vector3(0, 5, 0),   
            inertia: sphereInertia,          // how hard it is to push or spin
            sphereShapeIndex,       // which shape it uses
            activity: 0.01f);                 

        BodyHandle bodyHandle = simulation.Bodies.Add(ballDescription); // BodyHandle refers to ones that can move

        TypedIndex boxShapeIndex = simulation.Shapes.Add(new Box(500, 1, 500));      

        StaticDescription floorDescription = new StaticDescription(                 
            new Vector3(0, 0, 0),   // its position
            boxShapeIndex);         // which shape it uses

        StaticHandle staticHandle = simulation.Statics.Add(floorDescription); /// Static Handle

        var threadDispatcher = new ThreadDispatcher(Environment.ProcessorCount);

        //Now take 100 time steps!
        for (int i = 0; i < 100; ++i)
        {
            simulation.Timestep(0.01f, threadDispatcher);

            BodyReference bodyReference = simulation.Bodies[bodyHandle];

            if ((i + 1) % 10 == 0)
                Console.WriteLine($"Body position at timestep {i}: {bodyReference.Pose.Position}"); 
        }

        Console.WriteLine($"Bounding box of the static floor: {simulation.Statics[staticHandle].BoundingBox}");

        simulation.Dispose();
        threadDispatcher.Dispose();
        bufferPool.Clear();
    }
}