using Silk.NET.Windowing;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System.Numerics;
using System.Runtime.CompilerServices;
using BepuUtilities;
using SharpGLTF.Memory;


public class RenderBuffer : IDisposable
{
    public GL gl { get; private set ;}
    public uint vbo { get; private set ;} // vertex buffer object
    public uint vao { get; private set ;} // vertex array object 

    public uint ebo { get; private set ;} // element buffer object

    public uint instanceVBO { get; private set; }
    public uint instanceVAO { get; private set; }
    
    public Vertex[] MasterVertexBuffer { get; private set; }
    public uint[] MasterIndexBuffer { get; private set; }

    public int VertexBufferTracker = 0;
    public int IndexBufferTracker = 0;
    
    public RenderBuffer(GL _gl, int vertexBufferAlloc, int indexBufferAlloc, int instBufferAlloc)
    {
        gl = _gl;
        MasterVertexBuffer = new Vertex[vertexBufferAlloc];
        MasterIndexBuffer = new uint[indexBufferAlloc];

        AllocateMasterVertexBuffer(vertexBufferAlloc);
        AllocateMasterIndexBuffer(indexBufferAlloc);
        AllocateMasterInstancedVertexBuffer(instBufferAlloc);

        vao = gl.GenVertexArray();
        gl.BindVertexArray(vao);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        SetVertexAttribPointers();


        instanceVAO = gl.GenVertexArray();
        gl.BindVertexArray(instanceVAO);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);  
        SetVertexAttribPointers();
        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, instanceVBO);
        SetInstVertexAttribPointers();

        gl.BindVertexArray(0);
  
    }

    public void AddVertexToBuffer(int i, Vertex vertex)
    {
        MasterVertexBuffer[VertexBufferTracker++] = vertex;
    }

    public void AddIndexToBuffer(int i, uint index)
    {
        MasterIndexBuffer[IndexBufferTracker++] = index;
    }

    public unsafe void AllocateMasterInstancedVertexBuffer(int instVertexBufferAlloc)
    {
        uint matrixByteSize = GetByteSize<Matrix4x4>();
        nuint instBufferSize = (nuint)instVertexBufferAlloc;
        nuint totalByteSize = matrixByteSize * instBufferSize;

        instanceVBO = gl.CreateBuffer();
        gl.NamedBufferStorage(
            instanceVBO,
            totalByteSize,
            null,
            BufferStorageMask.DynamicStorageBit
        );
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
    
    
    /// All the fill methods here will have a ReadOnlySpan passed in later so it can be filled gradually
    public void FillMasterInstancedVertexBuffer()
    {
        int instAmount = InstancedEntityManager.LvlInstTracker;
        if(instAmount > 0)
        {
            gl.NamedBufferSubData(
                instanceVBO,
                0,
                InstancedEntityManager.GetLevelMatrices(0, instAmount) /// does level matrices for now. 
            );
        }
    }

    public void FillMasterVertexBuffer()
    {
        if(VertexBufferTracker > 0)
        {
            ReadOnlySpan<Vertex> masterVertexBufferSlice = new ReadOnlySpan<Vertex>(
                MasterVertexBuffer, 
                0, 
                VertexBufferTracker
            );

            gl.NamedBufferSubData(
                vbo,
                0,
                masterVertexBufferSlice
            );
        }
    }

    public void FillMasterIndexBuffer()
    {
        if(IndexBufferTracker > 0)
        {
            ReadOnlySpan<uint> masterIndexBufferSlice = new ReadOnlySpan<uint>(
                MasterIndexBuffer, 
                0, 
                IndexBufferTracker
            );

            gl.NamedBufferSubData(
                ebo,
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

    public unsafe void SetInstVertexAttribPointers()
    {
        uint vector4Size = GetByteSize<Vector4>();
        uint matrix4x4Size = GetByteSize<Matrix4x4>();

        for(uint i = 0; i < 4; i++)
        {
            /// tells the instance VAO how to interpret your vertex buffer data
            gl.VertexAttribPointer(4 + i, 4, VertexAttribPointerType.Float, false, matrix4x4Size, (void*)(i * vector4Size)); //  POSITION
            gl.EnableVertexAttribArray(4 + i);
            gl.VertexAttribDivisor(4 + i, 1);

        }
    }

    public uint GetByteSize<T>() where T : unmanaged
    {
        return (uint)Unsafe.SizeOf<T>();
    }

    public void Dispose()
    {
        gl.DeleteBuffer(vbo);
        gl.DeleteBuffer(instanceVBO);
    }


}