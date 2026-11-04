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

public static class Se3DPhysicsShapes
{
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

    public static StaticHandle CreateStaticBox(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        var box = new Box(size.X, size.Y, size.Z);
        TypedIndex boxShapeIndex = sim.Shapes.Add(box);
        StaticDescription stcBoxDescription = new StaticDescription(
            new RigidPose(pos, rot),
            boxShapeIndex
        );
        StaticHandle stcHandle = sim.Statics.Add(stcBoxDescription);
        return stcHandle;
    }

    public static StaticHandle CreateStaticPlane(Simulation sim, Vector3 pos, Quaternion rot, Vector3 size)
    {
        var boxPlane = new Box(size.X, size.Y, size.Z);
        TypedIndex boxPlaneShapeIndex = sim.Shapes.Add(boxPlane);
        float halfScale = size.Y / 2;
        Vector3 newPos = new Vector3(pos.X, pos.Y - halfScale, pos.Z);
        StaticDescription stcBoxPlaneDescription = new StaticDescription(
            new RigidPose(newPos, rot),
            boxPlaneShapeIndex
        );
        StaticHandle stcHandle = sim.Statics.Add(stcBoxPlaneDescription);
        return stcHandle;
    }

}