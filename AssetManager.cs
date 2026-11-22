using System.Numerics;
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

    public static string[] assetNames = new string[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];
    
    public static AssetProperties[] assetProps = new AssetProperties[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static int[] assetMatSlots = new int[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static int[] Generations = new int[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static int LevelAssetCounter = 0;
    public static int TransientAssetCounter = 0;



    public static PrimitiveRecord[] PrimitiveRecords = new PrimitiveRecord[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];
    public static MeshRecord[] MeshRecords = new MeshRecord[Se3DAlloc.LevelModelAlloc + Se3DAlloc.TransientModelAlloc];

    public static int PrimitiveTracker = 0;
    public static int MeshTracker = 0;

    public static void AddPrimitiveRecord(PrimitiveRecord record)
    {
        PrimitiveRecords[PrimitiveTracker] = record;
        PrimitiveTracker++;
    }

    
    public static void AddMeshRecord(MeshRecord record)
    {
        MeshRecords[MeshTracker] = record;
        MeshTracker++;
    }

    public static MeshRecord GetMeshRecord(int i)
    {
        return MeshRecords[i];
    }

    public static void AddAssetInfo(string assetName, int indexToAdd, int[] chosenMats, bool isLevel)
    {

        assetNameSlotsTemp.Add(assetName, indexToAdd);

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
