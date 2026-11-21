using System.Numerics;
using Raylib_cs;

public class ThirdPersonCamera
{
    public Camera camera;
    const float sensitivity = 0.01f;
    public float pitch;
    public float yaw;
    public Vector3 flattenedForward;

    public ThirdPersonCamera(Vector3 pos, Vector3 rot, float fovY)
    {
        camera = SetupCamera(pos, rot, fovY);
    }

    public Camera SetupCamera(Vector3 pos, Vector3 rot, float fovY)
    {
        Camera camera = new Camera();
        camera.Position = pos;
        camera.Target = SetupCameraTarget(pos, rot);
        camera.Up = new Vector3(0.0f, 1.0f, 0.0f);
        camera.FovY = fovY;
        camera.Projection = CameraProjection.Perspective;
        return camera;
    }

    public float GetSensitivity()
    {
        return sensitivity;
    }

    public Vector3 SetupCameraTarget(Vector3 pos, Vector3 rot)
    {   
        Vector3 rotRad = new Vector3(Conversions.ToRadians(rot.X), Conversions.ToRadians(rot.Y), Conversions.ToRadians(rot.Z));

        float pitch = rotRad.X - MathF.PI / 2f; // Blender camera X = 90° is level
        float yaw = rotRad.Y;
        
        /// Points to where the camera faces
        float forwardX = -(MathF.Cos(pitch) * MathF.Sin(yaw));
        float forwardY = MathF.Sin(pitch);
        float forwardZ = -(MathF.Cos(pitch) * MathF.Cos(yaw));
        Vector3 forward = new Vector3(forwardX, forwardY, forwardZ);

        /// Calculate target, aka the point the camera looks at. Target is the "look at" place;
        float targetX = pos.X + forward.X;
        float targetY = pos.Y + forward.Y;
        float targetZ = pos.Z + forward.Z;
        Vector3 target = new Vector3(targetX, targetY, targetZ);

        return target;
    }

    public void Update(Vector3 target)
    {
        Vector2 delta = Input.GetMouseDelta();
        yaw -= delta.X * sensitivity;
        /// Clamps the pitch 
        pitch = Math.Clamp(pitch - delta.Y * sensitivity, -1.4f, 0.1f);
        Vector3 forward = new Vector3(
            -(MathF.Cos(pitch) * MathF.Sin(yaw)),
            MathF.Sin(pitch),
            -(MathF.Cos(pitch) * MathF.Cos(yaw))
        );
        flattenedForward = Vector3.Normalize(new Vector3(forward.X, 0.0f, forward.Z));
        camera.Target = target + new Vector3(0, 1f, 0);
        camera.Position = camera.Target - forward * 10f;
    }
}
