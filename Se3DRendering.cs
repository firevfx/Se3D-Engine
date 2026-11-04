using Raylib_cs;
using System.Numerics;
using System;

public static class Se3DRendering
{
     
    public static void RenderModelPools()
    {
        ///!!!!!
        //// Creates the optimized regular MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DPoolComponent<int> lvlStcActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.LvlStcModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> lvlDynActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.LvlDynModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traStcActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.TraStcModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traDynActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.TraDynModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<Raylib_cs.Model> levelHandles = new Se3DPoolComponent<Raylib_cs.Model>(AssetManager.handles.Level);
        Se3DPoolComponent<Raylib_cs.Model> transientHandles = new Se3DPoolComponent<Raylib_cs.Model>(AssetManager.handles.Transient);
        Se3DPoolComponent<LevelEntity<ModelEntity>> levelModels = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels); 
        Se3DPoolComponent<TransientEntity<ModelEntity>> transientModels = new Se3DPoolComponent<TransientEntity<ModelEntity>>(ModelEntityManager.TransientModels); 

        int lvlStcCutoff = Math.Min(ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff, lvlStcActiveInd.Length);
        for(int i = 0; i < lvlStcCutoff; i++)
        {
            int index = lvlStcActiveInd[i];
            ref readonly var stcLvlStruct = ref levelModels[index];
            ref readonly Raylib_cs.Model handle = ref levelHandles[stcLvlStruct.Base.AssetIndex];
            Se3DDrawModel(handle, stcLvlStruct.Base.transformMatrix);
        }

        int lvlDynCutoff = Math.Min(ModelEntityManager.LvlDynModelPool.Pool.ActiveCountCutoff, lvlDynActiveInd.Length);
        for(int i = 0; i < lvlDynCutoff; i++)
        {
            int index = lvlDynActiveInd[i];
            ref readonly var dynLvlStruct = ref levelModels[index];
            ref readonly Raylib_cs.Model handle = ref levelHandles[dynLvlStruct.Base.AssetIndex];
            Se3DDrawModel(handle, dynLvlStruct.Base.transformMatrix);
        }

        int traStcCutoff = Math.Min(ModelEntityManager.TraStcModelPool.Pool.ActiveCountCutoff, traStcActiveInd.Length);
        for(int i = 0; i < traStcCutoff; i++)
        {
            int index = traStcActiveInd[i];
            ref readonly var stcTraStruct = ref transientModels[index];
            ref readonly Raylib_cs.Model handle = ref transientHandles[stcTraStruct.Base.AssetIndex];
            Se3DDrawModel(handle, stcTraStruct.Base.transformMatrix);
        }

        int traDynCutoff = Math.Min(ModelEntityManager.TraDynModelPool.Pool.ActiveCountCutoff, traDynActiveInd.Length);
        for(int i = 0; i < traDynCutoff; i++)
        {
            int index = traDynActiveInd[i];
            ref readonly var dynTraStruct = ref transientModels[index];
            ref readonly Raylib_cs.Model handle = ref transientHandles[dynTraStruct.Base.AssetIndex];
            Se3DDrawModel(handle, dynTraStruct.Base.transformMatrix);
        }
    }

    public static void RenderInstancedModelPools()
    {
        ///!!!!!
        //// Creates the optimized regular INSTANCED MODEL pool arrays, provides no out of bounds check and makes reading it much faster.
        Se3DPoolComponent<Raylib_cs.Model> levelHandles = new Se3DPoolComponent<Raylib_cs.Model>(AssetManager.handles.Level);
        Se3DPoolComponent<Raylib_cs.Model> transientHandles = new Se3DPoolComponent<Raylib_cs.Model>(AssetManager.handles.Transient);
        Se3DPoolComponent<LevelEntity<InstancedModelEntity>> levelInstModels = new Se3DPoolComponent<LevelEntity<InstancedModelEntity>>(InstancedEntityManager.LevelInstModels); 
        Se3DPoolComponent<TransientEntity<InstancedModelEntity>> transientInstModels = new Se3DPoolComponent<TransientEntity<InstancedModelEntity>>(InstancedEntityManager.TransientInstModels);
        Se3DPoolComponent<int> lvlStcInstActiveInd = new Se3DPoolComponent<int>(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<int> traStcInstActiveInd = new Se3DPoolComponent<int>(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveIndices);

        int lvlStcInstCutoff = Math.Min(InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveCountCutoff, lvlStcInstActiveInd.Length);
        for(int i = 0; i < lvlStcInstCutoff; i++)
        {
            int index = lvlStcInstActiveInd[i];
            ref readonly Raylib_cs.Model handle = ref levelHandles[index];
            ref readonly var stcLvlInstStruct = ref levelInstModels[index];
            var transformMatrices = stcLvlInstStruct.Base.transformMatrices;
            Se3DDrawModelInstanced(handle, transformMatrices, transformMatrices.Length);
        }

        int traStcInstCutoff = Math.Min(InstancedEntityManager.TraStcInstModelPool.Pool.ActiveCountCutoff, traStcInstActiveInd.Length);
        for (int i = 0; i < traStcInstCutoff; i++)
        {
            int index = traStcInstActiveInd[i];
            ref readonly Raylib_cs.Model handle = ref transientHandles[index];
            ref readonly var traStcInstStruct = ref transientInstModels[index];
            int instCount = traStcInstStruct.Base.Count;
            var transformMatrices = traStcInstStruct.Base.transformMatrices;
            Se3DDrawModelInstanced(handle, transformMatrices, instCount);
        }


    }

    public static unsafe void Se3DDrawModel(Raylib_cs.Model model, Matrix4x4 transformMatrix)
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

    public static unsafe void Se3DDrawModelInstanced(Raylib_cs.Model model, Matrix4x4[] transformMatrices, int count)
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

