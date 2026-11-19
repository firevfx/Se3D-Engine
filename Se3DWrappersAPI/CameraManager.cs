using System.Numerics;
using System;


public class CameraWrappers
{
    public readonly ThirdPersonCamera TPCam;

    public CameraWrappers(ThirdPersonCamera tpcam)
    {
        TPCam = tpcam;
    }

    public void Update(Vector3 target)
    {
        TPCam.Update(target);
    }

    public Vector3 GetNormalizedForward()
    {
        return TPCam.flattenedForward;
    }
}