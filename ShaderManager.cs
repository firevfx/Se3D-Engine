using System.Numerics;
using Silk.NET.OpenGL;

public class ShaderManager()
{
    private GL gl;

    public SilkShader lightmapShader; // new shader class we made
    public SilkShader instanceShader;

    public bool hasLightmapShader;
    public bool hasInstanceShader;

    public ShaderManager(GL _gl)
    {
        gl = _gl;
    }

    
    public void LoadLightmapShaders(string fShaderPath, string vShaderPath)
    {
        if(File.Exists(fShaderPath) && File.Exists(vShaderPath))
        {
            lightmapShader = new SilkShader(gl, vShaderPath, fShaderPath);
            hasLightmapShader = true;
        }
    }

    public static unsafe void LoadInstanceShader(string instanceShaderPath)
    {
        instanceShader = new SilkShader(instanceShaderPath, null) // does not take a fragment shader
        hasInstanceShader = true;
    }


}
