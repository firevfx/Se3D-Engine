using Raylib_cs;
using System.Numerics;
using System;
using System.Diagnostics;


class se3dEngine
{
    public static unsafe void Main()
    {
       const int screenWidth = 1280;
       const int screenHeight = 720;

       const string staticLightmapFS = "D:/Se3D/static_lightmap_FS.fs"; // Fragment shader
       const string staticLightmapVS = "D:/Se3D/static_lightmap_VS.vs"; // Vertex shader

       const string instanceShaderVS = "D:/Se3D/instance_vertex_shader.vs"; /// instance vertex shader

       const string lvlLightmapImage = "D:/Se3D/Lightmaps/level_static_lightmap.png"; // static level lightmap

       const string staticLevelAssets = "D:/Se3D/mainGLTFs/level_static.glb"; // static level assets
       const string dynamicLevelAssets = "D:/Se3D/mainGLTFs/level_dynamic.glb"; // dynamic level assets
       const string staticTransientAssets = "D:/Se3D/mainGLTFs/transient_static.glb"; // static transient assets
       const string dynamicTransientAssets = "D:/Se3D/mainGLTFs/transient_dynamic.glb"; // dynamic transient assets
       
       /// 4x multisampling on geometry to remove some of the jagged lines, is a bit GPU-costly though
       Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint); 

       Raylib.InitWindow(screenWidth, screenHeight, "Se3D Engine");
       Raylib.SetWindowPosition(0, 35);
       Raylib.SetTargetFPS(144);

       // creates the third person camera
       Vector3 cameraPos = new Vector3(-13.4f, 2.1f, -8.3f);
       Vector3 cameraRot = new Vector3(79.6f, 269.7f, 0.0f);
       float fov = 27.0f;

       /// sets up camera
       Se3DCamera.SetupCamera(cameraPos, cameraRot, fov);

       /// creating physics here for now
       Vector3 gravity = new Vector3(0.0f, -9.81f, 0.0f);
       PhysicsSettings physSettings = new PhysicsSettings(gravity);

       /// Running it across 5 threads on your computer
       Se3DPhysicsWorld physicsWorld = new Se3DPhysicsWorld(threadCount: 5, physSettings);

       /// sets the static physics world to the one just created, just so it can be accessed for now in game logic
       /// Probably will remove this, temporary.
       Se3DPhysics.World = physicsWorld;

       // sets default material ready
       //Sets the plain white material as slot 0 in the _mats[] array in the MaterialManager
       MaterialManager.InitializeDefaultMaterial();


       try
       {
           

           /// parses the TRANSIENT assets glbs
           Se3DAssetParser.ParseGLB(staticTransientAssets, isLevel: false);
           Se3DAssetParser.ParseGLB(dynamicTransientAssets, isLevel: false);

           /// parses the LEVEL assets glbs
           Se3DAssetParser.ParseGLB(staticLevelAssets, isLevel: true);
           Se3DAssetParser.ParseGLB(dynamicLevelAssets, isLevel: true);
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

       Console.WriteLine($"Number of Materials: {MaterialManager._mats.Count(m => !m.Equals(default(Raylib_cs.Material)))}");


       MaterialManager.LoadLightmapShaders(staticLightmapFS, staticLightmapVS); // LOAD LIGHTMAP SHADER
       MaterialManager.LoadLevelLightmap(lvlLightmapImage); // LOAD the level lightmap
       //MaterialManager.ApplyStaticLightmapToModels(); // Apply lightmap

       MaterialManager.LoadInstanceShader(instanceShaderVS);
       MaterialManager.ApplyInstanceShader();

       AssetManager.SecureAssetLookup(); /// Secure asset lookup to frozen dictionary

        /// For now, here, it sets up the physics shapes but this will be put elsewhere or change later
       Se3DPhysicsShapes.SetupPhysicsShapes(physicsWorld); 
       
       // Loads the Se3D game logic scripts
       Se3DScriptManager.LoadScripts();

       // runs the void Start functions in the Se3D game logic scripts
       Se3DScriptManager.StartScripts();

      

       Console.WriteLine($"Dynamic FREE Pool: {string.Join(", ", ModelEntityManager.TraDynModelPool.DynFreeIndices)}");
       
       while (!Raylib.WindowShouldClose())
       {
            float deltaTime = Raylib.GetFrameTime();
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Gray);
           
            Raylib.BeginMode3D(Se3DCamera.TPCam.camera);
            
                //Raylib.DrawGrid(20, 1.0f);

                //Raylib.UpdateCamera(ref Se3DCamera.TPCam, CameraMode.Custom);

                /// LATER call step here, and ALWAYS BEFORE IT UPDATES THE SCRIPTS TO AVOID INTERFERENCE
                /// Handles syncing the asset transforms to the physics already
                physicsWorld.Step(deltaTime);

                // Updates the game logic scripts
                Se3DScriptManager.UpdateScripts(deltaTime);
                
                long bytesBeforePrint = GC.GetAllocatedBytesForCurrentThread(); 

                //// RENDERS the regular model pools
                Se3DRendering.RenderModelPools();

                /// RENDERS the instanced model pools
                Se3DRendering.RenderInstancedModelPools();

                //long allocatedThisFrame = GC.GetAllocatedBytesForCurrentThread() - bytesBeforePrint;
                //Console.WriteLine($"Engine Leaked: {allocatedThisFrame} bytes");
                           
            Raylib.EndMode3D();

            Raylib.DrawFPS(10,10);
            Raylib.EndDrawing();
            
       }

       physicsWorld.Dispose();
       Raylib.CloseWindow();

    }


    



}