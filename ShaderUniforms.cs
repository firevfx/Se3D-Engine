
using Silk.NET.OpenGL;
using System.Numerics;
using System.Runtime.InteropServices;

public class ShaderUniforms
{
    private GL gl;
    public ShaderUniforms(GL gl)
    {
        this.gl = gl;
    }

    public void SetUniform(uint handle, string name, float value)
    {
        int location = gl.GetUniformLocation(handle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {handle}");
        gl.Uniform1(location, value);
    }

    public void SetUniform(uint handle, string name, int value)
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