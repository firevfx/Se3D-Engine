
using System.Numerics;
using BepuPhysics.Constraints;
using SharpGLTF.Schema2;

public class RigParsing
{   

    ///  rigs will be level assets only so put it only part of that pool
    public static (MeshRecord, int[], Vector3, Vector3) ParseSkinnedMesh(RenderBuffer RenderBuffer, SharpGLTF.Schema2.Mesh glbMesh)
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

            AssetParsingData data = AssetParsingHelpers.GetAssetAccessorData(primitive); // grabs the base accessor data
            RigParsingData rigData = AssetParsingHelpers.GetAssetRigData(primitive); /// grabs the accessors for joints and weights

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
                RenderBuffer.MasterBuffers.AddSkinnedPositionToBuffer(data.positions[i]);
                VertexAttributes vertex = new VertexAttributes {
                    Normal = data.normals[i],
                    TexCoords0 = data.uv0.Count != 0 ? data.uv0[i] : Vector2.Zero,
                    TexCoords1 = data.uv1.Count != 0 ? data.uv1[i] : Vector2.Zero
                };
                SkinnedVertex skinnedVertex = new SkinnedVertex
                {
                    Attributes = vertex,
                    BoneIndex0 = (ushort)rigData.joints[i].X, BoneIndex1 = (ushort)rigData.joints[i].Y, BoneIndex2 = (ushort)rigData.joints[i].Z, BoneIndex3 = (ushort)rigData.joints[i].W,
                    BoneWeight0 = (ushort)rigData.weights[i].X, BoneWeight1 = (ushort)rigData.weights[i].Y, BoneWeight2 = (ushort)rigData.weights[i].Z, BoneWeight3 = (ushort)rigData.weights[i].W
                };
                RenderBuffer.MasterBuffers.AddSkinnedVertexToBuffer(skinnedVertex);
            }

            for(int i = 0; i < data.indices.Count; i++)
            {
                RenderBuffer.MasterBuffers.AddSkinnedIndexToBuffer(data.indices[i]);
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
    public static void ParseRigGLB(RenderBuffer RenderBuffer, string glbPath)
    {
        if (!File.Exists(glbPath)) return;
        
        ModelRoot root = ModelRoot.Load(glbPath);

        int currentAlloc = Se3DAlloc.LevelModelAlloc;
        
        /// checks allocations, exits and throws exceptions if it finds any
        AssetParsingHelpers.CheckAllocations(glbPath, root, currentAlloc);

        //// THIS SETS THE STRUCT INDEX TO the associated counters from asset manager so it can carry across parsing and line up.
        /// For example, if it needs to parse level dynamic/static separately the counter index carries over
        int fixedStructIndex = AssetManager.LevelAssetCounter;
        int fixedAssetIndex = AssetManager.LevelAssetCounter + AssetManager.TransientAssetCounter;
        
        var groupedMeshes = root.LogicalNodes 
            .Where(node => node.Mesh != null) 
            .GroupBy(node => node.Mesh);

        var groups = groupedMeshes.Where(group => group.Count() == 1);

        int meshStart = AssetManager.LevelAssetCounter + AssetManager.TransientAssetCounter; /// should be snapshot of the starting point, rather than change with the loop
        int meshCount = groups.Count();

        foreach(var group in groups)
        {   
            Node firstNode = group.First();
            if (firstNode.Mesh == null) return;
            (AssetProperties props, string assetName) = AssetParsingHelpers.SetupNode(firstNode);
            /// PARSES IT
            (MeshRecord meshRecord, int[] chosenMats, Vector3 min, Vector3 max) = ParseSkinnedMesh(RenderBuffer, firstNode.Mesh);  

            AssetParsingHelpers.OffloadAssetInfo(in meshRecord, assetName, fixedAssetIndex, props, true); /// it is a level asset so it is true
            /// stores its bounds: BaseCenter, and BaseSize by passing in the min and max
            AssetParsingHelpers.AddAssetBounds(fixedAssetIndex, min, max);

            fixedAssetIndex++;
            /// Not incrfementing fixedStructIndex because it is one rig per file, and animated entity assumes it is its whole so each file needs only one slot
        }
        //Matrix4x4 m = Conversions.ConvertToMatrix()
        // for now this will spawn at the center just for testing, so 0,0,0;
        AssetParsingHelpers.SetupAnimatedLevelAsset(Matrix4x4.Identity, fixedStructIndex, meshStart, meshCount);
    }


}