using System.Numerics;
using Raylib_cs;
using System.Collections.Frozen;


public readonly struct AssetTable<T> 
{
    public readonly T[] Level;
    public readonly T[] Transient;

    public AssetTable(int levelAlloc, int transientAlloc)
    {
        Level = new T[levelAlloc];
        Transient = new T[transientAlloc];
    }
}

