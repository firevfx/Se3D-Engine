using System.Numerics;
using System;
using Raylib_cs;

namespace Se3DScripts;

public class SpawnTest : Se3DScript
{
    Vector3 pos = new Vector3(0.0f, 0.5f, -7.0f);
    Quaternion rot = new Quaternion(0,0,0,1);
    Vector3 scale = new Vector3(1.0f, 1.0f, 1.0f);
    Se3DObject cube;
    public void Start()
    {
        cube = Se3DPool.Spawn("DYN_CUBE", pos, rot, scale, 4);
    }

    public void Update(float deltaTime)
    {
        
    }

}

