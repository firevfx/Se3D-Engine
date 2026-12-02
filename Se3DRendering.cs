using Silk.NET.OpenGL;
using System.Numerics;
using System;

public class Se3DRenderer
{
    private RenderBuffer renderBuffer;
    private ShaderManager shaderManager;

    private ShaderUniforms uniforms;
    public Se3DRenderer(RenderBuffer _renderBuffer, ShaderUniforms _uniforms, ShaderManager _shaderManager)
    {
        renderBuffer = _renderBuffer;
        shaderManager = _shaderManager;
        uniforms = _uniforms;
    }
    public void Render(RenderBuffer renderBuffer)
    {
        RenderModelPools();
        //RenderInstancedModelPools();
    }
     
    public void RenderModelPools()
    {
        ///!!!!!
        //// Creates the optimized regular MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DPoolComponent<int> lvlStcActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.LvlStcModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> lvlDynActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.LvlDynModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traStcActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.TraStcModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traDynActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.TraDynModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<MeshRecord> MeshRecords = new Se3DPoolComponent<MeshRecord>(AssetManager.MeshRecords);

        int lvlStcCutoff = Math.Min(ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff, lvlStcActiveInd.Length);
        for(int i = 0; i < lvlStcCutoff; i++)
        {
            int index = lvlStcActiveInd[i];
            ref readonly var stcLvlStruct = ref ModelEntityManager.GetLevelModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[stcLvlStruct.AssetIndex];
            var transformMatrix = stcLvlStruct.transformMatrix;
            Se3DDrawModel(assetHandle, in stcLvlStruct.transformMatrix);
        }

        int traStcCutoff = Math.Min(ModelEntityManager.TraStcModelPool.Pool.ActiveCountCutoff, traStcActiveInd.Length);
        for(int i = 0; i < traStcCutoff; i++)
        {
            int index = traStcActiveInd[i];
            ref readonly var stcTraStruct = ref ModelEntityManager.GetTransientModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[stcTraStruct.AssetIndex];
            var transformMatrix = stcTraStruct.transformMatrix;
            Se3DDrawModel(assetHandle, in stcTraStruct.transformMatrix);
        }

        int lvlDynCutoff = Math.Min(ModelEntityManager.LvlDynModelPool.Pool.ActiveCountCutoff, lvlDynActiveInd.Length);
        for(int i = 0; i < lvlDynCutoff; i++)
        {
            int index = lvlDynActiveInd[i];
            ref readonly var dynLvlStruct = ref ModelEntityManager.GetLevelModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[dynLvlStruct.AssetIndex];
            var transformMatrix = dynLvlStruct.transformMatrix;
            Se3DDrawModel(assetHandle, in dynLvlStruct.transformMatrix);
        }

        int traDynCutoff = Math.Min(ModelEntityManager.TraDynModelPool.Pool.ActiveCountCutoff, traDynActiveInd.Length);
        for(int i = 0; i < traDynCutoff; i++)
        {
            int index = traDynActiveInd[i];
            ref readonly var dynTraStruct = ref ModelEntityManager.GetTransientModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[dynTraStruct.AssetIndex];
            var transformMatrix = dynTraStruct.transformMatrix;
            Se3DDrawModel(assetHandle, in dynTraStruct.transformMatrix);
        }
    }

    public void RenderInstancedModelPools(RenderBuffer renderBuffer)
    {
        ///!!!!!
        //// Creates the optimized regular INSTANCED MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DPoolComponent<LevelEntity<InstancedModelEntity>> levelInstModels = new Se3DPoolComponent<LevelEntity<InstancedModelEntity>>(InstancedEntityManager.LevelInstModels); 
        Se3DPoolComponent<TransientEntity<InstancedModelEntity>> transientInstModels = new Se3DPoolComponent<TransientEntity<InstancedModelEntity>>(InstancedEntityManager.TransientInstModels);
        Se3DPoolComponent<int> lvlStcInstActiveInd = new Se3DPoolComponent<int>(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traStcInstActiveInd = new Se3DPoolComponent<int>(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<MeshRecord> MeshRecords = new Se3DPoolComponent<MeshRecord>(AssetManager.MeshRecords);

        int lvlStcInstCutoff = Math.Min(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveCountCutoff, lvlStcInstActiveInd.Length);
        for(int i = 0; i < lvlStcInstCutoff; i++)
        {
            int index = lvlStcInstActiveInd[i];
            ref readonly var stcLvlInstStruct = ref InstancedEntityManager.GetInstLevelModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[stcLvlInstStruct.AssetIndex];
            var transformMatrices = stcLvlInstStruct.transformMatrices;
            Se3DDrawModelInstanced(assetHandle, transformMatrices, transformMatrices.Length);
        }

        int traStcInstCutoff = Math.Min(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveCountCutoff, traStcInstActiveInd.Length);
        for (int i = 0; i < traStcInstCutoff; i++)
        {
            int index = traStcInstActiveInd[i];
            ref readonly var traStcInstStruct = ref InstancedEntityManager.GetInstTransientModelEntity(index);
            ref readonly MeshRecord assetHandle = ref MeshRecords[traStcInstStruct.AssetIndex];
            int instCount = traStcInstStruct.Count;
            var transformMatrices = traStcInstStruct.transformMatrices;
            Se3DDrawModelInstanced(assetHandle, transformMatrices, instCount);
        }


    }

    public unsafe void Se3DDrawModel(MeshRecord mesh, in Matrix4x4 transformMatrix)
    {
        var gl = renderBuffer.gl;
        Se3DPoolComponent<PrimitiveRecord> primRecords = new Se3DPoolComponent<PrimitiveRecord>(AssetManager.PrimitiveRecords);
        gl.BindVertexArray(renderBuffer.vao);
        SilkShader shader = shaderManager.RenderShader;
        shader.Use();
        for(int i = mesh.PrimitiveStart; i < mesh.PrimitiveStart + mesh.PrimitiveCount; i++)
        {
            uniforms.SetUniform(shader.shaderProgramHandle, "model", in transformMatrix);
            var record = primRecords[i];
            SetTexturesActive(record);
            uniforms.SetUniform(shader.shaderProgramHandle, "fTexture", 0);
            Console.WriteLine($"VAO={renderBuffer.vao} | IdxStart={record.IndexStart} IdxCount={record.IndexCount} VtxStart={record.VertexStart}"); 
            gl.GetInteger(GetPName.ElementArrayBufferBinding, out int boundEbo);
            gl.GetBufferParameter(BufferTargetARB.ElementArrayBuffer, BufferPNameARB.BufferSize, out int eboBytes);
            gl.GetBufferParameter(BufferTargetARB.ArrayBuffer, BufferPNameARB.BufferSize, out int vboBytes);
            Console.WriteLine($"BoundEBO={boundEbo}, EBOBytes={eboBytes} (need {(record.IndexStart + record.IndexCount) * 4}), VBOBytes={vboBytes}");
            gl.DrawElementsBaseVertex(
                PrimitiveType.Triangles, 
                record.IndexCount, 
                DrawElementsType.UnsignedInt, 
                (void*)(record.IndexStart * sizeof(uint)),
                record.VertexStart
            );
        }
    }

    public void Se3DDrawModelInstanced(MeshRecord model, Matrix4x4[] transformMatrices, int count)
    {
        
    }

    public void SetTexturesActive(PrimitiveRecord record)
    {
        var gl = renderBuffer.gl;
        int materialInd = record.MaterialIndex;
        ref var materialEnt = ref MaterialManager.GetMaterialEntity(materialInd);
        int albedoSlot = materialEnt.Albedo;
        uint textureID = MaterialManager.GetTextureID(albedoSlot);
        gl.ActiveTexture(TextureUnit.Texture0);
        gl.BindTexture(TextureTarget.Texture2D, textureID);
    }
}

