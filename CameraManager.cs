using System.Numerics;
using System;


public static class Se3DCamera
{
    public static ThirdPersonCamera TPCam;

    public static void SetupCamera(Vector3 pos, Vector3 rot, float fovY)
    {
        TPCam = new ThirdPersonCamera(pos, rot, fovY);
    }

    public static void Update(Vector3 target)
    {
        TPCam.Update(target);
    }

    public static Vector3 GetNormalizedForward()
    {
        return TPCam.flattenedForward;
    }
}