using SharpGLTF.Schema2;
using System.Numerics;
using System.Collections.Generic;
using Raylib_cs;
using System.Text.Json;
using System.Linq;
using System.Runtime.InteropServices;


public static class Se3DAssetParser
{ 
    
    public static unsafe (Raylib_cs.Model, int[]) ParseModel(SharpGLTF.Schema2.Mesh glbMesh, string mobility)
    {
        List<Raylib_cs.Mesh> meshes = new List<Raylib_cs.Mesh>();
        List<int> materialsIndDistinct = new List<int>();
        List<int> materialsIndRaw = new List<int>();
        List<Raylib_cs.Material> rawMats = new List<Raylib_cs.Material>();

        int primCount = glbMesh.Primitives.Count;

        for(int p = 0; p < primCount; p++)
        {
            var primitive = glbMesh.Primitives[p];
            var meshPosAccessor = primitive.GetVertexAccessor("POSITION"); // Grabs 3D point positions for the model
            var meshIndexAccessor = primitive.GetIndexAccessor(); // Grabs the index data regarding how the points connect
            var meshUV0Accessor = primitive.GetVertexAccessor("TEXCOORD_0"); // Texture slot 1, combined texture maps
            var meshUV1Accessor = primitive.GetVertexAccessor("TEXCOORD_1"); // Texture slot 2, lightmaps

            if(meshPosAccessor == null || meshIndexAccessor == null) 
                throw new Exception("Missing crucial index and position buffer data");

            IList<Vector3> positions = meshPosAccessor.AsVector3Array();
            var indices = primitive.GetIndices();

            IList<Vector2> uv0; // was null before but to remove warning
            if (meshUV0Accessor != null) uv0 = meshUV0Accessor.AsVector2Array();

            IList<Vector2> uv1; // was null before but to remove warning
            if (meshUV1Accessor != null) uv1 = meshUV1Accessor.AsVector2Array();

            int vertexCount = positions.Count;
            int triCount = indices.Count / 3;
            
            float[] verticesArray = new float[vertexCount * 3];
            ushort[] indicesArray = new ushort[indices.Count];

            float[] uv0Array = null; 
            if(meshUV0Accessor != null)
            {
                uv0Array = new float[vertexCount * 2];
            }

            float[] uv1Array = null;
            if(meshUV1Accessor != null)
            {
                uv1Array = new float[vertexCount * 2];
            }

            for(int i = 0; i < vertexCount; i++)
            {
                verticesArray[i * 3 + 0] = positions[i].X;
                verticesArray[i * 3 + 1] = positions[i].Y;
                verticesArray[i * 3 + 2] = positions[i].Z;
            } 

            for(int i = 0; i < indices.Count; i++)
            {
                indicesArray[i] = (ushort)indices[i];
            }

            if(meshUV0Accessor != null)
            {
                IList<Vector2> uv0Data = meshUV0Accessor.AsVector2Array();
                for(int i = 0; i < vertexCount; i++)
                {
                    uv0Array[i * 2 + 0] = uv0Data[i].X;
                    uv0Array[i * 2 + 1] = uv0Data[i].Y;
                }
            }

            if(meshUV1Accessor != null)
            {
                IList<Vector2> uv1Data = meshUV1Accessor.AsVector2Array();
                for(int i = 0; i < vertexCount; i++)
                {
                    uv1Array[i * 2 + 0] = uv1Data[i].X;
                    uv1Array[i * 2 + 1] = uv1Data[i].Y;
                }
            }

            Raylib_cs.Mesh mesh = default;
            mesh.VertexCount = vertexCount;
            mesh.TriangleCount = triCount;

            fixed (float* pVert = verticesArray)
            fixed (ushort* pIndices = indicesArray)
            fixed (float* pUV0 = uv0Array)
            fixed (float* pUV1 = uv1Array)
            {
                mesh.Vertices = pVert;
                mesh.Indices = pIndices;
                if (uv0Array != null) mesh.TexCoords = pUV0;
                if (uv1Array != null) mesh.TexCoords2 = pUV1;

                 // uploads mesh to VRAM 
                if(mobility == "static")
                {
                    Raylib.UploadMesh(ref mesh, false);
                }
                else
                {
                    Raylib.UploadMesh(ref mesh, true); 
                }
                mesh.Vertices = null;
                mesh.TexCoords = null;
                mesh.TexCoords2 = null;

            }

            meshes.Add(mesh); // Adds it to the temporary list.

            int freeMatSlot = MaterialParsing.ParseAndSetupMaterial(primitive); // PARSES the material for this primitive

            Raylib_cs.Material primMat = MaterialManager._mats[0]; // Sets it to the plain white material initially.


            // ADDS IT TO THE RAW, DUPLICATED LIST FOR LATER
            materialsIndRaw.Add(freeMatSlot);


            // Prevents duplication of the material indices in the temporary materials list
            if(!materialsIndDistinct.Contains(freeMatSlot))
            {
                materialsIndDistinct.Add(freeMatSlot);
                if(freeMatSlot != -1)
                {
                    primMat = MaterialManager._mats[freeMatSlot]; 
                }
                rawMats.Add(primMat); // Adds it to the temporary Materials list
            }
            
        }

        Raylib_cs.Material[] matsArray = rawMats.ToArray();
        Raylib_cs.Mesh[] meshesArray = meshes.ToArray();

        // SETS up model default;
        Raylib_cs.Model model = default;


        /// PREVENTS HEAVY ALLOCATIONS FOR SINGLE PRIMITIVE AND SINGLE MESH MODELS
        if(primCount == 1 && meshesArray.Length == 1)
        {
            model = Raylib.LoadModelFromMesh(meshesArray[0]); 
            model.Materials[0] = matsArray[0];
            return (model, materialsIndRaw.ToArray());
        }


        model.MeshCount = meshesArray.Length;
        model.MaterialCount = matsArray.Length;

        /// dealing with pointers
        unsafe
        {
            /// ALLOCATES MEMORY via Raylib.MemAlloc
            model.Meshes = (Raylib_cs.Mesh*)Raylib.MemAlloc((uint)(model.MeshCount * Marshal.SizeOf<Raylib_cs.Mesh>()));
            model.Materials = (Raylib_cs.Material*)Raylib.MemAlloc((uint)(model.MaterialCount * Marshal.SizeOf<Raylib_cs.Material>()));
            model.MeshMaterial = (int*)Raylib.MemAlloc((uint)(model.MeshCount * sizeof(int)));

            /// Assigns them to the model.
            for(int i = 0; i < meshesArray.Length; i++)
            {
                model.Meshes[i] = meshesArray[i];
            }

            for(int i = 0; i < matsArray.Length; i++)
            {
                model.Materials[i] = matsArray[i];
            }

            for(int i = 0; i < materialsIndRaw.Count; i++)
            {
                int rawInd = materialsIndRaw[i];
                int distinctIndSlot = materialsIndDistinct.IndexOf(rawInd);
                model.MeshMaterial[i] = distinctIndSlot;
            }
        }
        return(model, materialsIndDistinct.ToArray());

    }




    public static void ParseGLB(string glbPath, bool isLevel)
    {
        if (!File.Exists(glbPath)) return;
        
        ModelRoot root = ModelRoot.Load(glbPath);

        int currentAlloc;

        if(isLevel)
        {
            currentAlloc = Se3DAlloc.LevelModelAlloc;
        }
        else
        {
            currentAlloc = Se3DAlloc.TransientModelAlloc;
        }
        
        int numAssets = root.LogicalNodes.Count(n => n.Mesh != null);

        if(numAssets > currentAlloc)
        {
            throw new InvalidOperationException(
                $"Cannot load '{glbPath}': it has {numAssets} assets, over the alloc limit");
        }
        else
        {
            Console.WriteLine($"All good. {numAssets}/{currentAlloc} Assets.");
        }

        /// fixed index for level assets here
        int counterIndex;

        //// THIS SETS THE COUNTER INDEX TO the associated counters from asset manager so it can carry across parsing.
        /// For example, if i need to parse level dynamic/static separately the counter index carries over
        if(isLevel)
        {
            
            counterIndex = AssetManager.LevelAssetCounter;
        }
        else
        {
            counterIndex = AssetManager.TransientAssetCounter;
        }
    
        var groupedMeshes = root.LogicalNodes 
            .Where(node => node.Mesh != null) 
            .GroupBy(node => node.Mesh);

        var distinctGroups = groupedMeshes.Where(group => group.Count() == 1);
        var instancedGroups = groupedMeshes.Where(group => group.Count() > 1);

        foreach(var group in distinctGroups)
        {
            Node firstNode = group.First();

            if (firstNode.Mesh == null) continue;
            string assetName = firstNode.Name ?? "UnknownAsset";
            string mob = "";
            string collisionShape = "";

            if (firstNode.Mesh.Extras != null)
            {
                // SharpGLTF manages extras via a LogicalNode's Extras property which behaves as a JsonNode framework object
                mob = ParseCustomProperty(firstNode, "mobility");
                collisionShape = ParseCustomProperty(firstNode, "collision");
                Console.WriteLine($"Node: {firstNode.Name}, Collision: {collisionShape}");
            }

            /// PARSES IT
            (Raylib_cs.Model rayModel, int[] chosenMats) = ParseModel(firstNode.Mesh, mob);  

            
            // MODEL ENTITY MANAGER: SETS UP THE LEVEL ASSET.
            if(isLevel)
            {
                SetupLevelAsset(firstNode.WorldMatrix, mob, counterIndex);
            }

           
            

            /// ASSET MANAGER: Adds it whether it is level or transient.
            if(isLevel)
            {
                /// adds the counterIndex as a FIXED index
                AssetManager.AddLevelAsset(assetName, rayModel, counterIndex, chosenMats); // Adds the LEVEL ASSET to asset manager

                 /// ASSET MANAGER: ADDS OUR CUSTOM PROPERTIES
                AssetManager.AddCustomProps(mob, collisionShape, counterIndex, isLevel); 
            }
            else
            {
                AssetManager.AddTransientAsset(assetName, rayModel, counterIndex);

                 /// ASSET MANAGER: ADDS OUR CUSTOM PROPERTIES
                AssetManager.AddCustomProps(mob, collisionShape, counterIndex, isLevel);         
            }

        
            counterIndex++; // increment
        } 



        //// INSTANCED ASSETS


        foreach(var group in instancedGroups)
        {
            List<Matrix4x4> instanceMatrices = new List<Matrix4x4>();
            int instCount = group.Count();

            //// Only parses the first node in the group since theyd likely all be the same via my logic of instances
            Node firstNode = group.First();
            if (firstNode.Mesh == null) continue;
            string assetName = firstNode.Name ?? "UnknownAsset";
            string mob = "";
            string collisionShape = "";

            if (firstNode.Mesh.Extras != null)
            {
                mob = ParseCustomProperty(firstNode, "mobility");
                collisionShape = ParseCustomProperty(firstNode, "collision");
            }

            /// PARSES IT
            (Raylib_cs.Model rayModel, int[] chosenMats) = ParseModel(firstNode.Mesh, mob);  


            /// grabs each node's matrices, TRANSPOSES THEM HERE, and adds them to the temporary list
            foreach(Node node in group)
            {
                Matrix4x4 transposedMatr = Matrix4x4.Transpose(node.WorldMatrix); /// transposing it here for now
                instanceMatrices.Add(transposedMatr);
            }

            if(isLevel)
            {
                SetupInstLevelAsset(instanceMatrices.ToArray(), counterIndex);
            }

            /// ASSET MANAGER: Adds it whether it is level or transient.
            if(isLevel)
            {
                /// adds the counterIndex as a FIXED index
                AssetManager.AddLevelAsset(assetName, rayModel, counterIndex, chosenMats); // Adds the LEVEL ASSET to asset manager

                /// ASSET MANAGER: ADDS OUR CUSTOM PROPERTIES
                AssetManager.AddCustomProps(mob, collisionShape, counterIndex, isLevel); 
            }
            else
            {
                AssetManager.AddTransientAsset(assetName, rayModel, counterIndex);

                /// ASSET MANAGER: ADDS OUR CUSTOM PROPERTIES
                AssetManager.AddCustomProps(mob, collisionShape, counterIndex, isLevel);              
            }

            

            counterIndex++;
        }
    } 

    public static string ParseCustomProperty(Node node, string property)
    {
        // SharpGLTF manages extras via a LogicalNode's Extras property which behaves as a JsonNode framework object
        string jsonString = node.Mesh.Extras.ToString();
        string parsedProp = "none";
        using (JsonDocument doc = JsonDocument.Parse(jsonString))
        {
            if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty(property, out JsonElement prop))
            {
                parsedProp = prop.GetString() ?? "";
            }
        }

        return parsedProp;
    }


          


    public static void SetupLevelAsset(Matrix4x4 transformMatrix, string mob, int counterIndex)
    {
        
        if(mob == "static")
        {
            ModelEntityManager.AssignStcLevelModel(transformMatrix, counterIndex);
        }
        else
        {
             ModelEntityManager.AssignDynLevelModel(transformMatrix,  counterIndex);
        }
    }

    public static void SetupTransientAsset(Matrix4x4 transformMatrix, string mob, int counterIndex, int[] chosenMats)
    {

        if(mob == "static")
        {
            ModelEntityManager.AssignStcTransientModel(transformMatrix, counterIndex);
        }
        else
        {
            ModelEntityManager.AssignDynTransientModel(transformMatrix, counterIndex);
        } 

    }

    public static void SetupInstTransientAsset(Matrix4x4[] matrices, int counterIndex, int count)
    {
        InstancedEntityManager.AssignTraInstancedModel(matrices, counterIndex, count);
    }

    public static void SetupInstLevelAsset(Matrix4x4[] matrices, int counterIndex)
    {
        InstancedEntityManager.AssignLvlInstancedModel(matrices, counterIndex);
    }




}


