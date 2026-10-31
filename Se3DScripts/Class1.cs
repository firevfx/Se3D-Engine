using System.Numerics;
using System;
using Raylib_cs;

namespace Se3DScripts;

public class SpawnTest : Se3DScript
{
    Se3DObject obj;
    public void Update(float deltaTime)
    {
        
        //Vector3 pos;
       // Quaternion rot;
       // Vector3 scale;
        if(Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            obj = Se3DPool.Spawn("STC_COL_CYLINDER", new Vector3(-4.6f, 1.1f, 4.6f), new Quaternion(0.0f, 0.0f, 0.0f, 1.0f), new Vector3(7.2f, 7.2f, 7.2f), 0);
            Console.WriteLine("SPAWNED TRANSIENT");
            Console.WriteLine($"Position after spawn: {obj.Position}");
            Console.WriteLine($"Rotation after spawn: {obj.Rotation}");
            Console.WriteLine($"Scale after spawn: {obj.Scale}");
        }
        if(Raylib.IsKeyPressed(KeyboardKey.Tab))
        {
            obj.Destroy();
            Console.WriteLine("DESTROYED TRANSIENT");
            Console.WriteLine($"Destroyed. Position now: {obj.Position}");

        }
        if(Raylib.IsKeyPressed(KeyboardKey.G))
        {
            obj.Unload();
            Console.WriteLine("UNLOADED TRANSIENT");

        }
        
        
    }
}

