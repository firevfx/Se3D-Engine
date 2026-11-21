using Silk.NET.OpenGL;
using System.Numerics;
using System;

public class Se3DRenderer
{
    private RenderBuffer renderBuffer;
    public Se3DRenderer(RenderBuffer _renderBuffer)
    {
        renderBuffer = _renderBuffer;
    }
    public void Render(RenderBuffer renderBuffer)
    {
        RenderModelPools();
        RenderInstancedModelPools();
    }
     
    public void RenderModelPools()
    {
        ///!!!!!
        //// Creates the optimized regular MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DPoolComponent<int> lvlStcActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.LvlStcModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> lvlDynActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.LvlDynModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traStcActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.TraStcModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traDynActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.TraDynModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<Raylib_cs.Model> Handles = new Se3DPoolComponent<Raylib_cs.Model>(AssetManager.handles);
        Se3DPoolComponent<LevelEntity<ModelEntity>> levelModels = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels); 
        Se3DPoolComponent<TransientEntity<ModelEntity>> transientModels = new Se3DPoolComponent<TransientEntity<ModelEntity>>(ModelEntityManager.TransientModels); 

        int lvlStcCutoff = Math.Min(ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff, lvlStcActiveInd.Length);
        for(int i = 0; i < lvlStcCutoff; i++)
        {
            int index = lvlStcActiveInd[i];
            ref readonly var stcLvlStruct = ref ModelEntityManager.GetLevelModelEntity(index);
            ref readonly Raylib_cs.Model assetHandle = ref Handles[stcLvlStruct.AssetIndex];
            Se3DDrawModel(renderBuffer.gl, assetHandle, stcLvlStruct.transformMatrix);
        }

        int lvlDynCutoff = Math.Min(ModelEntityManager.LvlDynModelPool.Pool.ActiveCountCutoff, lvlDynActiveInd.Length);
        for(int i = 0; i < lvlDynCutoff; i++)
        {
            int index = lvlDynActiveInd[i];
            ref readonly var dynLvlStruct = ref ModelEntityManager.GetLevelModelEntity(index);
            ref readonly Raylib_cs.Model assetHandle = ref Handles[dynLvlStruct.AssetIndex];
            Se3DDrawModel(renderBuffer.gl, assetHandle, dynLvlStruct.transformMatrix);
        }

        int traStcCutoff = Math.Min(ModelEntityManager.TraStcModelPool.Pool.ActiveCountCutoff, traStcActiveInd.Length);
        for(int i = 0; i < traStcCutoff; i++)
        {
            int index = traStcActiveInd[i];
            ref readonly var stcTraStruct = ref ModelEntityManager.GetTransientModelEntity(index);
            ref readonly Raylib_cs.Model assetHandle = ref Handles[stcTraStruct.AssetIndex];
            Se3DDrawModel(renderBuffer.gl, assetHandle, stcTraStruct.transformMatrix);
        }

        int traDynCutoff = Math.Min(ModelEntityManager.TraDynModelPool.Pool.ActiveCountCutoff, traDynActiveInd.Length);
        for(int i = 0; i < traDynCutoff; i++)
        {
            int index = traDynActiveInd[i];
            ref readonly var dynTraStruct = ref ModelEntityManager.GetTransientModelEntity(index);
            ref readonly Raylib_cs.Model assetHandle = ref Handles[dynTraStruct.AssetIndex];
            Se3DDrawModel(renderBuffer.gl, assetHandle, dynTraStruct.transformMatrix);
        }
    }

    public void RenderInstancedModelPools(RenderBuffer renderBuffer)
    {
        ///!!!!!
        //// Creates the optimized regular INSTANCED MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DPoolComponent<Raylib_cs.Model> Handles = new Se3DPoolComponent<Raylib_cs.Model>(AssetManager.handles);
        Se3DPoolComponent<LevelEntity<InstancedModelEntity>> levelInstModels = new Se3DPoolComponent<LevelEntity<InstancedModelEntity>>(InstancedEntityManager.LevelInstModels); 
        Se3DPoolComponent<TransientEntity<InstancedModelEntity>> transientInstModels = new Se3DPoolComponent<TransientEntity<InstancedModelEntity>>(InstancedEntityManager.TransientInstModels);
        Se3DPoolComponent<int> lvlStcInstActiveInd = new Se3DPoolComponent<int>(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traStcInstActiveInd = new Se3DPoolComponent<int>(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveIndices);

        int lvlStcInstCutoff = Math.Min(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveCountCutoff, lvlStcInstActiveInd.Length);
        for(int i = 0; i < lvlStcInstCutoff; i++)
        {
            int index = lvlStcInstActiveInd[i];
            ref readonly var stcLvlInstStruct = ref InstancedEntityManager.GetInstLevelModelEntity(index);
            ref readonly Raylib_cs.Model assetHandle = ref Handles[stcLvlInstStruct.AssetIndex];
            var transformMatrices = stcLvlInstStruct.transformMatrices;
            Se3DDrawModelInstanced(renderBuffer.gl, assetHandle, transformMatrices, transformMatrices.Length);
        }

        int traStcInstCutoff = Math.Min(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveCountCutoff, traStcInstActiveInd.Length);
        for (int i = 0; i < traStcInstCutoff; i++)
        {
            int index = traStcInstActiveInd[i];
            ref readonly var traStcInstStruct = ref InstancedEntityManager.GetInstTransientModelEntity(index);
            ref readonly Raylib_cs.Model assetHandle = ref Handles[traStcInstStruct.AssetIndex];
            int instCount = traStcInstStruct.Count;
            var transformMatrices = traStcInstStruct.transformMatrices;
            Se3DDrawModelInstanced(renderBuffer.gl, assetHandle, transformMatrices, instCount);
        }


    }

    public unsafe void Se3DDrawModel(GL gl, Raylib_cs.Model model, Matrix4x4 transformMatrix)
    {
        Matrix4x4 transposedMatrix = Matrix4x4.Transpose(transformMatrix);
        for(int i = 0; i < model.MeshCount; i++)
        {
            int localMaterialSlot = model.MeshMaterial[i];
            Raylib.DrawMesh(
                model.Meshes[i],
                model.Materials[localMaterialSlot],
                transposedMatrix
            );
        }
    }

    public unsafe void Se3DDrawModelInstanced(GL gl, Raylib_cs.Model model, Matrix4x4[] transformMatrices, int count)
    {
        //// NOTE: Matrices were transposed beforehand when the instances were set up in the parsing,
        /// so no transposing is needed here.
        for(int i = 0; i < model.MeshCount; i++)
        {
            int localMaterialSlot = model.MeshMaterial[i];
            Raylib.DrawMeshInstanced(
                model.Meshes[i], // mesh
                model.Materials[localMaterialSlot], /// material
                transformMatrices,
                count
            );
        }
    }
}

