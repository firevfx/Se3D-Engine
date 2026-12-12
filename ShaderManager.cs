using System.Numerics;
using Silk.NET.OpenGL;

public class ShaderManager
{
    public GL gl;

    public SilkShader RenderInstShader { get; private set; }
    public SilkShader LightmapInstShader { get; private set; }
    public SilkShader RenderShader { get; private set; }

    public SilkShader LightmapShader { get; private set; }

    public ShaderManager(GL gl)
    {
        this.gl = gl;
        RenderShader = new SilkShader(gl, ShadersConfig.renderVS, ShadersConfig.renderFS);
        
        /// Lightmap will share the render vertex shader so that i dont need to duplicate the render matrices logic
        LightmapShader = new SilkShader(gl, ShadersConfig.renderVS, ShadersConfig.staticLightmapFS);

        /// instance shaders
        RenderInstShader = new SilkShader(gl, ShadersConfig.instanceShaderVS, ShadersConfig.renderFS);
        LightmapInstShader = new SilkShader(gl, ShadersConfig.instanceShaderVS, ShadersConfig.staticLightmapFS)
;
    }

}
