using Silk.NET.OpenGL;
using System.Numerics;
using System.Runtime.CompilerServices;


public class RenderBuffer : IDisposable
{
    public GL gl { get; private set ;}
    public uint vbo { get; private set ;} // vertex buffer object

    public uint positionsVBO { get; private set; } // vertex buffer object
    public uint skinnedPositionsVBO { get; private set; }
    public uint instanceVBO { get; private set; }
    public uint animationVBO { get; private set; }

    public uint vao { get; private set ;} // vertex array object 
    public uint instanceVAO { get; private set; }
    public uint animationVAO { get; private set; }

    public uint ebo { get; private set;} // element buffer object
    public uint skinnedEBO { get; private set; }

    

    public MasterBuffers MasterBuffers;
    public VertexPointers VertexPointers;
    
    public RenderBuffer(GL gl, MasterBuffers buffers)
    {
        this.gl = gl;
        MasterBuffers = buffers;
        VertexPointers = new VertexPointers(gl);

        AllocateMasterVertexBuffer(MasterBuffers.VertexBufferAlloc);
        AllocateMasterIndexBuffer(MasterBuffers.IndexBufferAlloc);
        AllocateMasterInstancedVertexBuffer(MasterBuffers.InstanceBufferAlloc);
        AllocateMasterPositionsBuffer(MasterBuffers.VertexBufferAlloc);


        vao = gl.GenVertexArray();
        gl.BindVertexArray(vao);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, positionsVBO);
        VertexPointers.SetVertexPointers(0, GetByteSize<Vector3>()); /// POSITIONS;

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);
        VertexPointers.SetVertexPointers(1, 3, GetByteSize<VertexAttributes>()); /// normals, uv0, uv1

        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        instanceVAO = gl.GenVertexArray();
        gl.BindVertexArray(instanceVAO);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, positionsVBO);
        VertexPointers.SetVertexPointers(0, GetByteSize<Vector3>()); /// POSITIONS;

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, vbo);  
        VertexPointers.SetVertexPointers(1, 3, GetByteSize<VertexAttributes>()); /// normals, uv0, uv1

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, instanceVBO);
        VertexPointers.SetVertexPointers(4, 7, GetByteSize<Matrix4x4>()); /// normals, uv0, uv1

        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ebo);

        animationVAO = gl.GenVertexArray();
        gl.BindVertexArray(animationVAO);

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, skinnedPositionsVBO);
        VertexPointers.SetVertexPointers(0, GetByteSize<Vector3>()); /// POSITIONS;

        gl.BindBuffer(BufferTargetARB.ArrayBuffer, animationVBO);
        VertexPointers.SetVertexPointers(1, 3, GetByteSize<SkinnedVertex>());
        
        VertexPointers.SetVertexPointers(9, 10, GetByteSize<SkinnedVertex>(), VertexPointers.SizeOf(1, 3));

        gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, skinnedEBO);

        gl.BindVertexArray(0);
  
    }

    public unsafe void AllocateMasterSkinnedVertexBuffer(int alloc)
    {
        uint byteSize = GetByteSize<SkinnedVertex>();
        nuint dynVBufferSize = (nuint)alloc;
        nuint totalByteSize = byteSize * dynVBufferSize;
        animationVBO = gl.CreateBuffer();
        gl.NamedBufferStorage(
            animationVBO,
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

    public unsafe void AllocateMasterSkinnedPositionsBuffer(int skinnedBufferAlloc)
    {
        uint posByteSize = GetByteSize<Vector3>();
        nuint posBufferSize = (nuint)skinnedBufferAlloc;
        nuint totalByteSize = posBufferSize * posByteSize;

        skinnedPositionsVBO = gl.CreateBuffer();
        gl.NamedBufferStorage(
            skinnedPositionsVBO,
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

    public void FillMasterSkinnedIndexBuffer()
    {
        if(MasterBuffers.IndexBufferTracker > 0)
        {
            ReadOnlySpan<uint> bufferSlice = new ReadOnlySpan<uint>(
     
                MasterBuffers.MasterIndexBuffer, 
                0, 
                MasterBuffers.IndexBufferTracker
            );

            gl.NamedBufferSubData(
                skinnedEBO,
                0,
                bufferSlice
            );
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