using BepuPhysics;
using SharpGLTF.Schema2;
using System.Numerics;
using System.Text.Json;

public enum AssetType
{
    Skinned,

}

public static class Se3DAssetParser
{ 
    
    public static (MeshRecord, int[], Vector3, Vector3) ParseMesh(RenderBuffer RenderBuffer, SharpGLTF.Schema2.Mesh glbMesh)
    {
        List<int> materialsIndRaw = new List<int>();

        int previousPrimTracker = AssetManager.PrimitiveTracker;

        int primCount = glbMesh.Primitives.Count;

        Vector3 totalMin = new Vector3(float.MaxValue);
        Vector3 totalMax = new Vector3(float.MinValue);

        /// Checks if every primitive has the lightmap UVs;
        /// Important for rendering
        bool allHaveUV1 = false;

        for(int p = 0; p < primCount; p++)
        {
            
            int firstIndex = RenderBuffer.MasterBuffers.IndexBufferTracker;
            int firstVertex = RenderBuffer.MasterBuffers.VertexBufferTracker;


            var primitive = glbMesh.Primitives[p];
            var meshPosAccessor = primitive.GetVertexAccessor("POSITION"); // Grabs 3D point positions for the model
            var meshIndexAccessor = primitive.GetIndexAccessor(); // Grabs the index data regarding how the points connect
            var meshUV0Accessor = primitive.GetVertexAccessor("TEXCOORD_0"); // Texture slot 1, combined texture maps
            var meshUV1Accessor = primitive.GetVertexAccessor("TEXCOORD_1"); // Texture slot 2, lightmaps
            var meshNormalAccessor = primitive.GetVertexAccessor("NORMAL");
            var meshJointsAccessor  = primitive.GetVertexAccessor("JOINTS_0");
            var meshWeightsAccessor = primitive.GetVertexAccessor("WEIGHTS_0");



            allHaveUV1 = meshUV1Accessor != null;

            if(meshPosAccessor == null || meshIndexAccessor == null) 
                throw new Exception("Missing crucial index and position buffer data");
            

            IList<Vector3> positions = meshPosAccessor.AsVector3Array();
            var indices = primitive.GetIndices();

            IList<Vector2> uv0 = null;
            if (meshUV0Accessor != null) uv0 = meshUV0Accessor.AsVector2Array();

            IList<Vector2> uv1 = null;
            if (meshUV1Accessor != null) uv1 = meshUV1Accessor.AsVector2Array();

            IList<Vector3> normals = meshNormalAccessor.AsVector3Array();

            IList<Vector4> joints;
            if(meshJointsAccessor != null) joints = meshJointsAccessor.AsVector4Array();

            IList<Vector4> weights;
            if(meshWeightsAccessor != null) weights = meshWeightsAccessor.AsVector4Array();

            int vertexCount = positions.Count;

            int freeMatSlot = MaterialParsing.ParseAndSetupMaterial(primitive, RenderBuffer); // PARSES the material for this primitive

            for(int i = 0; i < positions.Count; i++)
            {
                /// edits the totalMin and totalMax, ensuring that it will be at its absolute bounds for this mesh even among many primitives
                totalMin = Vector3.Min(totalMin, positions[i]);
                totalMax = Vector3.Max(totalMax, positions[i]);
            }

            for(int i = 0; i < vertexCount; i++)
            {
                VertexAttributes vertex = new VertexAttributes {
                    Normal = normals[i],
                    TexCoords0 = uv0 != null ? uv0[i] : Vector2.Zero,
                    TexCoords1 = uv1 != null ? uv1[i] : Vector2.Zero
                };
                RenderBuffer.MasterBuffers.AddPositionToBuffer(positions[i]);
                RenderBuffer.MasterBuffers.AddVertexToBuffer(vertex);

            }

            for(int i = 0; i < indices.Count; i++)
            {
                RenderBuffer.MasterBuffers.AddIndexToBuffer(indices[i]);
            }


            PrimitiveRecord primRecord = new PrimitiveRecord {
                IndexStart = (uint)firstIndex,
                IndexCount = (uint)indices.Count,
                VertexStart = firstVertex,
                VertexCount = vertexCount, /// hopefully this is the accurate vertex count
                MaterialIndex = freeMatSlot,
            };

            AssetManager.AddPrimitiveRecord(primRecord);

            // ADDS IT TO THE RAW, DUPLICATED LIST FOR LATER
            materialsIndRaw.Add(freeMatSlot);
            
        }

        MeshRecord meshRecord = new MeshRecord {
            PrimitiveStart = previousPrimTracker,
            PrimitiveCount = primCount,
            HasLightmapUV = allHaveUV1
        };

        return (meshRecord, materialsIndRaw.ToArray(), totalMin, totalMax);

    }

    public static IList<Vector3> GetPositions(Accessor accessor)
    {
        IList<Vector3> positions = accessor.AsVector3Array();
        return positions;
    }

    public static IList<Vector2> GetUV0(Accessor accessor)
    {
        IList<Vector2> uv0 = null;
        if (accessor!= null) uv0 = accessor.AsVector2Array();
        return uv0;
    }
    



  


    public static void ParseGLB(RenderBuffer renderBuffer, string glbPath, bool isLevel)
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
        
        int numAssets = root.LogicalNodes.Where(n => n.Mesh != null).Select(n => n.Mesh).Distinct().Count();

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
        int fixedStructIndex;
        int fixedInstStructIndex;
        int fixedAssetIndex = AssetManager.LevelAssetCounter + AssetManager.TransientAssetCounter;

        //// THIS SETS THE STRUCT INDEX TO the associated counters from asset manager so it can carry across parsing and line up.
        /// For example, ifIi need to parse level dynamic/static separately the counter index carries over
        if(isLevel)
        {
            fixedStructIndex = AssetManager.LevelAssetCounter;
            fixedInstStructIndex = InstancedEntityManager.LevelInstEntityAmount;
        }
        else
        {
            fixedStructIndex = AssetManager.TransientAssetCounter;
            fixedInstStructIndex = InstancedEntityManager.TransientInstEntityAmount;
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
            
            AssetProperties props = default;

            if (firstNode.Mesh.Extras != null)
            {
                props = ParseProperties(firstNode);
            }

            /// PARSES IT
            (MeshRecord meshRecord, int[] chosenMats, Vector3 min, Vector3 max) = ParseMesh(renderBuffer, firstNode.Mesh);  

            AssetManager.AddMeshRecord(meshRecord);

            // MODEL ENTITY MANAGER: SETS UP THE LEVEL ASSET.
            if(isLevel)
            {
                SetupLevelAsset(firstNode.WorldMatrix, props.mobility, fixedStructIndex, fixedAssetIndex);
            }

            /// ASSET MANAGER: Adds it whether it is level or transient.

            /// adds the fixedAssetIndex as a FIXED index
            AssetManager.AddAssetInfo(assetName, fixedAssetIndex, isLevel); // Adds the LEVEL ASSET INFO to asset manager

            /// stores its bounds: BaseCenter, and BaseSize by passing in the max and min
            ModelDataManager.AddBounds(fixedAssetIndex, max, min);
            
            AssetManager.AddCustomProps(props, fixedAssetIndex);

            fixedStructIndex++; 
            fixedAssetIndex++;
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
            
            AssetProperties props = default;

            if (firstNode.Mesh.Extras != null)
            {
                props = ParseProperties(firstNode);
            }

            /// PARSES IT
            (MeshRecord meshRecord, int[] chosenMats, Vector3 min, Vector3 max) = ParseMesh(renderBuffer, firstNode.Mesh);  

            AssetManager.AddMeshRecord(meshRecord);

            /// grabs each node's matrices, TRANSPOSES THEM HERE, and adds them to the temporary list
            foreach(Node node in group)
            {
                instanceMatrices.Add(node.WorldMatrix);
            }

            if(isLevel)
            {
                SetupInstLevelAsset(fixedAssetIndex, instanceMatrices.ToArray(), fixedInstStructIndex);
            }

            /// ASSET MANAGER: Adds it whether it is level or transient.

            /// adds the counterAssetIndex as a FIXED index
            AssetManager.AddAssetInfo(assetName, fixedAssetIndex, isLevel); // Adds the LEVEL ASSET INFO to asset manager

            /// stores its bounds: BaseCenter, and BaseSize, by passing in the min and max
            ModelDataManager.AddBounds(fixedAssetIndex, max, min);
            
            AssetManager.AddCustomProps(props, fixedAssetIndex);
            

            fixedInstStructIndex++; 
            fixedAssetIndex++;
        }
    } 

    public static string ParseCustomProperty(string json, Node node, string property)
    {
        // SharpGLTF manages extras via a LogicalNode's Extras property which behaves as a JsonNode framework object
        string parsedProp = "none";
        using (JsonDocument doc = JsonDocument.Parse(json))
        {
            if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty(property, out JsonElement prop))
            {
                parsedProp = prop.GetString() ?? "";
            }
        }
        return parsedProp;
    }

    public static AssetProperties ParseProperties(Node node)
    {
        string jsonString = node.Mesh.Extras.ToString();
        
        string mobility = ParseCustomProperty(jsonString, node, "mobility");
        string shapeType = ParseCustomProperty(jsonString, node, "collision");
        string bodyType = ParseCustomProperty(jsonString, node, "type");

        // converts the property strings into an enum, ignoring capitalization via the 'true' parameter
        if (!Enum.TryParse<EntityMobility>(mobility, true, out EntityMobility parsedMob)) 
        {
            throw new Exception($"Invalid mobility type");
        }
        Enum.TryParse<ShapeType>(shapeType, true, out ShapeType parsedShapeType);
        Enum.TryParse<BodyType>(bodyType, true, out BodyType parsedType);

        return new AssetProperties { mobility = parsedMob, shape = parsedShapeType, type = parsedType };

    }

    public static void ParseDistinctMeshes(IGrouping<Mesh, Node> group, int structI, int assetI)
    {
            
            Node firstNode = group.First();

            if (firstNode.Mesh == null) return;
            
            string assetName = firstNode.Name ?? "UnknownAsset";
            
            AssetProperties props = default;

            if (firstNode.Mesh.Extras != null)
            {
                props = ParseProperties(firstNode);
            }

            /// PARSES IT
            (MeshRecord meshRecord, int[] chosenMats, Vector3 min, Vector3 max) = ParseMesh(renderBuffer, firstNode.Mesh);  

            AssetManager.AddMeshRecord(meshRecord);

            // MODEL ENTITY MANAGER: SETS UP THE LEVEL ASSET.
            if(isLevel)
            {
                SetupLevelAsset(firstNode.WorldMatrix, props.mobility, fixedStructIndex, fixedAssetIndex);
            }

            /// ASSET MANAGER: Adds it whether it is level or transient.

            /// adds the fixedAssetIndex as a FIXED index
            AssetManager.AddAssetInfo(assetName, fixedAssetIndex, isLevel); // Adds the LEVEL ASSET INFO to asset manager

            /// stores its bounds: BaseCenter, and BaseSize by passing in the max and min
            ModelDataManager.AddBounds(fixedAssetIndex, max, min);
            
            AssetManager.AddCustomProps(props, fixedAssetIndex);

            fixedStructIndex++; 
            fixedAssetIndex++;
    }
  


          


    public static void SetupLevelAsset(Matrix4x4 transformMatrix, EntityMobility mob, int counterIndex, int assetInd)
    {
        
        if(mob == EntityMobility.Static)
        {
            ModelEntityManager.AssignStcLevelModel(transformMatrix, counterIndex, assetInd);
        }
        else
        {
             ModelEntityManager.AssignDynLevelModel(transformMatrix,  counterIndex, assetInd);
        }
    }


    public static void SetupInstLevelAsset(int assetInd, Matrix4x4[] matrices, int counterIndex)
    {
        InstancedEntityManager.AssignLvlInstancedModel(assetInd, matrices, counterIndex);
    }




}


