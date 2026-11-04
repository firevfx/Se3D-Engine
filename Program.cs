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

       Raylib.InitWindow(screenWidth, screenHeight, "Se3D Engine");
       Raylib.SetWindowPosition(0, 35);
       Raylib.SetTargetFPS(0);

       // creates the third person camera
       ThirdPersonCamera TPCam = new ThirdPersonCamera();

       bool physicsEnabled = false;

       /// creating physics here for now
       Vector3 gravity = new Vector3(0.0f, -9.81f, 0.0f);
       PhysicsSettings physSettings = new PhysicsSettings(gravity);

       /// Running it across 5 threads on your computer
       Se3DPhysicsWorld physicsWorld = new Se3DPhysicsWorld(5, physSettings);
       physicsEnabled = true;

       // sets default material ready
       //Sets the plain white material as slot 0 in the _mats[] array in the MaterialManager
       MaterialManager.InitializeDefaultMaterial();


       try
       {
           /// parses the static LEVEL assets glb
           Se3DAssetParser.ParseGLB(staticLevelAssets, true);
           Se3DAssetParser.ParseGLB(dynamicLevelAssets, true);
           Se3DAssetParser.ParseGLB(staticTransientAssets, false);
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

       /// For now, here, it sets up the phyiscs shapes but this will be put elsewhere or change later
       if(physicsEnabled)
       {
            SetupPhysicsShapes(physicsWorld); 
       }
       

       Console.WriteLine($"Active model count: {ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff+ModelEntityManager.LvlDynModelPool.Pool.ActiveCountCutoff}");
       for (int i = 0; i < ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff; i++)
       {
           int idx = ModelEntityManager.LvlStcModelPool.Pool.ActiveIndices[i];
           var e = ModelEntityManager.LevelModels[idx];
           //Matrix4x4.Decompose(e.Base.transformMatrix, out scale, out pos);
           //Console.WriteLine($" name: {AssetManager._assetNames[idx]}, slot {idx}, pos={pos}, scale={scale}");
       }

       for (int i = 0; i < ModelEntityManager.LvlDynModelPool.Pool.ActiveCountCutoff; i++)
       {
           int idx = ModelEntityManager.LvlDynModelPool.Pool.ActiveIndices[i];
           var e = ModelEntityManager.LevelModels[idx];
           //Matrix4x4.Decompose(e.Base.transformMatrix, out scale, out pos);
           //Console.WriteLine($" name: {AssetManager._assetNames[idx]}, slot {idx}, pos={pos}, scale={scale}");
       }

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
           
            Raylib.BeginMode3D(TPCam.camera);
            
                //Raylib.DrawGrid(20, 1.0f);

                Raylib.UpdateCamera(ref TPCam.camera, CameraMode.Free);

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


    

    public static void SetupPhysicsShapes(Se3DPhysicsWorld world)
    {
        Se3DPoolComponent<LevelEntity<ModelEntity>> lvlModelEnts = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels);

        for(int i = 0; i < AssetManager.assetProps.Level.Length; i++)
        {
            AssetManager.ShapeType shapeType = AssetManager.assetProps.Level[i].shape;
            if(shapeType == AssetManager.ShapeType.Box)
            {
                Matrix4x4 m = lvlModelEnts[i].Base.transformMatrix;
                Matrix4x4.Decompose(m, out Vector3 scale, out Quaternion rot, out Vector3 pos);
                AssetManager.EntityMobility mob = AssetManager.assetProps.Level[i].mobility;
                if(mob == AssetManager.EntityMobility.Dynamic)
                {
                    world.shapeManager.LevelPhysicsShapes.StoreDynamicHandle(
                    i, 
                    Se3DPhysicsShapes.CreateDynamicBox(world.sim, pos, rot, scale));
                    Console.WriteLine($"CREATED DYNAMIC PHYSICS BOX FOR {AssetManager.assetNames.Level[i]}");
                }
                else
                {
                    world.shapeManager.LevelPhysicsShapes.StoreStaticHandle(
                    i, 
                    Se3DPhysicsShapes.CreateStaticBox(world.sim, pos, rot, scale));
                    Console.WriteLine($"CREATED STATIC PHYSICS BOX FOR {AssetManager.assetNames.Level[i]}");
                }
            }

            if(shapeType == AssetManager.ShapeType.Plane)
            {
                Console.WriteLine("WE FOUND ONE OF TYPE PLANE");
                Matrix4x4 m = lvlModelEnts[i].Base.transformMatrix;
                Matrix4x4.Decompose(m, out Vector3 scale, out Quaternion rot, out Vector3 pos);
                AssetManager.EntityMobility mob = AssetManager.assetProps.Level[i].mobility;
                world.shapeManager.LevelPhysicsShapes.StoreStaticHandle(
                    i, 
                    Se3DPhysicsShapes.CreateStaticPlane(world.sim, pos, rot, scale));
                    Console.WriteLine($"CREATED STATIC PHYSICS PLANE FOR {AssetManager.assetNames.Level[i]}");
            }



        }
    }

    



}