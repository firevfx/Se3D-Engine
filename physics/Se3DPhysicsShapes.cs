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

public static class Se3DPhysicsShapes
{
    public static StaticHandle CreateStaticPlane(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        var boxPlane = new Box(size.X, size.Y, size.Z);
        TypedIndex boxPlaneShapeIndex = sim.Shapes.Add(boxPlane);
        
        StaticDescription stcBoxPlaneDescription = new StaticDescription(
            new RigidPose(pos, rot),
            boxPlaneShapeIndex
        );
        StaticHandle stcHandle = sim.Statics.Add(stcBoxPlaneDescription);
        return stcHandle;
    }

    public static StaticHandle CreateStaticBox(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        var box = new Box(size.X, size.Y, size.Z);
        TypedIndex boxShapeIndex = sim.Shapes.Add(box);
        Vector3 newPos = new Vector3(pos.X, pos.Y+(size.Y), pos.Z);
        StaticDescription stcBoxDescription = new StaticDescription(  
            new RigidPose(newPos, rot),
            boxShapeIndex
        );
        StaticHandle stcHandle = sim.Statics.Add(stcBoxDescription);
        return stcHandle;
    }


    public static BodyHandle CreateDynamicBox(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size, float mass = 1.0f)
    {
        var box = new Box(size.X/2, size.Y/2, size.Z/2);
        var boxInertia = box.ComputeInertia(mass);
        TypedIndex boxShapeIndex = sim.Shapes.Add(box);
        BodyDescription dynBoxDescription = BodyDescription.CreateDynamic(
            new RigidPose(pos, rot),
            inertia: boxInertia,
            boxShapeIndex,
            activity: 0.01f
        );

        BodyHandle bodyHandle = sim.Bodies.Add(dynBoxDescription);
        return bodyHandle;
    }

    public static BodyHandle CreateKinematicBox(Simulation sim, Vector3 size, Vector3 pos)
    {
        var box = new Box(size.X, size.Y, size.Z);
        TypedIndex boxShapeIndex = sim.Shapes.Add(box);
        BodyDescription dynBoxDescription = BodyDescription.CreateKinematic(
            pos,
            boxShapeIndex,
            activity: 0.01f
        );

        BodyHandle bodyHandle = sim.Bodies.Add(dynBoxDescription);
        return bodyHandle;
    }

    public static StaticHandle CreateStaticSphere(Simulation sim, Vector3 pos, Quaternion rot, float radius)
    {
        var sphere = new Sphere(radius);
        TypedIndex sphereShapeIndex = sim.Shapes.Add(sphere);
        
        StaticDescription stcSphereDescription = new StaticDescription(
            new RigidPose(pos, rot),
            sphereShapeIndex
        );
        StaticHandle stcHandle = sim.Statics.Add(stcSphereDescription);
        return stcHandle;
    }

    public static BodyHandle CreateDynamicSphere(Simulation sim, Vector3 pos, Quaternion rot, float radius, float mass = 1.0f)
    {
        var sphere = new Sphere(radius);
        var sphereInertia = sphere.ComputeInertia(mass);
        TypedIndex sphereShapeIndex = sim.Shapes.Add(sphere);
        BodyDescription dynSphereDescription = BodyDescription.CreateDynamic(
            new RigidPose(pos, rot),
            inertia: sphereInertia,
            sphereShapeIndex,
            activity: 0.01f
        );

        BodyHandle bodyHandle = sim.Bodies.Add(dynSphereDescription);
        return bodyHandle;
    }

    public static BodyHandle CreateKinematicSphere(Simulation sim, Vector3 pos, Quaternion rot, float radius)
    {
        var sphere = new Sphere(radius);
        TypedIndex sphereShapeIndex = sim.Shapes.Add(sphere);
        BodyDescription dynSphereDescription = BodyDescription.CreateKinematic(
            new RigidPose(pos, rot),
            sphereShapeIndex,
            activity: 0.01f
        );

        BodyHandle bodyHandle = sim.Bodies.Add(dynSphereDescription);
        return bodyHandle;
    }

    public static void SetupPhysicsShapes(Se3DPhysicsWorld world)
    {
        
        Se3DPoolComponent<LevelEntity<ModelEntity>> LvlModelEnts = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels);
        Se3DPoolComponent<TransientEntity<ModelEntity>> TraModelEnts = new Se3DPoolComponent<TransientEntity<ModelEntity>>(ModelEntityManager.TransientModels);
        for(int i = 0; i < LvlModelEnts.Length; i++)
        {
            Matrix4x4 m = LvlModelEnts[i].Base.transformMatrix;
            Matrix4x4.Decompose(m, out Vector3 scale, out Quaternion rot, out Vector3 pos);
            int assetIdx = LvlModelEnts[i].Base.AssetIndex;
            BodyType bodyType = AssetManager.assetProps[assetIdx].type;
            ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
            if(bodyType == BodyType.Dynamic)
            {
                Console.WriteLine($"Dynamic Body SHAPE FOUND. Name: {AssetManager.assetNames[assetIdx]}, Shape Type: {shapeType}");
            }

            if(bodyType == BodyType.Static && shapeType == ShapeType.Box)
            {
                Console.WriteLine($"STATIC Body BOX SHAPE FOUND. Name: {AssetManager.assetNames[assetIdx]}, Shape Type: {shapeType}");
            }
            ChooseShape(world, bodyType, shapeType, pos, rot, scale, i, isLevel: true);
        }

        for(int i = 0; i < TraModelEnts.Length; i++)
        {
            Matrix4x4 m = TraModelEnts[i].Base.transformMatrix;
            Matrix4x4.Decompose(m, out Vector3 scale, out Quaternion rot, out Vector3 pos);
            int assetIdx = TraModelEnts[i].Base.AssetIndex;
            BodyType bodyType = AssetManager.assetProps[assetIdx].type;
            ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
            if(bodyType == BodyType.Dynamic)
            {
                Console.WriteLine($"Dynamic Body SHAPE FOUND. Name: {AssetManager.assetNames[assetIdx]}, Shape Type: {shapeType}");
            }
            ChooseShape(world, bodyType, shapeType, pos, rot, scale, i, isLevel: false);
        }
    }

    public static void ChooseShape(
        Se3DPhysicsWorld world,
        BodyType bodyType,
        ShapeType shapeType, 
        Vector3 pos, 
        Quaternion rot, 
        Vector3 scale, 
        int i, 
        bool isLevel)
    {
        ShapeSet set;
        if(isLevel)
        {
            set = world.shapeManager.LevelPhysicsShapes;
        }
        else
        {
            set = world.shapeManager.TransientPhysicsShapes;
        }

        switch (bodyType, shapeType) 
        {
            case (BodyType.Static, ShapeType.Box): 
                set.StoreStaticHandle(
                    i,
                    CreateStaticBox(world.sim, pos, rot, scale)
                );
                break;

            case (BodyType.Dynamic, ShapeType.Box):
                set.StoreDynamicHandle(
                    i,
                    CreateDynamicBox(world.sim, pos, rot, scale)
                );
                break;
            
            case (BodyType.Kinematic, ShapeType.Box):
                set.StoreDynamicHandle(
                    i,
                    CreateKinematicBox(world.sim, scale, pos)
                );
                break;
            case (BodyType.Static, ShapeType.Sphere): 
                set.StoreStaticHandle(
                    i,
                    CreateStaticSphere(world.sim, pos, rot, scale.X)
                );
                break;
            case (BodyType.Dynamic, ShapeType.Sphere):
                set.StoreDynamicHandle(
                    i,
                    CreateDynamicSphere(world.sim, pos, rot, scale.X)
                );
                break;
            
            case (BodyType.Kinematic, ShapeType.Sphere):
                set.StoreDynamicHandle(
                    i,
                    CreateKinematicSphere(world.sim, pos, rot, scale.X)
                );
                break;
            
            case (BodyType.Static, ShapeType.Plane):
                set.StoreStaticHandle(
                    i,
                    CreateStaticPlane(world.sim, pos, rot, scale)
                );
                break;
        }

    }

}