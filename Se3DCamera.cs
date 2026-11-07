using System.Numerics;

public static class Se3DCamera
{
    public static ThirdPersonCamera TPCam;

    public static void CreateThirdPersonCamera(Vector3 pos, Vector3 rot, float FOV)
    {
        TPCam = new ThirdPersonCamera(pos, rot, FOV);
    }
}