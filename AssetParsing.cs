using BepuPhysics;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpGLTF.Memory;
using SharpGLTF.Schema2;
using System.Numerics;


public struct AssetParsingData
{
    public Vector3Array positions;
    public IntegerArray indices;
    public Vector3Array normals;
    public Vector2Array uv0;
    public Vector2Array uv1;
}

public struct RigParsingData
{
    public Vector4Array joints;
    public Vector4Array weights;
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
            int firstIndex = RenderBuffer.MasterBuffers.MasterIndexBuffer.BufferTracker;
            int firstVertex = RenderBuffer.MasterBuffers.MasterVertexBuffer.BufferTracker;
    
            var primitive = glbMesh.Primitives[p];

            AssetParsingData data = AssetParsingHelpers.GetAssetAccessorData(primitive); // grabs the needed accessor data

            allHaveUV1 = primitive.GetVertexAccessor("TEXCOORD_1") != null;
            
            int freeMatSlot = MaterialParsing.ParseAndSetupMaterial(primitive, RenderBuffer); // PARSES the material for this primitive

            for(int i = 0; i < data.positions.Count; i++)
            {
                /// edits the totalMin and totalMax, ensuring that it will be at its absolute bounds for this mesh even among many primitives
                totalMin = Vector3.Min(totalMin, data.positions[i]);
                totalMax = Vector3.Max(totalMax, data.positions[i]);
            }

            for(int i = 0; i < data.positions.Count; i++)
            {
                RenderBuffer.MasterBuffers.AddPositionToBuffer(data.positions[i]);
                VertexAttributes vertex = new VertexAttributes {
                    Normal = data.normals[i],
                    TexCoords0 = data.uv0.Count != 0 ? data.uv0[i] : Vector2.Zero,
                    TexCoords1 = data.uv1.Count != 0 ? data.uv1[i] : Vector2.Zero
                };
                RenderBuffer.MasterBuffers.AddVertexToBuffer(vertex);
            }

            for(int i = 0; i < data.indices.Count; i++)
            {
                RenderBuffer.MasterBuffers.AddIndexToBuffer(data.indices[i]);
            }

            PrimitiveRecord primRecord = new PrimitiveRecord {
                IndexStart = (uint)firstIndex,
                IndexCount = (uint)data.indices.Count,
                VertexStart = firstVertex,
                VertexCount = data.positions.Count, /// hopefully this is the accurate vertex count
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
    
    

    public static void ParseGLB(RenderBuffer RenderBuffer, string glbPath, bool isLevel)
    {
        if (!File.Exists(glbPath)) return;
        
        ModelRoot root = ModelRoot.Load(glbPath);

        int currentAlloc = (isLevel) ? Se3DAlloc.LevelModelAlloc : Se3DAlloc.TransientModelAlloc;    
        
        /// checks allocations, exits and throws exceptions if it finds any
        AssetParsingHelpers.CheckAllocations(glbPath, root, currentAlloc);

        //// THIS SETS THE STRUCT INDEX TO the associated counters from asset manager so it can carry across parsing and line up.
        /// For example, if it needs to parse level dynamic/static separately the counter index carries over
        int fixedStructIndex = (isLevel) ? AssetManager.LevelAssetCounter : AssetManager.TransientAssetCounter;
        int fixedInstStructIndex = (isLevel) ? InstancedEntityManager.LevelInstEntityAmount : InstancedEntityManager.TransientInstEntityAmount;

        int fixedAssetIndex = AssetManager.LevelAssetCounter + AssetManager.TransientAssetCounter;

        var groupedMeshes = root.LogicalNodes 
            .Where(node => node.Mesh != null) 
            .GroupBy(node => node.Mesh);

        var distinctGroups = groupedMeshes.Where(group => group.Count() == 1);
        var instancedGroups = groupedMeshes.Where(group => group.Count() > 1);

        foreach(var group in distinctGroups)
        {
            Node firstNode = group.First();
            if (firstNode.Mesh == null) return;

            (AssetProperties props, string assetName) = AssetParsingHelpers.SetupNode(firstNode);
            /// PARSES IT
            (MeshRecord meshRecord, int[] chosenMats, Vector3 min, Vector3 max) = ParseMesh(RenderBuffer, firstNode.Mesh);  

            if(isLevel) AssetParsingHelpers.SetupLevelAsset(firstNode.WorldMatrix, props.mobility, fixedStructIndex, fixedAssetIndex);

            AssetParsingHelpers.OffloadAssetInfo(in meshRecord, assetName, fixedAssetIndex, props, isLevel);
            /// stores its bounds: BaseCenter, and BaseSize by passing in the min and max
            AssetParsingHelpers.AddAssetBounds(fixedAssetIndex, min, max);

            fixedStructIndex++; 
            fixedAssetIndex++;
        }

        //// INSTANCED ASSETS
        foreach(var group in instancedGroups)
        {
            Node firstNode = group.First();
            if (firstNode.Mesh == null) return;

            List<Matrix4x4> instanceMatrices = new List<Matrix4x4>();
            //// Only parses the first node in the group since theyd likely all be the same via my logic of instances
            (AssetProperties props, string assetName) = AssetParsingHelpers.SetupNode(firstNode);

            /// PARSES IT
            (MeshRecord meshRecord, int[] chosenMats, Vector3 min, Vector3 max) = ParseMesh(RenderBuffer, firstNode.Mesh);  

            /// grabs each node's matrices, TRANSPOSES THEM HERE, and adds them to the temporary list
            foreach(Node node in group)
            {
                instanceMatrices.Add(node.WorldMatrix);
            }
            /// ASSET MANAGER: Adds it whether it is level or transient.
            if(isLevel) AssetParsingHelpers.SetupInstLevelAsset(fixedAssetIndex, instanceMatrices.ToArray(), fixedInstStructIndex);

            AssetParsingHelpers.OffloadAssetInfo(in meshRecord, assetName, fixedAssetIndex, props, isLevel);
            /// stores its bounds: BaseCenter, and BaseSize by passing in the max and min
            AssetParsingHelpers.AddAssetBounds(fixedAssetIndex, min, max);
            
            fixedInstStructIndex++; 
            fixedAssetIndex++;
        }
    } 
    
}


