

public static class ModelsConfig
{
    public const string staticLevelAssets = "D:/Se3D/mainGLTFs/level_static.glb"; // static level assets
    public const string dynamicLevelAssets = "D:/Se3D/mainGLTFs/level_dynamic.glb"; // dynamic level assets
    public const string staticTransientAssets = "D:/Se3D/mainGLTFs/transient_static.glb"; // static transient assets
    public const string dynamicTransientAssets = "D:/Se3D/mainGLTFs/transient_dynamic.glb"; // dynamic transient assets

    ///  FOR TESTING, CHANGE THIS LATER
    public const string dynamicAnimatedAsset = "D:/Se3D/mainGLTFs/level_animation.glb"; 
}

public static class ShadersConfig
{
    public const string instanceShaderVS = "D:/Se3D/shaders/instance_vertex_shader.vs"; /// instance vertex shader
    public const string renderVS = "D:/Se3D/shaders/render_vertex_shader.vs"; /// render vertex shader
    public const string renderFS = "D:/Se3D/shaders/render_fragment_shader.fs"; //// render fragment shader
    public const string staticLightmapFS = "D:/Se3D/shaders/lightmap_fragment_shader.fs"; // lightmap Fragment shader
}