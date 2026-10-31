using System.Numerics;
using Raylib_cs;

public class ThirdPersonCamera
{
    public Camera3D camera;
    public Vector3 currentPos => camera.Position;
    public Vector3 currentLookAt => camera.Target;


    public ThirdPersonCamera()
    {
        camera = SetupCamera();
    }

    public Camera3D SetupCamera()
    {
        Camera3D camera = new Camera3D();
        camera.Position = new Vector3(-40.3f, 63.0f, -66.4f);
        camera.Target = new Vector3(0.0f, 0.0f, 0.0f);
        camera.Up = new Vector3(0.0f, 1.0f, 0.0f);
        camera.FovY = 39.6f;
        camera.Projection = CameraProjection.Perspective;
        return camera;
    }

    public void Update(float dt, Vector3 playerPos)
    {
         
    }
}
