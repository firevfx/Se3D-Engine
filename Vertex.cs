using System.Numerics;
using System.Runtime.InteropServices;


/// Useful for the switch to Silk.NET later
[StructLayout(LayoutKind.Sequential)]
public struct VertexAttributes
{   
    //public Vector3 Position;
    public Vector3 Normal;
    public Vector2 TexCoords0;
    public Vector2 TexCoords1; /// for lightmap
}