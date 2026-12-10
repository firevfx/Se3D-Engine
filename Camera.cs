using System.Numerics;

public class Camera
{
    public Vector3 Position;
    public Vector3 Direction => Vector3.Normalize(Position - Target);
    private Vector3 WorldUp;
    public Vector3 Target;
    public Vector3 Right => GetRightVector();
    public Vector3 Up => GetCameraUpVector();

    public Vector3 Forward => Vector3.Normalize(Target - Position);
    public float Yaw { get; set; }
    public float Pitch { get; set; }
    float FOV;

    public Camera(Vector3 pos, Vector3 rot, float _FOV)
    {
        Position = pos;
        WorldUp = new Vector3(0.0f, 1.0f, 0.0f); /// usual world up vector
        Target = SetupCameraTarget(pos, rot);
        FOV = _FOV;
    }
    public Vector3 SetupCameraTarget(Vector3 pos, Vector3 rot)
    {   
        Vector3 rotRad = new Vector3(Conversions.ToRadians(rot.X), Conversions.ToRadians(rot.Y), Conversions.ToRadians(rot.Z));

        Pitch = rotRad.X - MathF.PI / 2f; // Blender camera X = 90° is level
        Yaw = rotRad.Y;
        
        Vector3 forward = GetForwardVector();

        /// Calculate target, aka the point the camera looks at. Target is the "look at" place;
        float targetX = pos.X + forward.X;
        float targetY = pos.Y + forward.Y;
        float targetZ = pos.Z + forward.Z;
        Vector3 target = new Vector3(targetX, targetY, targetZ);
        return target;
    }

    private Vector3 GetForwardVector()
    {
        /// Points to where the camera faces
        float forwardX = -(MathF.Cos(Pitch) * MathF.Sin(Yaw));
        float forwardY = MathF.Sin(Pitch);
        float forwardZ = -(MathF.Cos(Pitch) * MathF.Cos(Yaw));
        Vector3 forward = new Vector3(forwardX, forwardY, forwardZ);
        return forward;
    }

    public Vector3 GetRightVector()
    {
        return Vector3.Normalize(Vector3.Cross(WorldUp, Direction));
    }

    public Vector3 GetCameraUpVector()
    {
        return Vector3.Cross(Direction, Right);
    }

    public Matrix4x4 GetViewMatrix()
    {
        return Matrix4x4.CreateLookAt(Position, Target, WorldUp);
    }

    public Matrix4x4 GetProjectionMatrix(int screenWidth, int screenHeight)
    {
        float fovRadians = MathF.PI / 180.0f * FOV;
        float aspectRatio = (float)screenWidth/screenHeight;
        /// 0.1f is the near plane, 100.0f is the far plane.
        return Matrix4x4.CreatePerspectiveFieldOfView(fovRadians, aspectRatio, 0.1f, 100.0f);
    }

    public void UpdateMatrices(ShaderUniforms uniforms, SilkShader shader, int screenWidth, int screenHeight)
    {
        shader.Use();
        Matrix4x4 viewMatrix = GetViewMatrix();
        Matrix4x4 projectionMatrix = GetProjectionMatrix(screenWidth, screenHeight);
        uniforms.SetUniform(shader.shaderProgramHandle, "view", viewMatrix);
        uniforms.SetUniform(shader.shaderProgramHandle, "projection", projectionMatrix);
    }

    public void UpdateRenderShaderViewPos(ShaderUniforms uniforms, SilkShader shader)
    {
        shader.Use();
        uniforms.SetUniform(shader.shaderProgramHandle, "viewPos", Position);
    }
}