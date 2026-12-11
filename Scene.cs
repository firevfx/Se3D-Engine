using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System.Numerics;

public class Se3DScene
{
    int ScreenWidth;
    int ScreenHeight;
    public GL gl;
    public BufferContextSetup BufferSetup;
    public MasterBuffers MasterBuffers;
    public RenderBuffer RenderBuffer;

    public Se3DRenderer Renderer;
    public LightmapImageContext lightmapContext;
    public ShaderManager ShaderManager;
    public ShaderUniforms ShaderUniforms;

    ThirdPersonCamera TPCam;

    PhysicsSettings physSettings;
    Se3DPhysicsWorld PhysicsWorld;

    Se3DScriptManager ScriptsManager = new Se3DScriptManager();

    const string staticLevelAssets = "D:/Se3D/mainGLTFs/level_static.glb"; // static level assets
    const string dynamicLevelAssets = "D:/Se3D/mainGLTFs/level_dynamic.glb"; // dynamic level assets
    const string staticTransientAssets = "D:/Se3D/mainGLTFs/transient_static.glb"; // static transient assets
    const string dynamicTransientAssets = "D:/Se3D/mainGLTFs/transient_dynamic.glb"; // dynamic transient assets

    const string lvlLightmapImage = "D:/Se3D/Lightmaps/level_static_lightmap.png"; // static level lightmap

    void EnableDepth() => gl.Enable(EnableCap.DepthTest);   
    void FrameBufferSRGB() => gl.Enable(EnableCap.FramebufferSrgb); 
    void SecureAssets() => AssetManager.SecureAssetLookup(); /// Secure asset lookup to frozen dictionary

    public Se3DScene(GL _gl, int screenWidth, int screenHeight)
    {
        gl = _gl;
        ScreenWidth = screenWidth;
        ScreenHeight = screenHeight;
    }

    public void Load()
    {
        MasterBuffers = new MasterBuffers(Se3DAlloc.VertexBufferAlloc, Se3DAlloc.IndexBufferAlloc, Se3DAlloc.InstancedMatricesBufferAlloc);
        /// allocates huge vertex and index buffers here upon creation so they can be filled after
        RenderBuffer = new RenderBuffer(gl, MasterBuffers);

        EnableDepth();

         /// Fragment shader converts linear to sRGB in the framebuffer
        FrameBufferSRGB();

        Setup();
    }

    void Setup()
    {
        SetupCamera();
        SetupAssets();
        SetupMaterialsAndShaders();
        SetupPhysics();
        SetupGameScripts();
    }

    public void Update(double deltaTime)
    {
         PhysicsWorld.Step((float)deltaTime);
         // Updates the game logic scripts
         ScriptsManager.UpdateScripts((float)deltaTime);
    }

    public void Render()
    {
         TPCam.camera.UpdateMatrices(ShaderUniforms, ShaderManager.RenderShader, ScreenWidth, ScreenHeight);
         TPCam.camera.UpdateMatrices(ShaderUniforms, ShaderManager.LightmapShader, ScreenWidth, ScreenHeight);
         TPCam.camera.UpdateMatrices(ShaderUniforms, ShaderManager.RenderInstShader, ScreenWidth, ScreenHeight);
         TPCam.camera.UpdateMatrices(ShaderUniforms, ShaderManager.LightmapInstShader, ScreenWidth, ScreenHeight);

         /// Just... change this later. Forget about it. If it works it works.
         TPCam.camera.UpdateRenderShaderViewPos(ShaderUniforms, ShaderManager.RenderShader);
         Renderer.Render(); /// DOES ALL RENDERING
    }

    public void Resize(Vector2D<int> newSize)
    {
        if (newSize.X == 0 || newSize.Y == 0) return;
        ScreenWidth = newSize.X;
        ScreenHeight = newSize.Y;
    }

    public void SetupAssets()
    {
         try
         {
            /// parses the LEVEL assets glbs
            Se3DAssetParser.ParseGLB(RenderBuffer, staticLevelAssets, isLevel: true);
            Se3DAssetParser.ParseGLB(RenderBuffer, dynamicLevelAssets, isLevel: true);
            /// parses the TRANSIENT assets glbs
            Se3DAssetParser.ParseGLB(RenderBuffer, staticTransientAssets, isLevel: false);
            Se3DAssetParser.ParseGLB(RenderBuffer, dynamicTransientAssets, isLevel: false);     
         }
         catch (InvalidOperationException e)
         {
            Console.Error.WriteLine($"[Se3D] Load failed: {e.Message}");
            Environment.Exit(1);
         }
         catch (Exception ex)
         {
            Console.Error.WriteLine($"PARSE FAILED: " + ex);
            Environment.Exit(1);
         }

         /// fills our big master buffers with the data from when we parsed
         RenderBuffer.FillMasterVertexBuffer();
         RenderBuffer.FillMasterIndexBuffer();
         RenderBuffer.FillMasterInstancedVertexBuffer(); 
         RenderBuffer.FillMasterPositionsBuffer();

         SecureAssets();
    }

    void SetupMaterialsAndShaders()
    {
        MaterialParsing.InitializeDefaultMaterial(gl);
        ShaderManager = new ShaderManager(gl);
        ShaderUniforms = new ShaderUniforms(gl);
        
        // Setup and Apply lightmap
        lightmapContext = new LightmapImageContext(gl, lvlLightmapImage);
        Renderer = new Se3DRenderer(RenderBuffer, ShaderUniforms, ShaderManager);
    }

    void SetupPhysics()
    {
        Vector3 gravity = new Vector3(0.0f, -9.81f, 0.0f);
        physSettings = new PhysicsSettings(gravity);

         /// Running it across 5 threads on your computer
        PhysicsWorld = new Se3DPhysicsWorld(threadCount: 5, physSettings);

        PhysicsShapeSetup physSetup = new(PhysicsWorld, MasterBuffers);
    }

    void SetupCamera()
    {
        Vector3 cameraPos = new Vector3(-13.4f, 2.1f, -8.3f);
        Vector3 cameraRot = new Vector3(79.6f, 269.7f, 0.0f);
        float fov = 27.0f;
        // creates the third person camera
        TPCam = new ThirdPersonCamera(cameraPos, cameraRot, fov);
    }

    void SetupGameScripts()
    {

        Se3DSystems gameSystems = new Se3DSystems {PhysicsWorld = PhysicsWorld, Camera = TPCam};
        // Loads the Se3D game logic scripts, also passes in the physiscs world created here so game scripts can access it
        ScriptsManager.LoadScripts(gameSystems);

        // runs the void Start functions in the Se3D game logic scripts
        ScriptsManager.StartScripts();
    }

    public void Close()
    {
        PhysicsWorld.Dispose();
        RenderBuffer.Dispose();
        
    }



}