using System.Numerics;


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

