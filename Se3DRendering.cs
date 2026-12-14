using Silk.NET.OpenGL;
using System.Numerics;
using System;

public class Se3DRenderer
{
    private RenderBuffer RenderBuffer;
    private ShaderManager ShaderManager;

    private ShaderUniforms Uniforms;
    public Se3DRenderer(RenderBuffer renderBuffer, ShaderUniforms uniforms, ShaderManager shaderManager)
    {
        RenderBuffer = renderBuffer;
        ShaderManager = shaderManager;
        Uniforms = uniforms;
    }
    public void Render()
    {
        RenderModelPools();
        RenderInstancedModelPools();
    }
     
    public void RenderModelPools()
    {
        ///!!!!!
        //// Creates the optimized regular MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DArray<int> lvlStcActiveInd = new Se3DArray<int>(ModelEntityManager.LvlStcModelPool.Pool.ActiveIndices);
        Se3DArray<int> lvlDynActiveInd = new Se3DArray<int>(ModelEntityManager.LvlDynModelPool.Pool.ActiveIndices);
        Se3DArray<int> traStcActiveInd = new Se3DArray<int>(ModelEntityManager.TraStcModelPool.Pool.ActiveIndices);
        Se3DArray<int> traDynActiveInd = new Se3DArray<int>(ModelEntityManager.TraDynModelPool.Pool.ActiveIndices);
        Se3DArray<MeshRecord> MeshRecords = new Se3DArray<MeshRecord>(AssetManager.MeshRecords);

        int lvlStcCutoff = Math.Min(ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff, lvlStcActiveInd.Length);
        for(int i = 0; i < lvlStcCutoff; i++)
        {
            int index = lvlStcActiveInd[i];
            ref readonly var stcLvlStruct = ref ModelEntityManager.GetLevelModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[stcLvlStruct.AssetIndex];
            ref var matrix = ref ModelEntityManager.GetLevelModelMatrix(index);
            if(assetHandle.HasLightmapUV)
            {
                Se3DDrawModelWithLightmap(in assetHandle, in matrix);
            }
            else
            {
                Se3DDrawModel(in assetHandle, in matrix);
            }
            
        }

        int traStcCutoff = Math.Min(ModelEntityManager.TraStcModelPool.Pool.ActiveCountCutoff, traStcActiveInd.Length);
        for(int i = 0; i < traStcCutoff; i++)
        {
            int index = traStcActiveInd[i];
            ref readonly var stcTraStruct = ref ModelEntityManager.GetTransientModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[stcTraStruct.AssetIndex];
            ref var matrix = ref ModelEntityManager.GetTransientModelMatrix(index);
            Se3DDrawModel(in assetHandle, in matrix);
        }

        int lvlDynCutoff = Math.Min(ModelEntityManager.LvlDynModelPool.Pool.ActiveCountCutoff, lvlDynActiveInd.Length);
        for(int i = 0; i < lvlDynCutoff; i++)
        {
            int index = lvlDynActiveInd[i];
            ref readonly var dynLvlStruct = ref ModelEntityManager.GetLevelModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[dynLvlStruct.AssetIndex];
            ref var matrix = ref ModelEntityManager.GetLevelModelMatrix(index);
            Se3DDrawModel(in assetHandle, in matrix);
        }

        int traDynCutoff = Math.Min(ModelEntityManager.TraDynModelPool.Pool.ActiveCountCutoff, traDynActiveInd.Length);
        for(int i = 0; i < traDynCutoff; i++)
        {
            int index = traDynActiveInd[i];
            ref readonly var dynTraStruct = ref ModelEntityManager.GetTransientModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[dynTraStruct.AssetIndex];
            ref var matrix = ref ModelEntityManager.GetTransientModelMatrix(index);
            Se3DDrawModel(in assetHandle, in matrix);
        }
    }

    public void RenderInstancedModelPools()
    {
        ///!!!!!
        //// Creates the optimized regular INSTANCED MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DArray<int> lvlStcInstActiveInd = new Se3DArray<int>(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveIndices);
        Se3DArray<int> traStcInstActiveInd = new Se3DArray<int>(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveIndices);
        Se3DArray<MeshRecord> MeshRecords = new Se3DArray<MeshRecord>(AssetManager.MeshRecords);

        int lvlStcInstCutoff = Math.Min(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveCountCutoff, lvlStcInstActiveInd.Length);
        for(int i = 0; i < lvlStcInstCutoff; i++)
        {
            int index = lvlStcInstActiveInd[i];
            ref readonly var stcLvlInstStruct = ref InstancedEntityManager.GetInstLevelModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[stcLvlInstStruct.AssetIndex];
            var firstMatrix = (uint)stcLvlInstStruct.MatrixStartIndex;
            var endMatrix = (uint)stcLvlInstStruct.MatrixEndIndex;
            var count = endMatrix - firstMatrix;
            Se3DDrawModelInstanced(in assetHandle, firstMatrix, count);
        }

        int traStcInstCutoff = Math.Min(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveCountCutoff, traStcInstActiveInd.Length);
        for (int i = 0; i < traStcInstCutoff; i++)
        {
            int index = traStcInstActiveInd[i];
            ref readonly var traStcInstStruct = ref InstancedEntityManager.GetInstTransientModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[traStcInstStruct.AssetIndex];
            var firstMatrix = (uint)traStcInstStruct.MatrixStartIndex;
            var endMatrix = (uint)traStcInstStruct.MatrixEndIndex;
            var count = endMatrix - firstMatrix;
            Se3DDrawModelInstanced(in assetHandle, firstMatrix, count);
        }


    }

    public void Se3DDrawModel(in MeshRecord mesh, in Matrix4x4 transformMatrix)
    {
        Vector3 lightPos = new Vector3(4.1f, 5.9f, -1.0f);
        var gl = RenderBuffer.gl;
        Se3DArray<PrimitiveRecord> primRecords = new Se3DArray<PrimitiveRecord>(AssetManager.PrimitiveRecords);
        gl.BindVertexArray(RenderBuffer.vao);

        var shader = ShaderManager.RenderShader;
        shader.Use();

        // sets lightPos for blinn phong here for now
        Uniforms.SetUniform(shader.shaderProgramHandle, "lightPos", lightPos);

        for(int i = mesh.PrimitiveStart; i < mesh.PrimitiveStart + mesh.PrimitiveCount; i++)
        {
            Uniforms.SetUniform(shader.shaderProgramHandle, "model", in transformMatrix);
            var record = primRecords[i];
            SetTexturesActive(in record);
            Uniforms.SetUniform(shader.shaderProgramHandle, "baseTexture", 0);
            //gl.GetInteger(GetPName.ElementArrayBufferBinding, out int boundEbo);
            //gl.GetBufferParameter(BufferTargetARB.ElementArrayBuffer, BufferPNameARB.BufferSize, out int eboBytes);
            //gl.GetBufferParameter(BufferTargetARB.ArrayBuffer, BufferPNameARB.BufferSize, out int vboBytes);
            //Console.WriteLine($"BoundEBO={boundEbo}, EBOBytes={eboBytes} (need {(record.IndexStart + record.IndexCount) * 4}), VBOBytes={vboBytes}");
            Se3DDrawVertexElements(gl, in record);
        }
    }

    public void Se3DDrawModelWithLightmap(in MeshRecord mesh, in Matrix4x4 transformMatrix)
    {
        var gl = RenderBuffer.gl;
        Se3DArray<PrimitiveRecord> primRecords = new Se3DArray<PrimitiveRecord>(AssetManager.PrimitiveRecords);
        gl.BindVertexArray(RenderBuffer.vao);

        var shader = ShaderManager.LightmapShader;
        shader.Use();

        for(int i = mesh.PrimitiveStart; i < mesh.PrimitiveStart + mesh.PrimitiveCount; i++)
        {
            Uniforms.SetUniform(shader.shaderProgramHandle, "model", in transformMatrix);
            var record = primRecords[i];
            SetTexturesActive(in record);
            Uniforms.SetUniform(shader.shaderProgramHandle, "baseTexture", 0);
            Uniforms.SetUniform(shader.shaderProgramHandle, "lightmapTexture", 4); /// hardcode 4 for now, change this later
            Se3DDrawVertexElements(gl, in record);
        }
    }

    public void Se3DDrawModelInstanced(in MeshRecord mesh, uint firstMatrix, uint count)
    {
        var gl = RenderBuffer.gl;
        Se3DArray<PrimitiveRecord> primRecords = new Se3DArray<PrimitiveRecord>(AssetManager.PrimitiveRecords);
        gl.BindVertexArray(RenderBuffer.instanceVAO);
        SilkShader shader = ShaderManager.RenderInstShader;
        shader.Use();
        for(int i = mesh.PrimitiveStart; i < mesh.PrimitiveStart + mesh.PrimitiveCount; i++)
        {
            var record = primRecords[i];
            SetTexturesActive(in record);
            Uniforms.SetUniform(shader.shaderProgramHandle, "baseTexture", 0);
            //gl.GetInteger(GetPName.ElementArrayBufferBinding, out int boundEbo);
            //gl.GetBufferParameter(BufferTargetARB.ElementArrayBuffer, BufferPNameARB.BufferSize, out int eboBytes);
            //gl.GetBufferParameter(BufferTargetARB.ArrayBuffer, BufferPNameARB.BufferSize, out int vboBytes);
            //Console.WriteLine($"BoundEBO={boundEbo}, EBOBytes={eboBytes} (need {(record.IndexStart + record.IndexCount) * 4}), VBOBytes={vboBytes}");
            Se3DDrawInstancedElements(gl, in record, count, firstMatrix);
        }
    }

    public void SetTexturesActive(in PrimitiveRecord record)
    {
        var gl = RenderBuffer.gl;
        int materialInd = record.MaterialIndex;
        ref var materialEnt = ref MaterialManager.GetMaterialEntity(materialInd);
        int albedoSlot = materialEnt.Albedo;
        uint textureID = MaterialManager.GetTextureID(albedoSlot);
        gl.ActiveTexture(TextureUnit.Texture0);
        gl.BindTexture(TextureTarget.Texture2D, textureID);
    }

    public unsafe void Se3DDrawVertexElements(GL gl, in PrimitiveRecord record)
    {
        gl.DrawElementsBaseVertex(
            PrimitiveType.Triangles, 
            record.IndexCount, 
            DrawElementsType.UnsignedInt, 
            (void*)(record.IndexStart * sizeof(uint)),
            record.VertexStart
        );
    }

    public unsafe void Se3DDrawInstancedElements(GL gl, in PrimitiveRecord record, uint instCount, uint firstInstance)
    {
        gl.DrawElementsInstancedBaseVertexBaseInstance(
            PrimitiveType.Triangles,
            record.IndexCount,
            DrawElementsType.UnsignedInt,
            (void*)(record.IndexStart * sizeof(uint)),
            instCount,
            record.VertexStart,
            firstInstance
        );
    }
}




