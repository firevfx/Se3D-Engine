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

    public struct AssetProperties
    {
        public EntityMobility mobility { get; init; }
        public ShapeType shape { get; init; }
    }

    public enum EntityMobility
    {
        Static,
        Dynamic
    }

    public enum ShapeType
    {
        None,
        Box,
        Plane,
        Sphere,
        Capsule
    }
    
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

    public static void AddCustomProps(string mobility, string shapeType, int index)
    {
        if (!Enum.TryParse<EntityMobility>(mobility, true, out EntityMobility parsedMob)) // converts the property strings into an enum, ignoring capitalization via the 'true' parameter
        {
            throw new Exception($"Invalid mobility type");
        }

        Enum.TryParse<ShapeType>(shapeType, true, out ShapeType parsedShapeType); // converts the property strings into an enum, ignoring capitalization via the 'true' parameter
        
        assetProps[index] = new AssetProperties { mobility = parsedMob, shape = parsedShapeType };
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
