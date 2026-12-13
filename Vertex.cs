using System.Numerics;
using System.Runtime.InteropServices;



[StructLayout(LayoutKind.Sequential)]
public struct VertexAttributes
{   
    public Vector3 Normal;
    public Vector2 TexCoords0;
    public Vector2 TexCoords1; /// for lightmap
}

[StructLayout(LayoutKind.Sequential)]
public struct SkinnedVertex
{
    public VertexAttributes Attributes;
    ///  4 bones and 4 weights per vertex is the standard
    public ushort BoneIndex0, BoneIndex1, BoneIndex2, BoneIndex3;
    public ushort BoneWeight0, BoneWeight1, BoneWeight2, BoneWeight3; 

}