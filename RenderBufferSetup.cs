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

        vbo = AllocateBuffer<VertexAttributes>(MasterBuffers.VertexBufferAlloc); /// regular master vertex buffer
        animationVBO = AllocateBuffer<SkinnedVertex>(MasterBuffers.VertexBufferAlloc); /// skinned master vertex buffer
        ebo = AllocateBuffer<uint>(MasterBuffers.IndexBufferAlloc); /// regular index buffer
        skinnedEBO = AllocateBuffer<uint>(MasterBuffers.IndexBufferAlloc); /// skinned index buffer
        instanceVBO = AllocateBuffer<Matrix4x4>(MasterBuffers.InstanceBufferAlloc); /// instanced buffer
        positionsVBO = AllocateBuffer<Vector3>(MasterBuffers.VertexBufferAlloc); /// regular positions buffer
        skinnedPositionsVBO = AllocateBuffer<Vector3>(MasterBuffers.VertexBufferAlloc); /// skinned positions buffer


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
        for (uint i = 4; i <= 7; i++)
        {
            gl.VertexAttribDivisor(i, 1);
        }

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

    public unsafe uint AllocateBuffer<T> (int alloc) where T : unmanaged
    {
        uint byteSize = GetByteSize<T>();
        nuint totalByteSize = (nuint)(byteSize * alloc);
        uint bufferObject = gl.CreateBuffer();
        gl.NamedBufferStorage(
            bufferObject,
            totalByteSize,
            null,
            BufferStorageMask.DynamicStorageBit
        );
        return bufferObject;
    } 

    public void FillBuffer<T>(uint bufferObject, int elementOffset, ReadOnlySpan<T> spanSlice) where T : unmanaged
    {
        nint byteOffset = elementOffset * (nint)GetByteSize<T>();
        if(!spanSlice.IsEmpty)
            gl.NamedBufferSubData(bufferObject, byteOffset, spanSlice);
    }
    

    public uint GetByteSize<T>() where T : unmanaged
    {
        return (uint)Unsafe.SizeOf<T>();
    }

    public void Dispose()
    {
        gl.DeleteVertexArray(vao);
        gl.DeleteVertexArray(instanceVAO);
        gl.DeleteVertexArray(animationVAO);
        gl.DeleteBuffer(vbo);
        gl.DeleteBuffer(instanceVBO);
        gl.DeleteBuffer(positionsVBO);
        gl.DeleteBuffer(ebo);
        gl.DeleteBuffer(animationVBO);
        gl.DeleteBuffer(skinnedEBO);
        gl.DeleteBuffer(skinnedPositionsVBO);
    }

    public void InitialFillBuffers()
    {
        ReadOnlySpan<VertexAttributes> vertexSpan = MasterBuffers.MasterVertexBuffer.GetAllFromBuffer();
        FillBuffer(vbo, 0, vertexSpan); /// Vertex Attributes Buffer

        ReadOnlySpan<uint> indexSpan = MasterBuffers.MasterIndexBuffer.GetAllFromBuffer();
        FillBuffer(ebo, 0, indexSpan); /// index Buffer

        ReadOnlySpan<Vector3> posSpan = MasterBuffers.MasterPositionsBuffer.GetAllFromBuffer();
        FillBuffer(positionsVBO, 0, posSpan); /// positions Buffer

        int instAmount = InstancedEntityManager.LvlInstTracker;
        ReadOnlySpan<Matrix4x4> instancedSpan = InstancedEntityManager.GetLevelMatrices(0, instAmount);
        FillBuffer(instanceVBO, 0, instancedSpan); /// instanced Buffer

        ReadOnlySpan<SkinnedVertex> skinnedVertexSpan = MasterBuffers.MasterSkinnedVertexBuffer.GetAllFromBuffer();
        FillBuffer(animationVBO, 0, skinnedVertexSpan); /// skinned vertex buffer

        ReadOnlySpan<uint> skinnedIndexSpan = MasterBuffers.MasterSkinnedIndexBuffer.GetAllFromBuffer();
        FillBuffer(skinnedEBO, 0, skinnedIndexSpan); /// skinned index buffer

        ReadOnlySpan<Vector3> skinnedPosSpan = MasterBuffers.MasterSkinnedPositionsBuffer.GetAllFromBuffer();
        FillBuffer(skinnedPositionsVBO, 0, skinnedPosSpan); /// positions Buffer
    }


}