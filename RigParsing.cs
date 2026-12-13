
using System.Numerics;
public class RigParsing
{
    public (MeshRecord, int[], Vector3, Vector3) ParseSkinnedMesh(RenderBuffer RenderBuffer, SharpGLTF.Schema2.Mesh glbMesh)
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
            
            if(meshJointsAccessor == null || meshWeightsAccessor == null)
                throw new Exception("Missing crucial joints and weights data");

            IList<Vector3> positions = meshPosAccessor.AsVector3Array();
            var indices = primitive.GetIndices();

            IList<Vector2> uv0 = null;
            if (meshUV0Accessor != null) uv0 = meshUV0Accessor.AsVector2Array();

            IList<Vector2> uv1 = null;
            if (meshUV1Accessor != null) uv1 = meshUV1Accessor.AsVector2Array();

            IList<Vector3> normals = meshNormalAccessor.AsVector3Array();

            IList<Vector4> joints = meshJointsAccessor.AsVector4Array();
            IList<Vector4> weights = meshWeightsAccessor.AsVector4Array();

            int vertexCount = positions.Count;

            int freeMatSlot = MaterialParsing.ParseAndSetupMaterial(primitive, RenderBuffer); // PARSES the material for this primitive

            for(int i = 0; i < positions.Count; i++)
            {
                /// edits the totalMin and totalMax, ensuring that it will be at its absolute bounds for this mesh even among many primitives
                totalMin = Vector3.Min(totalMin, positions[i]);
                totalMax = Vector3.Max(totalMax, positions[i]);
            }

            for(int i = 0; i < indices.Count; i++)
            {
                RenderBuffer.MasterBuffers.AddIndexToBuffer(indices[i]);
            }

            for(int i = 0; i < vertexCount; i++)
            {
                VertexAttributes vertexAttrib = new VertexAttributes {
                    Normal = normals[i],
                    TexCoords0 = uv0 != null ? uv0[i] : Vector2.Zero,
                    TexCoords1 = uv1 != null ? uv1[i] : Vector2.Zero
                };
                SkinnedVertex skinnedVertex = new SkinnedVertex
                {
                    Attributes = vertexAttrib,
                    BoneIndex0 = (ushort)joints[i].X, BoneIndex1 = (ushort)joints[i].Y, BoneIndex2 = (ushort)joints[i].Z, BoneIndex3 = (ushort)joints[i].W,
                    BoneWeight0 = (ushort)weights[i].X, BoneWeight1 = (ushort)weights[i].Y, BoneWeight2 = (ushort)weights[i].Z, BoneWeight3 = (ushort)weights[i].W
                };
                RenderBuffer.MasterBuffers.AddPositionToBuffer(positions[i]);
                RenderBuffer.MasterBuffers.AddSkinnedVertexToBuffer(skinnedVertex);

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
}