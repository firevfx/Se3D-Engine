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

    public uint positionsVBO { get; private set ;} // vertex buffer object

    public uint instanceVBO { get; private set; }

    public uint dynamicVBO { get; private set; }
    public uint vao { get; private set ;} // vertex array object 

    public uint instanceVAO { get; private set; }

    public uint ebo { get; private set ;} // element buffer object

    
    

    public MasterBuffers MasterBuffers;
    
    public RenderBuffer(GL gl, MasterBuffers buffers)
    {
        this.gl = gl;
        MasterBuffers = buffers;

        AllocateMasterVertexBuffer(MasterBuffers.VertexBufferAlloc);
        AllocateMasterIndexBuffer(MasterBuffers.IndexBufferAlloc);
        AllocateMasterInstancedVertexBuffer(MasterBuffers.InstanceBufferAlloc);
        AllocateMasterPositionsBuffer(MasterBuffers.VertexBufferAlloc);


        vao = gl.GenVertexArray();
        gl.BindVertexArray(vao);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, positionsVBO);

        SetPositionPointers();

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        SetVertexAttribPointers();


        instanceVAO = gl.GenVertexArray();
        gl.BindVertexArray(instanceVAO);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, positionsVBO);
        SetPositionPointers();
        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);  
        SetVertexAttribPointers();
        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, instanceVBO);
        SetInstVertexAttribPointers();



        gl.BindVertexArray(0);
  
    }

    public unsafe void AllocateMasterSkinnedVertexBuffer(int alloc)
    {
        uint byteSize = GetByteSize<SkinnedVertex>();
        nuint dynVBufferSize = (nuint)alloc;
        nuint totalByteSize = byteSize * dynVBufferSize;
        dynamicVBO = gl.CreateBuffer();
        gl.NamedBufferStorage(
            dynamicVBO,
            totalByteSize,
            null,
            BufferStorageMask.DynamicStorageBit
        );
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
        uint vertexByteSize = GetByteSize<VertexAttributes>();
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

    public unsafe void AllocateMasterPositionsBuffer(int vertexBufferAlloc)
    {
        uint posByteSize = GetByteSize<Vector3>();
        nuint posBufferSize = (nuint)vertexBufferAlloc;
        nuint totalByteSize = posBufferSize * posByteSize;

        positionsVBO = gl.CreateBuffer();
        gl.NamedBufferStorage(
            positionsVBO,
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

    public void FillMasterSkinnedVertexBuffer()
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

    public void FillMasterPositionsBuffer()
    {
        if(MasterBuffers.PositionsBufferTracker > 0)
        {
            ReadOnlySpan<Vector3> masterPositionsSlice = new ReadOnlySpan<Vector3>(
                MasterBuffers.MasterPositionsBuffer,
                0,
                MasterBuffers.PositionsBufferTracker
            );

            gl.NamedBufferSubData(
                positionsVBO,
                0,
                masterPositionsSlice
            );
        }

        
    }

    public void FillMasterVertexBuffer()
    {
        if(MasterBuffers.VertexBufferTracker > 0)
        {
            ReadOnlySpan<VertexAttributes> masterVertexBufferSlice = new ReadOnlySpan<VertexAttributes>(
                MasterBuffers.MasterVertexBuffer, 
                0, 
                MasterBuffers.VertexBufferTracker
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
        if(MasterBuffers.IndexBufferTracker > 0)
        {
            ReadOnlySpan<uint> masterIndexBufferSlice = new ReadOnlySpan<uint>(
     
                MasterBuffers.MasterIndexBuffer, 
                0, 
                MasterBuffers.IndexBufferTracker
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
        uint stride = GetByteSize<VertexAttributes>();
        uint vector3Size = GetByteSize<Vector3>();
        uint vector2Size = GetByteSize<Vector2>();

        uint offset = 0;

        /// tells the VAO how to interpret your vertex buffer data
        gl.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, (void*)offset); // NORMAL
        gl.EnableVertexAttribArray(1);
        offset += vector3Size; 

        gl.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, (void*)offset); // TEXCOORDS 0
        gl.EnableVertexAttribArray(2);
        offset += vector2Size; 

        gl.VertexAttribPointer(3, 2, VertexAttribPointerType.Float, false, stride, (void*)offset); // TEXCOORDS 1
        gl.EnableVertexAttribArray(3);

    }
    public unsafe void SetPositionPointers()
    {
        gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, GetByteSize<Vector3>(), (void*)0); //  POSITION
        gl.EnableVertexAttribArray(0);
    }

    public unsafe void SetSkinnedVertexPointers()
    {
        uint array4Size = GetByteSize<int>() * 4;
        uint totalSize = GetByteSize<SkinnedVertex>();
        uint offset = 0;
        gl.VertexAttribPointer(9, 4, VertexAttribPointerType.Float, false, totalSize, (void*)offset); // BONE INDICES
        gl.EnableVertexAttribArray(9);
        offset += array4Size;
        gl.VertexAttribPointer(10, 4, VertexAttribPointerType.Float, false, totalSize, (void*)offset); // BONE WEIGHTS
        gl.EnableVertexAttribArray(10);

    }

    public unsafe void SetInstVertexAttribPointers()
    {
        uint vector4Size = GetByteSize<Vector4>(); /// Goes each row in the matrix, which is a vector4;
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
        gl.DeleteVertexArray(vao);
        gl.DeleteVertexArray(instanceVAO);
        gl.DeleteBuffer(vbo);
        gl.DeleteBuffer(instanceVBO);
        gl.DeleteBuffer(positionsVBO);
        gl.DeleteBuffer(ebo);
    }


}