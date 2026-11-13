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

using Se3D.AssetProperties;
using Se3D.PhysicsHandles;

public static class Se3DPhysicsShapes
{
    public static int UniqueAmount = 0;
    public static Vector3[] scaleDatabase = new Vector3[Se3DAlloc.PhysicsShapesAlloc]; /// stores the scales so handles can be reused if scales match
    public static TypedIndex[] typedIndices = new TypedIndex[Se3DAlloc.PhysicsShapesAlloc]; // reusable typedIndices
    public static ShapeType[] shapeTypes = new ShapeType[Se3DAlloc.PhysicsShapesAlloc];

    public static int CheckTypedIndex(ShapeType type, Vector3 scale)
    {
        for (int i = 0; i < UniqueAmount; i++)
        {
            if(shapeTypes[i] == type && scaleDatabase[i] == scale) return i;
        }         
        return -1;
    }

    public static void AddToDatabase(Vector3 scale, TypedIndex typedInd, ShapeType type)
    {
        scaleDatabase[UniqueAmount] = scale;
        typedIndices[UniqueAmount] = typedInd;
        shapeTypes[UniqueAmount] = type;
        UniqueAmount++;
    }

    public static StaticHandle CreateStaticDescription(Simulation sim, TypedIndex typedInd, Vector3 pos, Quaternion rot)
    {
        StaticDescription description = new StaticDescription(
            new RigidPose(pos, rot),
            typedInd
        );
        StaticHandle stcHandle = sim.Statics.Add(description);
        return stcHandle;
    }

    public static BodyHandle CreateDynamicBodyDescription(Simulation sim, TypedIndex typedInd, Vector3 pos, Quaternion rot, BodyInertia inertia, float activity = 0.01f)
    {
        BodyDescription description = BodyDescription.CreateDynamic(
            new RigidPose(pos, rot),
            inertia: inertia,
            typedInd,
            activity: 0.01f
        );

        BodyHandle bodyHandle = sim.Bodies.Add(description);
        return bodyHandle;
    }

    public static BodyHandle CreateKinematicBodyDescription(Simulation sim, TypedIndex typedInd, Vector3 pos, Quaternion rot, float activity = 0.01f)
    {
        BodyDescription description = BodyDescription.CreateKinematic(
            new RigidPose(pos, rot),
            typedInd,
            activity
        );

        BodyHandle bodyHandle = sim.Bodies.Add(description);
        return bodyHandle;
    }
    

    public static StaticHandle CreateStaticPlane(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        ShapeType type = ShapeType.Plane;
        var boxPlane = new Box(size.X, size.Y, size.Z);
        TypedIndex boxPlaneShapeIndex;
        int index = CheckTypedIndex(type, size);
        if(index != -1)
        {
            boxPlaneShapeIndex = typedIndices[index];
        }
        else
        {
            boxPlaneShapeIndex = sim.Shapes.Add(boxPlane);
            AddToDatabase(size, boxPlaneShapeIndex, type);
        }

        StaticHandle stcHandle = CreateStaticDescription(sim, boxPlaneShapeIndex, pos, rot);
        return stcHandle;
    }

    public static StaticHandle CreateStaticBox(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        ShapeType type = ShapeType.Box;
        var box = new Box(size.X, size.Y, size.Z);
        TypedIndex boxShapeIndex;
        int index = CheckTypedIndex(type, size);
        if(index != -1)
        {
            Console.WriteLine("FOUND DUPLICATE STATIC BOX");
            boxShapeIndex = typedIndices[index];
        }
        else
        {
            boxShapeIndex = sim.Shapes.Add(box);
            AddToDatabase(size, boxShapeIndex, type);
        }
        StaticHandle stcHandle = CreateStaticDescription(sim, boxShapeIndex, pos, rot);
        return stcHandle;
    }


    public static BodyHandle CreateDynamicBox(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size, float mass = 1.0f)
    {
        ShapeType type = ShapeType.Box;
        var box = new Box(size.X, size.Y, size.Z);
        var boxInertia = box.ComputeInertia(mass);
        TypedIndex boxShapeIndex;
        int index = CheckTypedIndex(type, size);
        if(index != -1)
        {
            Console.WriteLine("FOUND DUPLICATE DYNAMIC BOX");
            boxShapeIndex = typedIndices[index];
        }
        else
        {
            boxShapeIndex = sim.Shapes.Add(box);
            AddToDatabase(size, boxShapeIndex, type);
        }
        BodyHandle bodyHandle = CreateDynamicBodyDescription(sim, boxShapeIndex, pos, rot, boxInertia);
        return bodyHandle;
    }

    public static BodyHandle CreateKinematicBox(Simulation sim, Vector3 size, Vector3 pos, Quaternion rot)
    {
        ShapeType type = ShapeType.Box;
        var box = new Box(size.X, size.Y, size.Z);
        TypedIndex boxShapeIndex;
        int index = CheckTypedIndex(type, size);
        if(index != -1)
        {
            Console.WriteLine("FOUND DUPLICATE KINEMATIC BOX");
            boxShapeIndex = typedIndices[index];
        }
        else
        {
            boxShapeIndex = sim.Shapes.Add(box);
            AddToDatabase(size, boxShapeIndex, type);
        }
        BodyHandle bodyHandle = CreateKinematicBodyDescription(sim, boxShapeIndex, pos, rot);
        return bodyHandle;
    }

    public static StaticHandle CreateStaticSphere(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        ShapeType type = ShapeType.Sphere;
        float radius = size.X / 2;
        var sphere = new Sphere(radius);
        TypedIndex sphereShapeIndex;
        int index = CheckTypedIndex(type, size);
        if(index != -1)
        {
            Console.WriteLine("FOUND DUPLICATE STATIC SPHERE");
            sphereShapeIndex = typedIndices[index];
        }
        else
        {
            sphereShapeIndex = sim.Shapes.Add(sphere);
            AddToDatabase(size, sphereShapeIndex, type);
        }
        StaticHandle stcHandle = CreateStaticDescription(sim, sphereShapeIndex, pos, rot);
        return stcHandle;
    }

    public static BodyHandle CreateDynamicSphere(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size, float mass = 1.0f)
    {
        ShapeType type = ShapeType.Sphere;
        float radius = size.X / 2;
        var sphere = new Sphere(radius);
        var sphereInertia = sphere.ComputeInertia(mass);
        TypedIndex sphereShapeIndex;
        int index = CheckTypedIndex(type, size);
        if(index != -1)
        {
            Console.WriteLine("FOUND DUPLICATE DYNAMIC SPHERE");
            sphereShapeIndex = typedIndices[index];
        }
        else
        {
            sphereShapeIndex = sim.Shapes.Add(sphere);
            AddToDatabase(size, sphereShapeIndex, type);
        }
        BodyHandle bodyHandle = CreateDynamicBodyDescription(sim, sphereShapeIndex, pos, rot, sphereInertia);
        return bodyHandle;
    }

    public static BodyHandle CreateKinematicSphere(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        ShapeType type = ShapeType.Sphere;
        float radius = size.X / 2;
        var sphere = new Sphere(radius);
        TypedIndex sphereShapeIndex;
        int index = CheckTypedIndex(type, size);
        if(index != -1)
        {
            Console.WriteLine("FOUND DUPLICATE KINEMATIC SPHERE");
            sphereShapeIndex = typedIndices[index];
        }
        else
        {
            sphereShapeIndex = sim.Shapes.Add(sphere);
            AddToDatabase(size, sphereShapeIndex, type);
        }
        BodyHandle bodyHandle = CreateKinematicBodyDescription(sim, sphereShapeIndex, pos, rot);
        return bodyHandle;
    }

    public static Vector3 CalculateBEPUScale(int assetIdx, Vector3 objScale)
    {
        Bounds bounds = ModelDataManager.GetBounds(assetIdx);
        Vector3 baseSize = bounds.BaseSize;
        Vector3 absObjScale = new Vector3(MathF.Abs(objScale.X), MathF.Abs(objScale.Y), MathF.Abs(objScale.Z));
        return baseSize * absObjScale;
    }

    public static Vector3 CalculateBEPUOffset(int assetIdx, Vector3 objScale)
    {
        Bounds bounds = ModelDataManager.GetBounds(assetIdx);
        Vector3 baseCenter = bounds.BaseCenter;
        return baseCenter * objScale;
    }

    public static Vector3 CalculateBEPUPosition(int assetIdx, Vector3 objPosition, Vector3 scale, Quaternion rot)
    {
        Bounds bounds = ModelDataManager.GetBounds(assetIdx);
        Vector3 baseCenter = bounds.BaseCenter;

        /// world-space position
        return (objPosition + Vector3.Transform(baseCenter * scale, rot));
    }


    public static void SetupPhysicsShapes(Se3DPhysicsWorld world)
    {
        
        Se3DPoolComponent<LevelEntity<ModelEntity>> LvlModelEnts = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels);
        Se3DPoolComponent<TransientEntity<ModelEntity>> TraModelEnts = new Se3DPoolComponent<TransientEntity<ModelEntity>>(ModelEntityManager.TransientModels);
        for(int i = 0; i < LvlModelEnts.Length; i++)
        {
            ref var lvlModelEnt = ref ModelEntityManager.GetLevelModelEntity(i);
            Matrix4x4 m = lvlModelEnt.transformMatrix;
            Matrix4x4.Decompose(m, out Vector3 scale, out Quaternion rot, out Vector3 pos);
            int assetIdx = lvlModelEnt.AssetIndex;

            /// Mapping the mesh's origin into the physics shape's center origin
            Vector3 finalScale = CalculateBEPUScale(assetIdx, scale);
            Vector3 finalPos = CalculateBEPUPosition(assetIdx, pos, scale, rot);

            /// distance between the center origin of the shape and the object's origin;
            Vector3 offset = CalculateBEPUOffset(assetIdx, scale);
            BodyType bodyType = AssetManager.assetProps[assetIdx].type;
            ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
            Kind kind = Kind.Level;

            /// assigns shape indices
            if(bodyType == BodyType.Dynamic)
            {
                lvlModelEnt.ShapeIndex = world.shapeManager.FreeDynSlotTracker;
            }
            else
            {
                lvlModelEnt.ShapeIndex = world.shapeManager.FreeStcSlotTracker;
            }

            ChooseShape(world, bodyType, shapeType, finalPos, rot, finalScale, offset, i, kind);

        }

        for(int i = 0; i < TraModelEnts.Length; i++)
        {
            ref var traModelEnt = ref ModelEntityManager.GetTransientModelEntity(i);
            Matrix4x4 m = traModelEnt.transformMatrix;
            Matrix4x4.Decompose(m, out Vector3 scale, out Quaternion rot, out Vector3 pos);
            int assetIdx = traModelEnt.AssetIndex;
            Vector3 finalScale = CalculateBEPUScale(assetIdx, scale);
            Vector3 finalPos = CalculateBEPUPosition(assetIdx, pos, scale, rot);
            Vector3 offset = CalculateBEPUOffset(assetIdx, scale);
            BodyType bodyType = AssetManager.assetProps[assetIdx].type;
            ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
            Kind kind = Kind.Transient;

            /// assigns shape indices
            if(bodyType == BodyType.Dynamic)
            {
                traModelEnt.ShapeIndex = world.shapeManager.FreeDynSlotTracker;
            }
            else
            {
                traModelEnt.ShapeIndex = world.shapeManager.FreeStcSlotTracker;
            }

            ChooseShape(world, bodyType, shapeType, finalPos, rot, finalScale, offset, i, kind);
        }
    }

    public static void ChooseShape(
        Se3DPhysicsWorld world,
        BodyType bodyType,
        ShapeType shapeType, 
        Vector3 pos, 
        Quaternion rot, 
        Vector3 scale, 
        Vector3 offset,
        int i, 
        Kind kind)
    {

        ShapeManager set = world.shapeManager;

        

        switch (bodyType, shapeType) 
        {
            case (BodyType.Static, ShapeType.Box): 
                set.StoreStaticHandle(
                    i,
                    CreateStaticBox(world.sim, pos, rot, scale),
                    kind
                );
                break;

            case (BodyType.Dynamic, ShapeType.Box):
                set.StoreDynamicHandle(
                    i,
                    CreateDynamicBox(world.sim, pos, rot, scale),
                    kind,
                    offset
                );
                break;
            
            case (BodyType.Kinematic, ShapeType.Box):
                set.StoreDynamicHandle(
                    i,
                    CreateKinematicBox(world.sim, scale, pos, rot),
                    kind,
                    offset
                );
                break;
            case (BodyType.Static, ShapeType.Sphere): 
                set.StoreStaticHandle(
                    i,
                    CreateStaticSphere(world.sim, pos, rot, scale),
                    kind
                );
                break;
            case (BodyType.Dynamic, ShapeType.Sphere):
                set.StoreDynamicHandle(
                    i,
                    CreateDynamicSphere(world.sim, pos, rot, scale),
                    kind,
                    offset
                );
                break;
            
            case (BodyType.Kinematic, ShapeType.Sphere):
                set.StoreDynamicHandle(
                    i,
                    CreateKinematicSphere(world.sim, pos, rot, scale),
                    kind,
                    offset
                );
                break;
            
            case (BodyType.Static, ShapeType.Plane):
                set.StoreStaticHandle(
                    i,
                    CreateStaticPlane(world.sim, pos, rot, scale),
                    kind
                );
                break;
        }

    }

}