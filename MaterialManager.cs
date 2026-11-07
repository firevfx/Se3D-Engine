using System.Numerics;
using Raylib_cs;


public static class MaterialManager
{
    public static Texture2D levelLightmap;
    public static bool hasLightmapImage;

    public static Shader lightmapShader;
    public static Shader instanceShader;


    public static bool hasLightmapShader;

    public const int MaterialAlloc = 100;

    private static readonly MaterialEntity[] materialEnts = new MaterialEntity[MaterialAlloc];
    public static IReadOnlyList<MaterialEntity> _matEnts = materialEnts;

    private static Raylib_cs.Material[] materials = new Raylib_cs.Material[MaterialAlloc];
    private static Texture2D[] textures = new Texture2D[MaterialAlloc];

    public static IReadOnlyList<Raylib_cs.Material> _mats = materials;
    public static IReadOnlyList<Texture2D> _texs = textures;


    // STRING hash to prevent texture duplication
    private static readonly string[] imageBytesHashed = new string[MaterialAlloc];

    public static void InitializeImageBytes() => imageBytesHashed[0] = "";

    public static int FindTextureByHash(string hash) => Array.IndexOf(imageBytesHashed, hash);
    public static int FindFreeTextureSlot() => Array.IndexOf(imageBytesHashed, null);

    public static int FindExistingMaterial(ref MaterialEntity mat) => Array.IndexOf(materialEnts, mat);
    public static int FindFreeMaterialSlot() => Array.IndexOf(materialEnts, default(MaterialEntity));

    public const MaterialMapIndex LightmapMap = MaterialMapIndex.Height; // assigns it to height, which i may not use for a while



    public static void AddMaterialToManager(ref Raylib_cs.Material mat, int index)
    {
        materials[index] = mat;
    }

    public static void AddTextureToManager(ref Texture2D tex, int index)
    {
        textures[index] = tex;
        
    }

    public static void AddHashedImageBytes(string hashedBytes, int index)
    {
        imageBytesHashed[index] = hashedBytes;
    }

    public static void AddMaterialEntity(MaterialEntity matEnt, int index)
    {
        materialEnts[index] = matEnt;
    }

    public static void InitializeDefaultMaterial()
    {
        imageBytesHashed[0] = "";
        materials[0] = Raylib.LoadMaterialDefault();
        materialEnts[0] = new MaterialEntity();
    }

    public static void LoadLevelLightmap(string path)
    {
        if(File.Exists(path))
        {
            levelLightmap = Raylib.LoadTexture(path);
            Raylib.SetTextureFilter(levelLightmap, TextureFilter.Bilinear);
            hasLightmapImage = true;
        }
    }

    public static unsafe void LoadLightmapShaders(string fShaderPath, string vShaderPath)
    {
        if(File.Exists(fShaderPath) && File.Exists(vShaderPath))
        {
            lightmapShader = Raylib.LoadShader(vShaderPath, fShaderPath);

            /// Finds its location. Height is texture6, meaning Raylib needs its manual location otherwise it will multiply the albedo on top of itself as if it were the lightmap. which is incorrect.
            /// it finds the location automatically for textures 0, 1, 2, but it needs the manual pointer location for texture 6, which is the height channel
            lightmapShader.Locs[(int)ShaderLocationIndex.MapHeight] = Raylib.GetShaderLocation(lightmapShader, "texture6"); 
            hasLightmapShader = true;
        }
    }

    public static unsafe void ApplyStaticLightmapToModels()
    {
        if (!hasLightmapImage || !hasLightmapShader) return;
        Se3DPoolComponent<int> lvlStcActiveInd = new Se3DPoolComponent<int>(ModelEntityManager.LvlStcModelPool.Pool.ActiveIndices);
        Se3DPoolComponent<LevelEntity<ModelEntity>> levelModels = new Se3DPoolComponent<LevelEntity<ModelEntity>>(ModelEntityManager.LevelModels);
        for(int i = 0; i < ModelEntityManager.LvlStcModelPool.Pool.ActiveCountCutoff; i++)
        {
            int structIdx = lvlStcActiveInd[i];
            int assetIdx = levelModels[structIdx].Base.AssetIndex;
            Raylib_cs.Model lvlStcModel = AssetManager.handles[assetIdx];
            for(int m = 0; m < lvlStcModel.MaterialCount; m++)
            {
                lvlStcModel.Materials[m].Shader = lightmapShader;
                Raylib.SetMaterialTexture(ref lvlStcModel.Materials[m], LightmapMap, levelLightmap);
            }  
        }

    }

    public static unsafe void LoadInstanceShader(string instanceShaderPath)
    {
        instanceShader = Raylib.LoadShader(instanceShaderPath, null); // null is Raylib's default fragment shader
        instanceShader.Locs[(int)ShaderLocationIndex.MatrixModel] = Raylib.GetShaderLocationAttrib(instanceShader, "instanceTransform");
    }

    public static unsafe void ApplyInstanceShader()
    {
        Se3DPoolComponent<LevelEntity<InstancedModelEntity>> levelInstModels = new Se3DPoolComponent<LevelEntity<InstancedModelEntity>>(InstancedEntityManager.LevelInstModels); 
        Se3DPoolComponent<TransientEntity<InstancedModelEntity>> transientInstModels = new Se3DPoolComponent<TransientEntity<InstancedModelEntity>>(InstancedEntityManager.TransientInstModels);
        for (int i = 0; i < InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveCountCutoff; i++)
        {
            int index = InstancedEntityManager.LvlStcInstModelPool.Pool.ActiveIndices[i];
            int assetIdx = levelInstModels[index].Base.AssetIndex;
            Raylib_cs.Model model = AssetManager.handles[assetIdx];
            for (int s = 0; s < model.MaterialCount; s++)
                model.Materials[s].Shader = instanceShader;
        }
    }


}