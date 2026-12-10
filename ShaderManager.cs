using System.Numerics;
using Silk.NET.OpenGL;

public class ShaderManager
{
    const string instanceShaderVS = "D:/Se3D/shaders/instance_vertex_shader.vs"; /// instance vertex shader

    const string renderVS = "D:/Se3D/shaders/render_vertex_shader.vs";
    const string renderFS = "D:/Se3D/shaders/render_fragment_shader.fs";

    
    const string staticLightmapFS = "D:/Se3D/shaders/lightmap_fragment_shader.fs"; // lightmap Fragment shader
    //const string staticLightmapVS = "D:/Se3D/shaders/static_lightmap_VS.vs"; // Vertex shader
    public GL gl;

    public SilkShader RenderInstShader { get; private set; }
    public SilkShader LightmapInstShader { get; private set; }
    public SilkShader RenderShader { get; private set; }

    public SilkShader LightmapShader { get; private set; }

    public ShaderManager(GL _gl)
    {
        gl = _gl;
        RenderShader = new SilkShader(gl, renderVS, renderFS);
        
        /// Lightmap will share the render vertex shader so that i dont need to duplicate the render matrices logic
        LightmapShader = new SilkShader(gl, renderVS, staticLightmapFS);

        /// instance shaders
        RenderInstShader = new SilkShader(gl, instanceShaderVS, renderFS);
        LightmapInstShader = new SilkShader(gl, instanceShaderVS, staticLightmapFS)
;
    }

}
