using System.Numerics;

public class ThirdPersonCamera
{
    public Camera camera;
    const float sensitivity = 0.01f; /// for more control, I specified sensitivity here rather than in the base camera class
    public float pitch;
    public float yaw;
    public Vector3 flattenedForward;

    public ThirdPersonCamera(Vector3 pos, Vector3 rot, float fovY)
    {
        camera = new Camera(pos, rot, fovY);
    }

    public float GetSensitivity()
    {
        return sensitivity;
    }


    public void Update(Vector3 target)
    {
        Vector2 delta = Se3DInput.GetMouseDelta();
        yaw -= delta.X * sensitivity;
        /// Clamps the pitch 
        pitch = Math.Clamp(pitch - delta.Y * sensitivity, -1.4f, 0.1f);
        camera.Yaw = yaw;
        camera.Pitch = pitch;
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
