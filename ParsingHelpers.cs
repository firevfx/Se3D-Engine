using System.Text.Json;
using System.Numerics;
using SharpGLTF.Schema2;
using SharpGLTF.Memory;
using System.Data;
public static class AssetParsingHelpers
{
    public static string ParseCustomProperty(string json, string property)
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

    public static void OffloadAssetInfo(in MeshRecord record, string assetName, int assetIndex, AssetProperties props, bool isLevel)
    {
        AssetManager.AddMeshRecord(record);
        AssetManager.AddAssetInfo(assetName, assetIndex, isLevel);
        AssetManager.AddCustomProps(props, assetIndex);
    }

    public static void AddAssetBounds(int assetI, Vector3 min, Vector3 max)
    {
        ModelDataManager.AddBounds(assetI, max, min);
    }

    public static void SetupLevelAsset(in Matrix4x4 transformMatrix, EntityMobility mob, int counterIndex, int assetInd)
    {
        if(mob == EntityMobility.Static)
            ModelEntityManager.AssignStcLevelModel(transformMatrix, counterIndex, assetInd);
        else
             ModelEntityManager.AssignDynLevelModel(transformMatrix,  counterIndex, assetInd);
    }

    public static void SetupAnimatedLevelAsset(in Matrix4x4 transformMatrix, int counterIndex, int meshStart, int meshCount)
    {
        AnimatedEntityManager.AssignDynLevelModel(transformMatrix, counterIndex, meshStart, meshCount);
    }


    public static void SetupInstLevelAsset(int assetInd, Matrix4x4[] matrices, int counterIndex)
    {
        InstancedEntityManager.AssignLvlInstancedModel(assetInd, matrices, counterIndex);
    }
    
    public static AssetProperties ParseProperties(Node node)
    {
        string jsonString = node.Mesh.Extras.ToString();
        
        string mobility = ParseCustomProperty(jsonString, "mobility");
        string shapeType = ParseCustomProperty(jsonString, "collision");
        string bodyType = ParseCustomProperty(jsonString, "type");

        // converts the property strings into an enum, ignoring capitalization via the 'true' parameter
        if (!Enum.TryParse<EntityMobility>(mobility, true, out EntityMobility parsedMob)) 
        {
            throw new Exception($"Invalid mobility type");
        }
        Enum.TryParse<ShapeType>(shapeType, true, out ShapeType parsedShapeType);
        Enum.TryParse<BodyType>(bodyType, true, out BodyType parsedType);

        return new AssetProperties { mobility = parsedMob, shape = parsedShapeType, type = parsedType };

    }

    public static (AssetProperties, string) SetupNode(Node node)
    {
        string assetName = node.Name ?? "UnknownAsset";
        
        AssetProperties props = default;

        if (node.Mesh.Extras != null)
        {
            props = ParseProperties(node);
        }
        return(props, assetName);
    }

    public static void CheckAllocations(string path, ModelRoot root, int alloc)
    {
        int numAssets = root.LogicalNodes.Where(n => n.Mesh != null).Select(n => n.Mesh).Distinct().Count();
        if(numAssets > alloc)
            throw new InvalidOperationException($"Cannot load '{path}': it has {numAssets} assets, over the alloc limit");
    }

    public static AssetParsingData GetAssetAccessorData(SharpGLTF.Schema2.MeshPrimitive primitive)
    {
        var meshPosAccessor = primitive.GetVertexAccessor("POSITION"); 
        var meshIndexAccessor = primitive.GetIndexAccessor(); 
        var meshNormalAccessor = primitive.GetVertexAccessor("NORMAL");
        var meshUV0Accessor = primitive.GetVertexAccessor("TEXCOORD_0");
        var meshUV1Accessor = primitive.GetVertexAccessor("TEXCOORD_1");
        


        if(meshPosAccessor == null || meshIndexAccessor == null) 
            throw new Exception("Missing crucial index and position buffer data");
    
        var _positions = meshPosAccessor is not null ? (Vector3Array)meshPosAccessor.AsVector3Array() : default; // Grabs 3D point positions for the model
        var _indices =  meshIndexAccessor is not null ? (IntegerArray)meshIndexAccessor.AsIndicesArray() : default; // Grabs the index data regarding how the points connect
        var _normals = meshNormalAccessor is not null ? (Vector3Array)meshNormalAccessor.AsVector3Array() : default;
        var _uv0 = meshUV0Accessor is not null ? (Vector2Array)meshUV0Accessor.AsVector2Array() : default; // Texture slot 1, combined texture maps
        var _uv1 = meshUV1Accessor is not null ? (Vector2Array)meshUV1Accessor.AsVector2Array() : default; // Texture slot 2, lightmaps

        return new AssetParsingData
        {
            positions = _positions,
            indices = _indices,
            normals = _normals,
            uv0 = _uv0,
            uv1 = _uv1
        };
    }

    public static RigParsingData GetAssetRigData(SharpGLTF.Schema2.MeshPrimitive primitive)
    {
        var meshJointsAccessor = primitive.GetVertexAccessor("JOINTS_0");
        var meshWeightsAccessor = primitive.GetVertexAccessor("WEIGHTS_0");

        var _joints = (Vector4Array)meshJointsAccessor.AsVector4Array();
        var _weights = (Vector4Array)meshWeightsAccessor.AsVector4Array();

        return new RigParsingData
        {
            joints = _joints,
            weights = _weights
        };
    }


}