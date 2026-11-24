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

        vao = gl.GenVertexArray();
        gl.BindVertexArray(vao);

        AllocateMasterVertexBuffer(vertexBufferAlloc);
        AllocateMasterIndexBuffer(indexBufferAlloc);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);
  
    }

    public void AddVertexToBuffer(int i, Vertex vertex)
    {
        MasterVertexBuffer[VertexBufferTracker++] = vertex;
    }

    public void AddIndexToBuffer(int i, uint index)
    {
        MasterIndexBuffer[IndexBufferTracker++] = index;
    }

    public unsafe void AllocateMasterVertexBuffer(int vertexBufferAlloc)
    {
        uint vertexByteSize = GetByteSize<Vertex>();
        nuint vertexBufferSize = (nuint)vertexBufferAlloc;
        nuint totalByteSize = vertexBufferSize * vertexByteSize;

        vbo = gl.CreateBuffer();
        gl.NamedBufferStorage(
            vbo,
            totalByteSize,
            null,
            BufferStorageMask.DynamicStorageBit
        );
    }

    public unsafe void AllocateMasterIndexBuffer(int indexBufferAlloc)
    {
        uint indexByteSize = GetByteSize<uint>();
        nuint indexBufferSize = (nuint)indexBufferAlloc;
        nuint totalByteSize = indexBufferSize * indexByteSize;

        ebo = gl.CreateBuffer();
        gl.NamedBufferStorage(
            ebo,
            totalByteSize,
            null,
            BufferStorageMask.DynamicStorageBit
        );
    }

    public unsafe void FillMasterVertexBuffer()
    {
        if(VertexBufferTracker > 0)
        {
            ReadOnlySpan<Vertex> masterVertexBufferSlice = new ReadOnlySpan<Vertex>(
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
        if(IndexBufferTracker > 0)
        {
            ReadOnlySpan<uint> masterIndexBufferSlice = new ReadOnlySpan<uint>(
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

    public unsafe void SetVertexAttribPointers()
    {
        uint stride = GetByteSize<Vertex>();
        uint vector3Size = GetByteSize<Vector3>();
        uint vector2Size = GetByteSize<Vector2>();

        uint offset = 0;

        /// tells the VAO how to interpret your vertex buffer data
        gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, (void*)offset); //  POSITION
        gl.EnableVertexAttribArray(0);
        offset += vector3Size;

        gl.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, (void*)offset); // NORMAL
        gl.EnableVertexAttribArray(1);
        offset += vector3Size; 

        gl.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, (void*)offset); // TEXCOORDS 0
        gl.EnableVertexAttribArray(2);
        offset += vector2Size; 

        gl.VertexAttribPointer(3, 2, VertexAttribPointerType.Float, false, stride, (void*)offset); // TEXCOORDS 1
        gl.EnableVertexAttribArray(3);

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