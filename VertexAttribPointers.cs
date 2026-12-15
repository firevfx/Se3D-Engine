using Silk.NET.OpenGL;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;

public class VertexPointers
{
    private GL gl;

    private readonly (VertexAttribPointerType, int)[] PointerFormats = new (VertexAttribPointerType, int)[11];

    public VertexPointers(GL gl)
    {
        this.gl = gl;
        SetupPointerLayout();
    }
    public void SetupPointerLayout()
    {
        PointerFormats[0] = (VertexAttribPointerType.Float, 3); // positions
        PointerFormats[1] = (VertexAttribPointerType.Float, 3); // normals
        PointerFormats[2] = (VertexAttribPointerType.Float, 2); // uv0
        PointerFormats[3] = (VertexAttribPointerType.Float, 2); // uv1
        for (int i = 4; i <= 7; i++) PointerFormats[i] = (VertexAttribPointerType.Float, 4); 
        PointerFormats[9] = (VertexAttribPointerType.UnsignedShort, 4); // joints
        PointerFormats[10] = (VertexAttribPointerType.UnsignedShort, 4); // weights
    }

    public void SetEnableArray(uint location)
    {
        gl.EnableVertexAttribArray(location);
    }

    public uint SizeOf(int start, int end)
    {
        uint finalSize = 0;
        for(int i = start; i <= end; i++)
        {
            var(type, size) = PointerFormats[i];
            finalSize += (uint)(size * (type == VertexAttribPointerType.UnsignedShort ? 2 : 4));
        }
        return finalSize;
    }

    public unsafe void SetVertexPointers(int startLoc, int endLoc, uint stride, uint offset = 0)
    {
        uint _offset = offset;
        for(int i = startLoc; i <= endLoc; i++)
        {
            var(type, size) = PointerFormats[i];
            if(i == 9)
                /// joints need to be integers in the shader
                gl.VertexAttribIPointer((uint)i, size, VertexAttribIType.UnsignedShort, stride, (void*)_offset);
            else
                gl.VertexAttribPointer((uint)i, size, type, false, stride, (void*)_offset);
            
            SetEnableArray((uint)i);
            _offset += (uint)(size * (type == VertexAttribPointerType.UnsignedShort ? 2 : 4));
        }
    }

    public unsafe void SetVertexPointers(int startLoc, uint stride, uint offset = 0)
    {
        var (type, size) = PointerFormats[startLoc];
        gl.VertexAttribPointer((uint)startLoc, size, type, false, stride, (void*)offset);
        SetEnableArray((uint)startLoc);
    }
}