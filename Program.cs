using System.Numerics;
using System;
using System.Diagnostics;

using Silk.NET.Windowing;
using Silk.NET.Maths;
using Silk.NET.Input;
using Silk.NET.OpenGL;

class se3dEngine
{
   public static unsafe void Main()
   {
      const int initialScreenWidth = 1280;
      const int initialScreenHeight = 720;

      int currScreenWidth = initialScreenWidth;
      int currScreenHeight = initialScreenHeight;

      const string lvlLightmapImage = "D:/Se3D/Lightmaps/level_static_lightmap.png"; // static level lightmap
      

      const string staticLevelAssets = "D:/Se3D/mainGLTFs/level_static.glb"; // static level assets
      const string dynamicLevelAssets = "D:/Se3D/mainGLTFs/level_dynamic.glb"; // dynamic level assets
      const string staticTransientAssets = "D:/Se3D/mainGLTFs/transient_static.glb"; // static transient assets
      const string dynamicTransientAssets = "D:/Se3D/mainGLTFs/transient_dynamic.glb"; // dynamic transient assets
       
      IWindow window = null;
      BufferContextSetup bufferSetup = new BufferContextSetup();

      MasterBuffers masterBuffers = null;
      RenderBuffer renderBuffer = null;

      Se3DRenderer Renderer = null;
      LightmapImageContext lightmapContext;
      ShaderManager shaderManager = null;
      ShaderUniforms shaderUniforms = null;


     // Vector2 mouseDelta = Vector2.Zero;

      // creates the third person camera
      Vector3 cameraPos = new Vector3(-13.4f, 2.1f, -8.3f);
      Vector3 cameraRot = new Vector3(79.6f, 269.7f, 0.0f);
      float fov = 27.0f;
      ThirdPersonCamera TPCam = new ThirdPersonCamera(cameraPos, cameraRot, fov);

      /// creating physics here for now
      Vector3 gravity = new Vector3(0.0f, -9.81f, 0.0f);
      PhysicsSettings physSettings = new PhysicsSettings(gravity);
      PhysicsShapeSetup physSetup;

      /// Running it across 5 threads on your computer
      Se3DPhysicsWorld physicsWorld = new Se3DPhysicsWorld(threadCount: 5, physSettings);

      Se3DScriptManager scriptsManager = new Se3DScriptManager();

      WindowOptions options = WindowOptions.Default with 
      {
         Size = new Vector2D<int>(initialScreenWidth, initialScreenHeight),
         Title = "Se3D Engine",
         FramesPerSecond = 60,
         UpdatesPerSecond = 60,
         VSync = false
      };

      window = Window.Create(options);


      void KeyDown(IKeyboard keyboard, Key key, int keyCode) 
      {
         if (key == Key.Escape)
         {
            window.Close();
         }
      }

      void OnMouseMove(IMouse mouse, Vector2 position)
      { 
         Se3DInput.GetMouseDelta(position.X, position.Y);
      }

      void OnLoad()
      {
         bufferSetup.WindowContextSetup(window);

         masterBuffers = new MasterBuffers(Se3DAlloc.VertexBufferAlloc, Se3DAlloc.IndexBufferAlloc, Se3DAlloc.InstancedMatricesBufferAlloc);

         /// allocates huge vertex and index buffers here upon creation so they can be filled after
         renderBuffer = new RenderBuffer(bufferSetup.gl, masterBuffers);

         //// ENABLE DEPTH 
         renderBuffer.gl.Enable(EnableCap.DepthTest);

         /// Fragment shader converts linear to sRGB in the framebuffer
         renderBuffer.gl.Enable(EnableCap.FramebufferSrgb);
         
         SetupKeyboardInput();

         SetupAssetParsing(renderBuffer);

         /// fills our big master buffers with the data from when we parsed
         renderBuffer.FillMasterVertexBuffer();
         renderBuffer.FillMasterIndexBuffer();
         renderBuffer.FillMasterInstancedVertexBuffer(); /// FILLS THE INSTANCED BUFFER
         renderBuffer.FillMasterPositionsBuffer();

         SetupMaterialsAndShaders();
         SecureAssets();
         SetupPhysicsShapes();

         // Set up AFTER buffer has been allocated property in SetupAssetParsing()
         Renderer = new Se3DRenderer(renderBuffer, shaderUniforms, shaderManager);

         SetupGameScripts();
      }

      void OnUpdate(double deltaTime) /// CPU updates only, and anything that should be passed to the GPU (OnRender())
      {
         physicsWorld.Step((float)deltaTime);



         // Updates the game logic scripts
         scriptsManager.UpdateScripts((float)deltaTime);
      }

      void OnRender(double deltaTime) // GPU-updates only such as rendering, lighting, etc.
      {
         bufferSetup.Clear();
         TPCam.camera.UpdateMatrices(shaderUniforms, shaderManager.RenderShader, currScreenWidth, currScreenHeight);
         TPCam.camera.UpdateMatrices(shaderUniforms, shaderManager.LightmapShader, currScreenWidth, currScreenHeight);
         TPCam.camera.UpdateMatrices(shaderUniforms, shaderManager.RenderInstShader, currScreenWidth, currScreenHeight);
         TPCam.camera.UpdateMatrices(shaderUniforms, shaderManager.LightmapInstShader, currScreenWidth, currScreenHeight);

         /// Just... change this later. Forget about it. If it works it works.
         TPCam.camera.UpdateRenderShaderViewPos(shaderUniforms, shaderManager.RenderShader);
         Renderer.Render(); /// DOES ALL RENDERING
      }

      void OnFrameBufferResize(Vector2D<int> newSize)
      {
         if(newSize.X == 0 || newSize.Y == 0) return;
         currScreenWidth = newSize.X;
         currScreenHeight = newSize.Y;

         bufferSetup.FrameBufferResize(newSize); // scales up your objects accordingly and proportionally if your window resizes
      }

      void OnWindowClosing()
      {
         physicsWorld.Dispose();
         bufferSetup.Dispose();
      }

      window.Load += OnLoad;
      window.Update += OnUpdate;
      window.Render += OnRender;
      window.FramebufferResize += OnFrameBufferResize;
      window.Closing += OnWindowClosing;

      window.Run();

      void SetupAssetParsing(RenderBuffer renderBuffer)
      {
         
         
         try
         {
            /// parses the TRANSIENT assets glbs
            Se3DAssetParser.ParseGLB(renderBuffer, staticTransientAssets, isLevel: false);
            Se3DAssetParser.ParseGLB(renderBuffer, dynamicTransientAssets, isLevel: false);

            /// parses the LEVEL assets glbs
            Se3DAssetParser.ParseGLB(renderBuffer, staticLevelAssets, isLevel: true);
            Se3DAssetParser.ParseGLB(renderBuffer, dynamicLevelAssets, isLevel: true);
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

      }

      void SetupKeyboardInput()
      {
         IInputContext inputContext = window.CreateInput();
         for(int i = 0; i < inputContext.Keyboards.Count; i++)
         {
            inputContext.Keyboards[i].KeyDown += KeyDown;
         }  

         Se3DInput.SetupInput(inputContext);

         for(int i = 0; i < inputContext.Mice.Count; i++)
         {
            inputContext.Mice[i].Cursor.CursorMode = CursorMode.Raw;
            inputContext.Mice[i].MouseMove += OnMouseMove;
         }  
      }

      void SetupMaterialsAndShaders()
      {
         MaterialParsing.InitializeDefaultMaterial(bufferSetup.gl);
         shaderManager = new ShaderManager(bufferSetup.gl);
         shaderUniforms = new ShaderUniforms(bufferSetup.gl);
         
         // Setup and Apply lightmap
         lightmapContext = new LightmapImageContext(bufferSetup.gl, lvlLightmapImage);
         
         //ShaderManager.LoadInstanceShader(instanceShaderVS);
         //ShaderManager.ApplyInstanceShader();
      }

      void SecureAssets()
      {
         AssetManager.SecureAssetLookup(); /// Secure asset lookup to frozen dictionary
      }

      void SetupPhysicsShapes()
      {
         /// For now, here, it sets up the physics shapes but this will be put elsewhere or change later
         physSetup = new PhysicsShapeSetup(physicsWorld, masterBuffers);
      }

      void SetupGameScripts()
      {
         Se3DSystems gameSystems = new Se3DSystems {PhysicsWorld = physicsWorld, Camera = TPCam};
         // Loads the Se3D game logic scripts, also passes in the physiscs world created here so game scripts can access it
         scriptsManager.LoadScripts(gameSystems);

         // runs the void Start functions in the Se3D game logic scripts
         scriptsManager.StartScripts();
      }

   }
}