using System.Numerics;
using System;
using System.Diagnostics;

using Silk.NET.Windowing;
using Silk.NET.Maths;
using Silk.NET.Input;

class se3dEngine
{
   public static unsafe void Main()
   {
      const int screenWidth = 1280;
      const int screenHeight = 720;

      const string staticLightmapFS = "D:/Se3D/static_lightmap_FS.fs"; // Fragment shader
      const string staticLightmapVS = "D:/Se3D/static_lightmap_VS.vs"; // Vertex shader

      const string instanceShaderVS = "D:/Se3D/instance_vertex_shader.vs"; /// instance vertex shader

      const string VS = "D:/Se3D/render_vertex_shader.vs";
      const string FS = "D:/Se3D/render_fragment_shader.fs";

      const string lvlLightmapImage = "D:/Se3D/Lightmaps/level_static_lightmap.png"; // static level lightmap

      const string staticLevelAssets = "D:/Se3D/mainGLTFs/level_static.glb"; // static level assets
      const string dynamicLevelAssets = "D:/Se3D/mainGLTFs/level_dynamic.glb"; // dynamic level assets
      const string staticTransientAssets = "D:/Se3D/mainGLTFs/transient_static.glb"; // static transient assets
      const string dynamicTransientAssets = "D:/Se3D/mainGLTFs/transient_dynamic.glb"; // dynamic transient assets
       
      IWindow window;
      BufferContextSetup bufferSetup = new BufferContextSetup();
      RenderBuffer renderBuffer = null;
      Se3DRenderer Renderer = null;


      Vector2 mouseDelta = Vector2.Zero;

      // creates the third person camera
      Vector3 cameraPos = new Vector3(-13.4f, 2.1f, -8.3f);
      Vector3 cameraRot = new Vector3(79.6f, 269.7f, 0.0f);
      float fov = 27.0f;
      ThirdPersonCamera TPCam = new ThirdPersonCamera(cameraPos, cameraRot, fov);

      /// creating physics here for now
      Vector3 gravity = new Vector3(0.0f, -9.81f, 0.0f);
      PhysicsSettings physSettings = new PhysicsSettings(gravity);

      /// Running it across 5 threads on your computer
      Se3DPhysicsWorld physicsWorld = new Se3DPhysicsWorld(threadCount: 5, physSettings);

      Se3DScriptManager scriptsManager = new Se3DScriptManager();

      WindowOptions options = WindowOptions.Default with 
      {
         Size = new Vector2D<int>(screenWidth, screenHeight),
         Title = "Se3D Engine"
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
         mouseDelta += Se3DInput.GetMouseDelta(position.X, position.Y, TPCam.GetSensitivity());
      }

      void OnLoad()
      {
         bufferSetup.WindowContextSetup(window);

         /// allocates huge vertex and index buffers here upon creation so they can be filled after
         renderBuffer = new RenderBuffer(bufferSetup.gl, Se3DAlloc.VertexBufferAlloc, Se3DAlloc.IndexBufferAlloc);


         SetupKeyboardInput();

         SetupAssetParsing(renderBuffer);

         /// tells the VAO how to read the data we will fill in subsequently
         renderBuffer.SetVertexAttribPointers();

         /// fills our big master buffers with the data from when we parsed
         renderBuffer.FillMasterVertexBuffer();
         renderBuffer.FillMasterIndexBuffer();
         

         /// Set up AFTER buffer has been allocated property in SetupAssetParsing()
         Renderer = new Se3DRenderer(renderBuffer);

         SetupMaterialsAndShaders();
         SecureAssets();
         SetupPhysicsShapes();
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
         TPCam.camera.UpdateMatrices(ShaderManager.RenderShader, screenWidth, screenHeight);
         Renderer.Render(renderBuffer); /// DOES ALL RENDERING
      }

      void OnFrameBufferResize(Vector2D<int> newSize)
      {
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
          /// load the key render shader
         ShaderManager.gl = bufferSetup.gl;
         ShaderManager.LoadRenderShader(VS, FS);
         

         // sets default material ready
         //Sets the plain white material as slot 0 in the _mats[] array in the MaterialManager
         MaterialManager.InitializeDefaultMaterial();
         //ShaderManager.LoadLightmapShaders(staticLightmapFS, staticLightmapVS); // LOAD LIGHTMAP SHADER
         //MaterialManager.LoadLevelLightmap(lvlLightmapImage); // LOAD the level lightmap
         //ShaderManager.LoadInstanceShader(instanceShaderVS);
         //ShaderManager.ApplyInstanceShader();

        

         //MaterialManager.ApplyStaticLightmapToModels(); // Apply lightmap
      }

      void SecureAssets()
      {
         AssetManager.SecureAssetLookup(); /// Secure asset lookup to frozen dictionary
      }

      void SetupPhysicsShapes()
      {
         /// For now, here, it sets up the physics shapes but this will be put elsewhere or change later
         Se3DPhysicsShapes.SetupPhysicsShapes(physicsWorld); 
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