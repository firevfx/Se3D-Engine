using System.Numerics;
using System;
using System.IO;
using System.Runtime.InteropServices;

using Silk.NET.OpenGL;

public class SilkShader : IDisposable
{
    public uint shaderProgramHandle { get; private set; }
    private GL gl;

    public void Dispose() => gl.DeleteProgram(shaderProgramHandle);
    public void Use() => gl.UseProgram(shaderProgramHandle);

    public SilkShader(GL gl, string? vertexPath = null, string? fragmentPath = null)
    {


        this.gl = gl;
        shaderProgramHandle = gl.CreateProgram();

        uint? vertexHandle = null;
        uint? fragmentHandle = null;

        if(vertexPath != null) 
        {
            if(!File.Exists(vertexPath)) throw new Exception("Shader path does not exist");
            vertexHandle = LoadSilkShader(ShaderType.VertexShader, vertexPath);
            gl.AttachShader(shaderProgramHandle, vertexHandle.Value);
        }
        
        if(fragmentPath != null) 
        {
            if(!File.Exists(fragmentPath)) throw new Exception("Shader path does not exist");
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
            throw new Exception($"Error compiling SilkShader of type {type}, failed due to {infolog}");
        }
        return handle;

    }


    /// strictly as backup in case its ever needed later don't worry about this for now
    private uint LoadFallbackSilkShader(ShaderType type, string src)
    {
        uint handle = gl.CreateShader(type);
        gl.ShaderSource(handle, src);
        gl.CompileShader(handle);
        string infolog = gl.GetShaderInfoLog(handle);
        if(!string.IsNullOrWhiteSpace(infolog)) // checks if its NOT null, meaning it has an error
        {
            throw new Exception($"Error compiling SilkShader of type {type}, failed due to {infolog}");
        }
        return handle;
    }

   
 
}