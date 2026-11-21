using System.Numerics;
using System;
using System.IO;
using System.Runtime.InteropServices;

using Silk.NET.OpenGL;

public class SilkShader : IDisposable
{
    private uint shaderProgramHandle;
    private GL gl;

    public void Dispose() => gl.DeleteProgram(shaderProgramHandle);
    public void Use() => gl.UseProgram(shaderProgramHandle);

    public SilkShader(GL _gl, string? vertexPath = null, string? fragmentPath = null)
    {
        gl = _gl;
        shaderProgramHandle = gl.CreateProgram();

        uint? vertexHandle = null;
        uint? fragmentHandle = null;

        if(vertexPath != null) 
        {
            vertexHandle = LoadSilkShader(ShaderType.VertexShader, vertexPath);
            gl.AttachShader(shaderProgramHandle, vertexHandle.Value);
        }
        
        if(fragmentPath != null) 
        {
            fragmentHandle = LoadSilkShader(ShaderType.FragmentShader, fragmentPath);
            gl.AttachShader(shaderProgramHandle, fragmentHandle.Value);
        }

        gl.LinkProgram(shaderProgramHandle);

        gl.GetProgram(shaderProgramHandle, GLEnum.LinkStatus, out var status);
        if(status == 0) throw new Exception($"Shader program failed to link due to {gl.GetProgramInfoLog(shaderProgramHandle)}");

        UnlinkAndDeleteShader(vertexHandle);
        UnlinkAndDeleteShader(fragmentHandle);
    }

    private void UnlinkAndDeleteShader(uint? handle)
    {
        if(handle == null) return;
        gl.DetachShader(shaderProgramHandle, handle.Value);
        gl.DeleteShader(handle.Value);
    }

    private uint LoadSilkShader(ShaderType type, string path)
    {
        string src = File.ReadAllText(path);
        uint handle = gl.CreateShader(type);
        gl.ShaderSource(handle, src);
        gl.CompileShader(handle);
        string infolog = gl.GetShaderInfoLog(handle);
        if(!string.IsNullOrWhiteSpace(infolog)) // checks if its NOT null, meaning it has an error
        {
            throw new Exception($"Error compiling SilkShader of type {type}, failed due to {infolog}")
        }
        return handle;

    }

    private uint LoadFallbackSilkShader(ShaderType type, string src)
    {
        uint handle = gl.CreateShader(type);
        gl.ShaderSource(handle, src);
        gl.CompileShader(handle);
        string infolog = gl.GetShaderInfoLog(handle);
        if(!string.IsNullOrWhiteSpace(infolog)) // checks if its NOT null, meaning it has an error
        {
            throw new Exception($"Error compiling SilkShader of type {type}, failed due to {infolog}")
        }
        return handle;
    }

    public unsafe void SetUniform(string name, float value)
    {
        int location = gl.GetUniformLocation(shaderProgramHandle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {shaderProgramHandle}");
        gl.Uniform1(location, value);
    }

    public unsafe void SetUniform(string name, Vector3 value)
    {
        int location = gl.GetUniformLocation(shaderProgramHandle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {shaderProgramHandle}");
        gl.Uniform3(location, value.X, value.Y, value.Z);

    }

    public unsafe void SetUniform(string name, Matrix4x4 value)
    {
        int location = gl.GetUniformLocation(shaderProgramHandle, name);
        if(location == -1) throw new Exception($"{name} uniform not found on this shader handle {shaderProgramHandle}");
        ReadOnlySpan<float> valueSpan = MemoryMarshal.CreateReadOnlySpan(ref value.M11, 16); /// treats the 16 floats as a continuous, unbroken list
        gl.UniformMatrix4(location, false, valueSpan);
    }
 
}