using System.Numerics;

public class MasterBuffers
{
    public BufferArray<VertexAttributes> MasterVertexBuffer { get; private set; }
    public BufferArray<SkinnedVertex> MasterSkinnedVertexBuffer { get; private set; } /// for rigged characters
    public BufferArray<uint> MasterIndexBuffer { get; private set; }
    public BufferArray<uint> MasterSkinnedIndexBuffer { get ; private set; }
    public BufferArray<Vector3> MasterPositionsBuffer { get; private set; }
    public BufferArray<Vector3> MasterSkinnedPositionsBuffer { get; private set; }

    public int InstanceBufferAlloc;
    public int VertexBufferAlloc;
    public int IndexBufferAlloc;

    public MasterBuffers(int vertexBufferAlloc, int indexBufferAlloc, int instBufferAlloc)
    {
        MasterVertexBuffer = new(vertexBufferAlloc);
        MasterPositionsBuffer = new(vertexBufferAlloc);
        MasterSkinnedPositionsBuffer = new(vertexBufferAlloc);
        MasterIndexBuffer = new(indexBufferAlloc);
        MasterSkinnedIndexBuffer = new(indexBufferAlloc);
        MasterSkinnedVertexBuffer = new(vertexBufferAlloc); // Just for now, its size will change later
        InstanceBufferAlloc = instBufferAlloc;
        VertexBufferAlloc = vertexBufferAlloc;
        IndexBufferAlloc = indexBufferAlloc;
    }

    public void AddVertexToBuffer(VertexAttributes vertex) => MasterVertexBuffer.AddToBuffer(vertex);
    public void AddSkinnedVertexToBuffer(SkinnedVertex vertex) => MasterSkinnedVertexBuffer.AddToBuffer(vertex);
    public void AddIndexToBuffer(uint index) => MasterIndexBuffer.AddToBuffer(index);
    public void AddSkinnedIndexToBuffer(uint index) => MasterSkinnedIndexBuffer.AddToBuffer(index);
    public void AddPositionToBuffer(Vector3 pos) => MasterPositionsBuffer.AddToBuffer(pos);
    public void AddSkinnedPositionToBuffer(Vector3 pos) => MasterSkinnedPositionsBuffer.AddToBuffer(pos);


    public Span<Vector3> GetVerticesFromMesh(MeshRecord mesh)
    {
        var primRecordStart = AssetManager.GetPrimitiveRecord(mesh.PrimitiveStart);
        var primRecordEnd = AssetManager.GetPrimitiveRecord(mesh.PrimitiveStart + mesh.PrimitiveCount - 1);
        var vertexStart = primRecordStart.VertexStart;
        var vertexCount = primRecordEnd.VertexStart + primRecordEnd.VertexCount - vertexStart;
        Span<Vector3> verticesSpan = MasterPositionsBuffer.GetFromBuffer(vertexStart, vertexCount);
        return verticesSpan;
    }
}