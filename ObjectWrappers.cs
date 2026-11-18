using System.Numerics;
using System;
using static AssetManager;
using Raylib_cs;

public class ObjectWrappers
{
    public struct Se3DObject
    {
        public int structIndex; /// the struct index
        public int AssetIndex; /// actual asset index

        /// BEPU collision shape index
        public int ShapeIndex => GetCollisionShapeIndex();

        public AssetProperties properties;
        public int GenCounter = 0;
        private bool spawned;
        public bool HasSpawned => spawned;
        private bool Collision;
        public bool HasCollision => Collision;
        

        private Matrix4x4 objMatrix => ModelEntityManager.TransientModels[structIndex].Base.transformMatrix;
        private ref ModelEntity entity => ref ModelEntityManager.GetTransientModelEntity(structIndex);


        internal Se3DObject(int structI, int assetInd, ref AssetProperties props)
        {
            structIndex = structI;
            AssetIndex = assetInd;
            properties = props;
            GenCounter = ModelEntityManager.TransientModels[structI].GenerationCounter;
            spawned = true;
        }

        public bool isStale()
        {
            if(!spawned) return true; // If it was never spawned that counts as stale
            return ModelEntityManager.TransientModels[structIndex].GenerationCounter != GenCounter;
        }

        public void HasCollisionShape()
        {
            Collision = true;
        }


        public void Destroy()
        {
            if (isStale()) return;
            if(properties.mobility == EntityMobility.Static)
            {
                ModelEntityManager.TraStcModelPool.RemoveActiveSlot(structIndex);
                ModelEntityManager.TraStcModelPool.AddFreeSlot(structIndex);
            }
            else
            {
                ModelEntityManager.TraDynModelPool.RemoveActiveSlot(structIndex);
                ModelEntityManager.TraDynModelPool.AddFreeSlot(structIndex);
            }
            ModelEntityManager.BumpTransientGeneration(structIndex);
        }

        public unsafe void Unload()
        {
            Raylib_cs.Model model = AssetManager.handles[AssetIndex];
            if (model.Meshes == null) return;

            AssetManager.handles[AssetIndex] = default;

            for (int i = 0; i < model.MeshCount; i++)
            {
                model.Meshes[i].Indices = null;       // make raylib forget the array
                Raylib.UnloadMesh(model.Meshes[i]);   // free the GPU buffers
            }
            Raylib.MemFree(model.Meshes);
            Raylib.MemFree(model.Materials);
            Raylib.MemFree(model.MeshMaterial);

        }

        public unsafe void ChangeMaterial(int materialIndex, int materialSlot)
        {
            if(isStale()) return;
            if (materialIndex < 0 || materialIndex >= MaterialManager.MaterialAlloc) return;
            Raylib_cs.Model model = AssetManager.handles[AssetIndex];
            if (materialSlot < 0 || materialSlot >= model.MaterialCount) return;
            model.Materials[materialSlot] = MaterialManager._mats[materialIndex];
            //AssetManager.assetMatSlots.Transient[masterInd][materialSlot] = materialIndex;
            
        }

        public void SetVelocity(Vector3 vel)
        {
            var world = Se3DPhysics.World;
            int shapeInd = GetCollisionShapeIndex();
            world.SetBodyVelocity(shapeInd, vel);
        }

        public Vector3 GetVelocity()
        {
            int shapeInd = GetCollisionShapeIndex();
            return Se3DPhysics.GetBodyVelocity(shapeInd);
        }

        private int GetCollisionShapeIndex()
        {
            ref var modelEnt = ref ModelEntityManager.GetTransientModelEntity(structIndex);
            return modelEnt.ShapeIndex;
        }



        public Vector3 Position
        {
            get
            {
                if(isStale()) return new Vector3(float.NaN);
                Matrix4x4 matrix = objMatrix;
                return matrix.Translation;
            }

            set
            {
                if (isStale()) return;
                
                if(HasCollision)
                {
                    Vector3 offset = Se3DPhysicsShapes.CalculateBEPUOffset(AssetIndex, this.Scale);
                    Vector3 newPos = value + Vector3.Transform(offset, this.Rotation);
                    Se3DPhysics.ChangeBodyPosition(newPos, this.ShapeIndex);
                }  
                else
                {
                    ref var entity = ref ModelEntityManager.GetTransientModelEntity(structIndex);
                    var m = entity.transformMatrix;
                    m.Translation = value;
                    entity.transformMatrix = m;
                }
                properties.mobility = EntityMobility.Dynamic;
                
                    
            }
            
        }

        public Quaternion Rotation
        {
            get
            {
                if(isStale()) return new Quaternion(float.NaN, float.NaN, float.NaN, float.NaN);
                Matrix4x4 matrix = objMatrix;
                return (Matrix4x4.Decompose(matrix, out _, out Quaternion rot, out _)) ? rot : new Quaternion(float.NaN, float.NaN, float.NaN, float.NaN);
            }

            set
            {
                if (isStale()) return;
                
                if(HasCollision)
                {
                    /// Rotation is already local to itself so pass in value directly
                    Se3DPhysics.ChangeBodyOrientation(value, this.ShapeIndex);
                }
                else
                {
                    ref var entity = ref ModelEntityManager.GetTransientModelEntity(structIndex);
                    Matrix4x4.Decompose(entity.transformMatrix, out Vector3 scale, out Quaternion _, out Vector3 pos);
                    Matrix4x4 m = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateFromQuaternion(value) * Matrix4x4.CreateTranslation(pos);
                    entity.transformMatrix = m;
                }
                
            }
            
        }

        public Vector3 Scale
        {
            get
            {
                if(isStale()) return new Vector3(float.NaN);
                Matrix4x4 matrix = objMatrix;

                return new Vector3(
                    new Vector3(matrix.M11, matrix.M12, matrix.M13).Length(),
                    new Vector3(matrix.M21, matrix.M22, matrix.M23).Length(),
                    new Vector3(matrix.M31, matrix.M32, matrix.M33).Length()
                );
            }

            set
            {
                if (isStale()) return;
                ref var entity = ref ModelEntityManager.GetTransientEntity(structIndex);
                Matrix4x4.Decompose(entity.Base.transformMatrix, out Vector3 _, out Quaternion rot, out Vector3 pos);
                Matrix4x4 m = Matrix4x4.CreateScale(value) * Matrix4x4.CreateFromQuaternion(rot) * Matrix4x4.CreateTranslation(pos);
                entity.Base.transformMatrix = m;
            }
            
        }


    }

    public static class Se3DPool
    {
        private static Se3DObject Assign(Vector3 pos, Quaternion rot, Vector3 scale, ref AssetProperties props, int assetInd)
        {
            Raylib_cs.Model model = AssetManager.handles[assetInd];
            if (model.MeshCount == 0)
                throw new InvalidOperationException(
                    $"Cannot spawn '{AssetManager.assetNames[assetInd]}': the asset is unloaded.");
            Matrix4x4 matrix = Conversions.ConvertToMatrix(pos, rot, scale);
            int freeStructSlot;
            if(props.mobility == EntityMobility.Static)
            {
                freeStructSlot = ModelEntityManager.AssignStcTransientModel(matrix, assetInd);
            }
            else
            {
                freeStructSlot = ModelEntityManager.AssignDynTransientModel(matrix, assetInd);
            }
            Se3DObject obj = new Se3DObject(freeStructSlot, assetInd, ref props); /// stores the STRUCT index
            return obj;
        }

        public static Se3DObject Spawn(string assetName, Vector3 pos, Quaternion rot, Vector3 scale, int materialIndex = -1, int materialSlot = 0)
        {
            int assetInd = AssetManager.masterAssetQuery[assetName];
            AssetProperties props = AssetManager.assetProps[assetInd];
            Se3DObject spawnObj = Assign(pos, rot, scale, ref props, assetInd);
            if (materialIndex >= 0) spawnObj.ChangeMaterial(materialIndex, materialSlot);
            return spawnObj;
        }

        public static Se3DObject Spawn(Se3DObject oldObj, Vector3 pos, Quaternion rot, Vector3 scale, int materialIndex = -1, int materialSlot = 0)
        {
            if(!oldObj.HasSpawned)
                throw new InvalidOperationException("Cannot respawn a handle that was never spawned.");
                
            int oldAssetInd = oldObj.AssetIndex;
            Se3DObject obj = oldObj;
            Assign(pos, rot, scale, ref obj.properties, oldAssetInd);
            if (materialIndex >= 0) obj.ChangeMaterial(materialIndex, materialSlot);
            return obj;
        }

    }
}
