using System.Net;
using System.Numerics;

public static class MaterialManager
{
    public const int MaterialAlloc = 100;

    private static readonly MaterialEntity[] materialEnts = new MaterialEntity[MaterialAlloc];
    public static IReadOnlyList<MaterialEntity> _matEnts = materialEnts;
                                             
    private static uint[] textureIDs = new uint[MaterialAlloc];
    public static IReadOnlyList<uint> _texsIDs = textureIDs;

    


    // STRING hash to prevent texture duplication
    private static readonly string[] imageBytesHashed = new string[MaterialAlloc];

    public static void InitializeImageBytes() => imageBytesHashed[0] = "";

    public static int FindTextureByHash(string hash) => Array.IndexOf(imageBytesHashed, hash);
    public static int FindFreeTextureSlot() => Array.IndexOf(imageBytesHashed, null);

    public static int FindExistingMaterial(ref MaterialEntity mat) => Array.IndexOf(materialEnts, mat);
    public static int FindFreeMaterialSlot() => Array.IndexOf(materialEnts, default(MaterialEntity));

    public static uint GetTextureID(int slot) => textureIDs[slot];
    public static ref MaterialEntity GetMaterialEntity(int slot) => ref materialEnts[slot];

    public static void AddTextureIDToManager(uint tex, int index)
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

    public static void InitializeDefaultMaterialSlot(uint id)
    {
        AddHashedImageBytes("", 0);
        AddMaterialEntity(new MaterialEntity(), 0);
        AddTextureIDToManager(id, 0);

    }
}