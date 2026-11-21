using Silk.NET.Windowing;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System.Numerics;
using System.Runtime.CompilerServices;


public class RenderBuffer : IDisposable
{
    public GL gl { get; private set ;}
    public uint vbo { get; private set ;} // vertex buffer object
    public uint vao { get; private set ;} // vertex array object
    public uint ebo { get; private set ;} // element buffer object

    public Vertex[] MasterVertexBuffer { get; private set; }
    public uint[] MasterIndexBuffer { get; private set; }

    public int VertexBufferTracker = 0;
    public int IndexBufferTracker = 0;
    
    public RenderBuffer(GL _gl, int vertexBufferAlloc, int indexBufferAlloc)
    {
        gl = _gl;
        MasterVertexBuffer = new Vertex[vertexBufferAlloc];
        MasterIndexBuffer = new uint[indexBufferAlloc];
        AllocateMasterVertexBuffer(vertexBufferAlloc);
    }

    public void AddVertexToBuffer(int i, Vertex vertex)
    {
        int slot = VertexBufferTracker + i;
        MasterVertexBuffer[slot] = vertex;
        VertexBufferTracker++;
    }

    public void AddIndexToBuffer(int i, uint index)
    {
        int slot = IndexBufferTracker + i;
        MasterIndexBuffer[slot] = index;
        IndexBufferTracker++;
    }

    public unsafe void AllocateMasterVertexBuffer(int vertexBufferAlloc)
    {
        uint vertexByteSize = GetByteSize<Vertex>();
        nuint vertexBufferSize = (nuint)vertexBufferAlloc;
        nuint totalByteSize = vertexBufferSize * vertexByteSize;

        vbo = gl.GenBuffer();
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);

        gl.BufferData(
            BufferTargetARB.ArrayBuffer,
            totalByteSize,
            null,
            BufferUsageARB.DynamicDraw
        );
    }

    public unsafe void AllocateMasterIndexBuffer(int indexBufferAlloc)
    {
        uint indexByteSize = GetByteSize<uint>();
        nuint indexBufferSize = (nuint)indexBufferAlloc;
        nuint totalByteSize = indexBufferSize * indexByteSize;

        ebo = gl.GenBuffer();
        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
        gl.BufferData(
            BufferTargetARB.ElementArrayBuffer,
            totalByteSize,
            null,
            BufferUsageARB.DynamicDraw
        );
    }

    public unsafe void FillMasterVertexBuffer()
    {
        vao = gl.GenVertexArray();
        gl.BindVertexArray(vao);
        if(AssetManager.VertexBufferTracker > 0)
        {
            ReadOnlySpan<Vertex> masterVertexBufferSlice = new ReadOnlySpan<T>(
                MasterVertexBuffer, 
                0, 
                VertexBufferTracker
            );

            gl.BufferSubData(
                BufferTargetARB.ArrayBuffer,
                0,
                masterVertexBufferSlice
            );
        }
    }

    public unsafe void FillMasterIndexBuffer()
    {
        if(AssetManager.IndexBufferTracker > 0)
        {
            ReadOnlySpan<Vertex> masterIndexBufferSlice = new ReadOnlySpan<T>(
                MasterIndexBuffer, 
                0, 
                IndexBufferTracker
            );

            gl.BufferSubData(
                BufferTargetARB.ElementArrayBuffer,
                0,
                masterIndexBufferSlice
            );
        }
    }

    public uint GetByteSize<T>() where T : unmanaged
    {
        return (uint)Unsafe.SizeOf<T>();
    }

    public void Dispose()
    {
        gl.DeleteBuffer(vbo);
    }


}