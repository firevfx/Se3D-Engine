public static class Se3DAlloc
{
    // Temporary values for now. Will calculate dynamically later 
    public const int LevelModelAlloc = 50; //50
    public const int TransientModelAlloc = 70;//70
    public const int PhysicsShapesAlloc = LevelModelAlloc + TransientModelAlloc;
    public const int VertexBufferAlloc = 10000000;
    public const int IndexBufferAlloc = 40000000;

    public const int InstancedMatricesBufferAlloc = 4000000;

}