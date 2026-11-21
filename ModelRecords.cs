public struct PrimitiveRecord
{
    public int IndexStart;
    public int IndexCount;
    public int VertexStart;
    public int MaterialIndex;
}

public struct MeshRecord
{
    public int PrimitiveStart;
    public int PrimitiveCount;
}

public struct ModelRecord
{
    public int MeshStart;
    public int MeshCount;
}