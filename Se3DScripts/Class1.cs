using System.Numerics;
using System;
using Raylib_cs;

namespace Se3DScripts;

public class SpawnTest : Se3DScript
{
    public void Start()
    {
        Vector3 pos = new Vector3(0.0f, 0.5f, 7.9f);
        Quaternion rot = new Quaternion(1, 0, 0, 0);
        Vector3 scale = new Vector3(1.0f, 1.0f, 1.0f);
        Se3DObject cube = Se3DPool.Spawn("DYN_CUBE", pos, rot, scale);
        
    }

    public void Update(float deltaTime)
    {
        
    }

}

