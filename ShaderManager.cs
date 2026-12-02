using System.Numerics;
using Silk.NET.OpenGL;
using System.Runtime.InteropServices;

public class ShaderManager
{
    const string instanceShaderVS = "D:/Se3D/shaders/instance_vertex_shader.vs"; /// instance vertex shader

    const string renderVS = "D:/Se3D/shaders/render_vertex_shader.vs";
    const string renderFS = "D:/Se3D/shaders/render_fragment_shader.fs";

    
    const string staticLightmapFS = "D:/Se3D/shaders/static_lightmap_FS.fs"; // Fragment shader
    const string staticLightmapVS = "D:/Se3D/shaders/static_lightmap_VS.vs"; // Vertex shader
    public GL gl;

    public SilkShader InstanceShader { get; private set; }
    public SilkShader RenderShader { get; private set; }

    public SilkShader LightmapShader { get; private set; }

    public ShaderManager(GL _gl)
    {
        gl = _gl;
        RenderShader = new SilkShader(gl, renderVS, renderFS);
        InstanceShader = new SilkShader(gl, instanceShaderVS);
        LightmapShader = new SilkShader(gl, staticLightmapVS, staticLightmapFS);

    }

    public void SetUniform(uint handle, string name, float value)
    {
        int location = gl.GetUniformLocation(handle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {handle}");
        gl.Uniform1(location, value);
    }

    public void SetUniform(uint handle, string name, Vector3 value)
    {
        int location = gl.GetUniformLocation(handle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {handle}");
        gl.Uniform3(location, value.X, value.Y, value.Z);

    }

    public void SetUniform(uint handle, string name, in Matrix4x4 value)
    {
        int location = gl.GetUniformLocation(handle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {handle}");
        ReadOnlySpan<float> valueSpan = MemoryMarshal.CreateReadOnlySpan(in value.M11, 16); /// treats the 16 floats as a continuous, unbroken list
        gl.UniformMatrix4(location, false, valueSpan);
    }


}
