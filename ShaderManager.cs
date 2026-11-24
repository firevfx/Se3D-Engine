using System.Numerics;
using Silk.NET.OpenGL;
using System.Runtime.InteropServices;

public static class ShaderManager
{
    public static GL gl;

    public static SilkShader lightmapShader; // new shader class we made
    public static SilkShader instanceShader;
    public static SilkShader RenderShader;

    public static bool hasLightmapShader;
    public static bool hasInstanceShader;
    public static bool hasRenderShader;

    public static void LoadRenderShader(string VS, string FS)
    {
        if(File.Exists(VS) && File.Exists(FS))
        {
            RenderShader = new SilkShader(gl, VS, FS);
            hasRenderShader = true;
        }
        else
        {
            Console.WriteLine("Shaders don't exist");
        }
    }

    public static void LoadLightmapShaders(string fShaderPath, string vShaderPath)
    {
        if(File.Exists(fShaderPath) && File.Exists(vShaderPath))
        {
            lightmapShader = new SilkShader(gl, vShaderPath, fShaderPath);
            hasLightmapShader = true;
        }
    }

    public static unsafe void LoadInstanceShader(string instanceShaderPath)
    {
        if(File.Exists(instanceShaderPath))
        {
            instanceShader = new SilkShader(gl, instanceShaderPath, null); // does not take a fragment shader
            hasInstanceShader = true;
        }
        
    }

    public static SilkShader GetRenderShader()
    {
        return RenderShader;
    }

    public static unsafe void SetUniform(uint handle, string name, float value)
    {
        int location = gl.GetUniformLocation(handle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {handle}");
        gl.Uniform1(location, value);
    }

    public static unsafe void SetUniform(uint handle, string name, Vector3 value)
    {
        int location = gl.GetUniformLocation(handle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {handle}");
        gl.Uniform3(location, value.X, value.Y, value.Z);

    }

    public static unsafe void SetUniform(uint handle, string name, Matrix4x4 value)
    {
        int location = gl.GetUniformLocation(handle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {handle}");
        ReadOnlySpan<float> valueSpan = MemoryMarshal.CreateReadOnlySpan(ref value.M11, 16); /// treats the 16 floats as a continuous, unbroken list
        gl.UniformMatrix4(location, false, valueSpan);
    }


}
