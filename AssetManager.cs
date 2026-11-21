using System.Numerics;
using Raylib_cs;
using System.Collections.Frozen;
using System.Collections.Generic;

using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities.Collections;
using BepuUtilities;
using BepuUtilities.Memory;



public static class AssetManager
{

   
    
    private static FrozenDictionary<string, int> masterAssetNameSlots = null!;
    public static IReadOnlyDictionary<string, int> masterAssetQuery => masterAssetNameSlots;

    private static Dictionary<string, int> assetNameSlotsTemp = new Dictionary<string, int>();

    public static Raylib_cs.Model[] handles = new Raylib_cs.Model[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static string[] assetNames = new string[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];
    
    public static AssetProperties[] assetProps = new AssetProperties[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static int[] assetMatSlots = new int[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static int[] Generations = new int[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static int LevelAssetCounter = 0;
    public static int TransientAssetCounter = 0;



    private static PrimitiveRecord[] PrimitiveRecords = new PrimitiveRecord[500000];
    private static MeshRecord[] MeshRecords = new MeshRecord[500000];
    public static ModelRecord[] ModelRecords = new ModelRecord[500000];

    public static int PrimitiveTracker = 0;
    public static int MeshTracker = 0;
    public static int ModelTracker = 0;

    public static void AddPrimitiveRecord(int i, PrimitiveRecord record)
    {
        int slot = PrimitiveTracker + i;
        PrimitiveRecords[slot] = record;
        PrimitiveTracker++;
    }

    
    public static void AddMeshRecord(int i, MeshRecord record)
    {
        int slot = MeshTracker + i;
        MeshRecords[slot] = record;
        MeshTracker++;
    }

    public static void AddModelRecord(int i, ModelRecord record)
    {
        int slot = ModelTracker + i;
        ModelRecords[slot] = record;
        ModelTracker++;
    }

    public static ModelRecord GetModelRecord(int i)
    {
        return ModelRecords[i];
    }

    public static void AddAsset(string assetName, Raylib_cs.Model handle, int indexToAdd, int[] chosenMats, bool isLevel)
    {

        assetNameSlotsTemp.Add(assetName, indexToAdd);

        
        handles[indexToAdd] = handle;

        assetNames[indexToAdd] = assetName;

        //assetMatSlots.Level[indexToAdd] = chosenMats;
        if(isLevel)
            LevelAssetCounter++;
        else
            TransientAssetCounter++;
        

    }

    public static void AddCustomProps(AssetProperties props, int index)
    {
        assetProps[index] = props;
    }

    public static int HashString(ReadOnlySpan<char> str)
    {
        uint hash = 2166136261;
        for(int i = 0; i < str.Length; i++)
        {
            hash ^= str[i];
            hash *= 16777619;
        }
        return (int)hash;

    }

    public static void SecureAssetLookup()
    {
        masterAssetNameSlots = assetNameSlotsTemp.ToFrozenDictionary();
    }

    
}
