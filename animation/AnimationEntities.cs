
using System.Numerics;

public struct KeyPosition
{
    public Vector3 Value;
    public float Time;
}

public struct KeyRotation
{
    public Quaternion Value;
    public float Time;
}

public struct KeyScale
{
    public Vector3 Value;
    public float Time;
}

public struct Track
{
    public int JointIndex;
    public KeyPosition[] Positions;
    public KeyRotation[] Rotations;
    public KeyScale[] Scales;
}


public class Animation
{
    public Track[]? Tracks;
    
}

public class Rig
{
    public int[]? Parents;
    public Matrix4x4[]? InverseBind;
    public Vector3[]? LocalBoneTranslations;
    public Quaternion[]? LocalBoneRotations;
    public Vector3[]? LocalBoneScales;

    public Animation[]? Animations;
    public int JointCount => InverseBind.Length;

    
}
