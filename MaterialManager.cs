using System.Numerics;

public static class MaterialManager
{
    public static Texture2D levelLightmap;
    public static bool hasLightmapImage;

    

    public const int MaterialAlloc = 100;

    private static readonly MaterialEntity[] materialEnts = new MaterialEntity[MaterialAlloc];
    public static IReadOnlyList<MaterialEntity> _matEnts = materialEnts;
                                             
    private static Raylib_cs.Material[] materials = new Raylib_cs.Material[MaterialAlloc];
    private static uint[] textureIDs = new uint[MaterialAlloc];

    public static IReadOnlyList<Raylib_cs.Material> _mats = materials;
    public static IReadOnlyList<uint> _texsIDs = textureIDs;


    // STRING hash to prevent texture duplication
    private static readonly string[] imageBytesHashed = new string[MaterialAlloc];

    public static void InitializeImageBytes() => imageBytesHashed[0] = "";

    public static int FindTextureByHash(string hash) => Array.IndexOf(imageBytesHashed, hash);
    public static int FindFreeTextureSlot() => Array.IndexOf(imageBytesHashed, null);

    public static int FindExistingMaterial(ref MaterialEntity mat) => Array.IndexOf(materialEnts, mat);
    public static int FindFreeMaterialSlot() => Array.IndexOf(materialEnts, default(MaterialEntity));

    public static void AddMaterialToManager(ref Raylib_cs.Material mat, int index)
    {
        materials[index] = mat;
    }

    public static void AddTextureIDToManager(ref uint tex, int index)
    {
        textureIDs[index] = tex;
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



}