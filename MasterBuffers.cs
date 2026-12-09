using System.Numerics;

public class MasterBuffers
{
    public VertexAttributes[] MasterVertexBuffer { get; private set; }
    public uint[] MasterIndexBuffer { get; private set; }

    public Vector3[] MasterPositionsBuffer { get; private set; }

    public int VertexBufferTracker = 0;
    public int IndexBufferTracker = 0;
    public int PositionsBufferTracker = 0;

    public int InstanceBufferAlloc;
    public int VertexBufferAlloc;
    public int IndexBufferAlloc;

    public MasterBuffers(int vertexBufferAlloc, int indexBufferAlloc, int instBufferAlloc)
    {
        MasterVertexBuffer = new VertexAttributes[vertexBufferAlloc];
        MasterPositionsBuffer = new Vector3[vertexBufferAlloc];
        MasterIndexBuffer = new uint[indexBufferAlloc];
        InstanceBufferAlloc = instBufferAlloc;
        VertexBufferAlloc = vertexBufferAlloc;
        IndexBufferAlloc = indexBufferAlloc;
    }

    public void AddVertexToBuffer(VertexAttributes vertex)
    {
        MasterVertexBuffer[VertexBufferTracker++] = vertex;
    }

    public void AddIndexToBuffer(uint index)
    {
        MasterIndexBuffer[IndexBufferTracker++] = index;
    }

    public void AddPositionToBuffer(Vector3 pos)
    {
        MasterPositionsBuffer[PositionsBufferTracker++] = pos;
    }


    public Span<Vector3> GetVerticesFromMesh(MeshRecord mesh)
    {
        var primRecordStart = AssetManager.GetPrimitiveRecord(mesh.PrimitiveStart);
        var primRecordEnd = AssetManager.GetPrimitiveRecord(mesh.PrimitiveStart + mesh.PrimitiveCount - 1);
        var vertexStart = primRecordStart.VertexStart;
        var vertexCount = primRecordEnd.VertexStart + primRecordEnd.VertexCount - vertexStart;
        Span<Vector3> verticesSpan = MasterPositionsBuffer.AsSpan(vertexStart, vertexCount);
        return verticesSpan;
    }
}