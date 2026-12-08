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
using System.Linq.Expressions;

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

    static TypedIndex GetOrAddShape<T>(Simulation sim, ShapeType type, Vector3 scale, T shape)  where T : unmanaged, IConvexShape
    {
        int index = CheckTypedIndex(type, scale);
        if(index != -1) return typedIndices[index];
        TypedIndex newTypedInd = sim.Shapes.Add(shape);
        if(UniqueAmount == typedIndices.Length-1) throw new Exception("Hit the limit for physics shapes");
        AddToDatabase(scale, newTypedInd, type);
        return newTypedInd;

    }

    static TypedIndex GetOrAddShape<T>(Simulation sim, ShapeType type, Vector3 scale, T shape, int _ = default)  where T : unmanaged, ICompoundShape
    {
        int index = CheckTypedIndex(type, scale);
        if(index != -1) return typedIndices[index];
        TypedIndex newTypedInd = sim.Shapes.Add(shape);
        if(UniqueAmount == typedIndices.Length-1) throw new Exception("Hit the limit for physics shapes");
        AddToDatabase(scale, newTypedInd, type);
        return newTypedInd;

    }

    public static (Vector3, Vector3, Vector3) CalculateBEPUTransforms(int assetIdx, Vector3 pos, Quaternion rot, Vector3 scale)
    {
        return (
            CalculateBEPUPosition(assetIdx, pos, scale, rot),
            CalculateBEPUScale(assetIdx, scale),
            CalculateBEPUOffset(assetIdx, scale)
        );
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
            activity: activity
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

    public static StaticHandle CreateStaticConvexHull(Se3DPhysicsWorld world, Simulation sim, Span<Vector3> points, Vector3 pos, Quaternion rot)
    {
        var convex = world.CreateConvex(points);
        TypedIndex convexShapeIndex = sim.Shapes.Add(convex);
        return CreateStaticDescription(sim, convexShapeIndex, pos, rot);
    }

    public static BodyHandle CreateDynamicConvexHull(Se3DPhysicsWorld world, Simulation sim, Span<Vector3> points, Vector3 pos, Quaternion rot, float mass = 1.0f)
    {
        var convex = world.CreateConvex(points);
        var convexInertia = convex.ComputeInertia(mass);
        TypedIndex convexShapeIndex = sim.Shapes.Add(convex);
        return CreateDynamicBodyDescription(sim, convexShapeIndex, pos, rot, convexInertia);
    }
    

    public static StaticHandle CreateStaticPlane(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        var boxPlane = new Box(size.X, size.Y, size.Z);
        TypedIndex boxPlaneShapeIndex = GetOrAddShape(sim, ShapeType.Plane, size, boxPlane);
        StaticHandle stcHandle = CreateStaticDescription(sim, boxPlaneShapeIndex, pos, rot);
        return stcHandle;
    }

    public static StaticHandle CreateStaticBox(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        var box = new Box(size.X, size.Y, size.Z);
        TypedIndex boxShapeIndex = GetOrAddShape(sim, ShapeType.Box, size, box);
        StaticHandle stcHandle = CreateStaticDescription(sim, boxShapeIndex, pos, rot);
        return stcHandle;
    }


    public static BodyHandle CreateDynamicBox(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size, float mass = 1.0f)
    {
        var box = new Box(size.X, size.Y, size.Z);
        var boxInertia = box.ComputeInertia(mass);
        TypedIndex boxShapeIndex = GetOrAddShape(sim, ShapeType.Box, size, box);
        BodyHandle bodyHandle = CreateDynamicBodyDescription(sim, boxShapeIndex, pos, rot, boxInertia);
        return bodyHandle;
    }

    public static BodyHandle CreateKinematicBox(Simulation sim, Vector3 size, Vector3 pos, Quaternion rot)
    {
        var box = new Box(size.X, size.Y, size.Z);
        TypedIndex boxShapeIndex = GetOrAddShape(sim, ShapeType.Box, size, box);
        BodyHandle bodyHandle = CreateKinematicBodyDescription(sim, boxShapeIndex, pos, rot);
        return bodyHandle;
    }

    public static StaticHandle CreateStaticSphere(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        float radius = size.X / 2;
        var sphere = new Sphere(radius);
        TypedIndex sphereShapeIndex = GetOrAddShape(sim, ShapeType.Sphere, size, sphere);
        StaticHandle stcHandle = CreateStaticDescription(sim, sphereShapeIndex, pos, rot);
        return stcHandle;
    }

    public static BodyHandle CreateDynamicSphere(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size, float mass = 1.0f)
    {
        float radius = size.X / 2;
        var sphere = new Sphere(radius);
        var sphereInertia = sphere.ComputeInertia(mass);
        TypedIndex sphereShapeIndex = GetOrAddShape(sim, ShapeType.Sphere, size, sphere);
        BodyHandle bodyHandle = CreateDynamicBodyDescription(sim, sphereShapeIndex, pos, rot, sphereInertia);
        return bodyHandle;
    }

    public static BodyHandle CreateKinematicSphere(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        float radius = size.X / 2;
        var sphere = new Sphere(radius);
        TypedIndex sphereShapeIndex = GetOrAddShape(sim, ShapeType.Sphere, size, sphere);
        BodyHandle bodyHandle = CreateKinematicBodyDescription(sim, sphereShapeIndex, pos, rot);
        return bodyHandle;
    }

    public static StaticHandle CreateStaticCylinder(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        float radius = MathF.Min(size.X, size.Z) / 2f;
        float length = size.Y;
        var cylinder = new Cylinder(radius, length);
        TypedIndex cylinderShapeIndex = GetOrAddShape(sim, ShapeType.Cylinder, size, cylinder);
        StaticHandle stcHandle = CreateStaticDescription(sim, cylinderShapeIndex, pos, rot);
        return stcHandle;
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


    public static void SetupSimplePhysicsShapes(Se3DPhysicsWorld world)
    {
        
        Se3DPoolComponent<LevelEntity<ModelEntity>> LvlModelEnts = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels);
        Se3DPoolComponent<LevelEntity<InstancedModelEntity>> InstLvlModelEnts = new Se3DPoolComponent<LevelEntity<InstancedModelEntity>>(InstancedEntityManager.LevelInstModels);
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
            int shapeIndex = ChooseSimpleShape(world, bodyType, shapeType, finalPos, rot, finalScale, offset, i, kind);
            lvlModelEnt.ShapeIndex = shapeIndex;
           

        }

        for(int i = 0; i < InstLvlModelEnts.Length; i++)
        {
            ref var instlvlModelEnt = ref InstancedEntityManager.GetInstLevelModelEntity(i);
            for(int m = instlvlModelEnt.MatrixStartIndex; m < instlvlModelEnt.MatrixEndIndex; m++)
            {
                Matrix4x4 matrix = InstancedEntityManager.GetLevelMatrix(m);
                Matrix4x4.Decompose(matrix, out Vector3 scale, out Quaternion rot, out Vector3 pos);
                int assetIdx = instlvlModelEnt.AssetIndex;

                /// Mapping the mesh's origin into the physics shape's center origin
                Vector3 finalScale = CalculateBEPUScale(assetIdx, scale);
                Vector3 finalPos = CalculateBEPUPosition(assetIdx, pos, scale, rot);

                /// distance between the center origin of the shape and the object's origin;
                Vector3 offset = CalculateBEPUOffset(assetIdx, scale);
                BodyType bodyType = AssetManager.assetProps[assetIdx].type;
                ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
                Kind kind = Kind.Level;

                /// assigns shape indices
                int shapeIndex = ChooseSimpleShape(world, bodyType, shapeType, finalPos, rot, finalScale, offset, i, kind);
                //instlvlModelEnt.ShapeIndex = shapeIndex; /// Will figute this part out later as to how to store the shape indicies
            }
        
        }
    }

    public static void SetupCustomPhysicsShapes(Se3DPhysicsWorld world, MasterBuffers masterBuffers)
    {
        
        Se3DPoolComponent<LevelEntity<ModelEntity>> LvlModelEnts = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels);
        Se3DPoolComponent<LevelEntity<InstancedModelEntity>> InstLvlModelEnts = new Se3DPoolComponent<LevelEntity<InstancedModelEntity>>(InstancedEntityManager.LevelInstModels);
        for(int i = 0; i < LvlModelEnts.Length; i++)
        {
            ref var lvlModelEnt = ref ModelEntityManager.GetLevelModelEntity(i);
            Matrix4x4 m = lvlModelEnt.transformMatrix;
            Matrix4x4.Decompose(m, out Vector3 scale, out Quaternion rot, out Vector3 pos);
            int assetIdx = lvlModelEnt.AssetIndex;

            /// Mapping the mesh's origin into the physics shape's center origin
            Vector3 finalPos = CalculateBEPUPosition(assetIdx, pos, scale, rot);

            /// distance between the center origin of the shape and the object's origin;
            Vector3 offset = CalculateBEPUOffset(assetIdx, scale);
            BodyType bodyType = AssetManager.assetProps[assetIdx].type;
            ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
            Kind kind = Kind.Level;

            var meshRecord = AssetManager.GetMeshRecord(assetIdx);
            Span<Vector3> points = masterBuffers.GetVerticesFromMesh(meshRecord);

            /// assigns shape indices
            int shapeIndex = ChooseCustomShape(world, bodyType, shapeType, finalPos, rot, offset, i, kind, points);
            lvlModelEnt.ShapeIndex = shapeIndex;
           

        }

        for(int i = 0; i < InstLvlModelEnts.Length; i++)
        {
            ref var instlvlModelEnt = ref InstancedEntityManager.GetInstLevelModelEntity(i);
            for(int m = instlvlModelEnt.MatrixStartIndex; m < instlvlModelEnt.MatrixEndIndex; m++)
            {
                Matrix4x4 matrix = InstancedEntityManager.GetLevelMatrix(m);
                Matrix4x4.Decompose(matrix, out Vector3 scale, out Quaternion rot, out Vector3 pos);
                int assetIdx = instlvlModelEnt.AssetIndex;

                /// Mapping the mesh's origin into the physics shape's center origin
                Vector3 finalPos = CalculateBEPUPosition(assetIdx, pos, scale, rot);

                /// distance between the center origin of the shape and the object's origin;
                Vector3 offset = CalculateBEPUOffset(assetIdx, scale);
                BodyType bodyType = AssetManager.assetProps[assetIdx].type;
                ShapeType shapeType = AssetManager.assetProps[assetIdx].shape;
                Kind kind = Kind.Level;

                var meshRecord = AssetManager.GetMeshRecord(assetIdx);
                Span<Vector3> points = masterBuffers.GetVerticesFromMesh(meshRecord);

                /// assigns shape indices
                int shapeIndex = ChooseCustomShape(world, bodyType, shapeType, finalPos, rot, offset, i, kind, points);
                //instlvlModelEnt.ShapeIndex = shapeIndex; /// Will figute this part out later as to how to store the shape indicies
            }
        
        }
    }

    public static int ChooseCustomShape(
        Se3DPhysicsWorld world,
        BodyType bodyType,
        ShapeType shapeType, 
        Vector3 pos, 
        Quaternion rot, 
        Vector3 offset,
        int i, 
        Kind kind,
        Span<Vector3> points
    )

    {
        ShapeManager set = world.shapeManager;

        int shapeIndex = -1;

        switch (bodyType, shapeType)
        {
            case (BodyType.Static, ShapeType.Convex): 
                shapeIndex = set.StoreStaticHandle(
                    i,
                    CreateStaticConvexHull(world, world.sim, points, pos, rot),
                    kind
                );
                break;
            
            case (BodyType.Dynamic, ShapeType.Convex): 
                shapeIndex = set.StoreDynamicHandle(
                    i,
                    CreateDynamicConvexHull(world, world.sim, points, pos, rot),
                    kind,
                    offset
                );
                break;
        }

        return shapeIndex;

    }


    public static int ChooseSimpleShape(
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

        int shapeIndex = -1;

        switch (bodyType, shapeType) 
        {
            case (BodyType.Static, ShapeType.Box): 
                shapeIndex = set.StoreStaticHandle(
                    i,
                    CreateStaticBox(world.sim, pos, rot, scale),
                    kind
                );
                break;

            case (BodyType.Dynamic, ShapeType.Box):
                shapeIndex = set.StoreDynamicHandle(
                    i,
                    CreateDynamicBox(world.sim, pos, rot, scale),
                    kind,
                    offset
                );
                break;
            
            case (BodyType.Kinematic, ShapeType.Box):
                shapeIndex = set.StoreDynamicHandle(
                    i,
                    CreateKinematicBox(world.sim, scale, pos, rot),
                    kind,
                    offset
                );
                break;
            case (BodyType.Static, ShapeType.Sphere): 
                shapeIndex = set.StoreStaticHandle(
                    i,
                    CreateStaticSphere(world.sim, pos, rot, scale),
                    kind
                );
                break;
            case (BodyType.Dynamic, ShapeType.Sphere):
                shapeIndex = set.StoreDynamicHandle(
                    i,
                    CreateDynamicSphere(world.sim, pos, rot, scale),
                    kind,
                    offset
                );
                break;
            
            case (BodyType.Kinematic, ShapeType.Sphere):
                shapeIndex = set.StoreDynamicHandle(
                    i,
                    CreateKinematicSphere(world.sim, pos, rot, scale),
                    kind,
                    offset
                );
                break;
            
            case (BodyType.Static, ShapeType.Plane):
                shapeIndex = set.StoreStaticHandle(
                    i,
                    CreateStaticPlane(world.sim, pos, rot, scale),
                    kind
                );
                break;
            
            case (BodyType.Static, ShapeType.Cylinder):
                shapeIndex = set.StoreStaticHandle(
                    i,
                    CreateStaticCylinder(world.sim, pos, rot, scale),
                    kind
                );
                break;
            
            case (BodyType.Static, ShapeType.Convex):
                shapeIndex = set.StoreStaticHandle(
                    i,
                    CreateStaticCylinder(world.sim, pos, rot, scale),
                    kind
                );
                break;
        }

        return shapeIndex;

    }

}