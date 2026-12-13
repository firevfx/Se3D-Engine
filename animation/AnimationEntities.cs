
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
    public Track[] Tracks;
}
    
