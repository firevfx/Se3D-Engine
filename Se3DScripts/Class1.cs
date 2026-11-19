using System.Numerics;
using System;
using Raylib_cs;

public class SpawnTest : Se3DScript
{
    Vector3 pos = new Vector3(-5.8f, 15.0f, -8.4f);
    Quaternion rot = new Quaternion(0,0,0,1);
    Vector3 scale = new Vector3(0.5f, 0.5f, 0.5f);
    float speed = 5.0f;  
    float lerpAmount = .1f;  
    
    Se3DObject cube;
    Se3DObjectCollider cubeCollider;
 
    public Quaternion GetDirectionQuat(Vector3 flatForward)
    {
        /// Im not gonna try and understand what the hell this means or does, but it does the job
        /// Apparently this is supposed to flatten the normalized forward into a float yaw angle.
        float yaw = MathF.Atan2(-flatForward.X, -flatForward.Z);

        Quaternion target = Quaternion.CreateFromAxisAngle(Vector3.UnitY, yaw);
        return target;
    }

    public override void Start()
    {
        cube = Object.Spawn("DYN_DYN_CUBE", pos, rot, scale, 5);
        cubeCollider = new Se3DObjectCollider(ref cube, ShapeType.Box, BodyType.Dynamic);
    }
    public override void Update(float deltaTime)
    {
        if(cube.HasCollision)
        {
            Vector3 bodyVelocity = Physics.GetVelocity(in cubeCollider);
            bool isMidair = bodyVelocity.Y < -0.5f;
            
            Camera3D camera = Camera.TPCam.camera;
            Vector3 flatForward = Camera.GetNormalizedForward();
            Quaternion target = GetDirectionQuat(flatForward);

            /// The lower the third value, the more gradual the interpolation
            cube.Rotation = Quaternion.Slerp(cube.Rotation, target, lerpAmount);

            /// calculate forward and right vector
            Vector3 fwd = Vector3.Normalize(new Vector3(camera.Target.X - camera.Position.X, 0, camera.Target.Z - camera.Position.Z));
            Vector3 right = Vector3.Cross(fwd, Vector3.UnitY);

            Vector3 dir = Vector3.Zero;
            
            if(!isMidair)
            {
                if(Raylib.IsKeyDown(KeyboardKey.W)) dir += fwd;
                if(Raylib.IsKeyDown(KeyboardKey.S)) dir -= fwd;
                if(Raylib.IsKeyDown(KeyboardKey.D)) dir += right;
                if(Raylib.IsKeyDown(KeyboardKey.A)) dir -= right;

                Vector3 velocity = dir == Vector3.Zero ? Vector3.Zero : Vector3.Normalize(dir) * speed;

                Physics.SetVelocity(in cubeCollider, velocity);
            }
        }    
        Camera.Update(cube.Position);     
    }

}

