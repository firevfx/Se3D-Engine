public struct PrimitiveRecord
{
    public uint IndexStart;
    public uint IndexCount;
    public int VertexStart;
    public int VertexCount;
    public int MaterialIndex;
}

public struct MeshRecord
{
    public int PrimitiveStart;
    public int PrimitiveCount;
    public bool HasLightmapUV;
}
