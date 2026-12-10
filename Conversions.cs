using System.Numerics;
using System.Collections.Generic;

public static class Conversions
{
    public static (float, Vector3) QuatToAxisInfo(Quaternion q)
    {
        float clampedW = Math.Clamp(q.W, -1.0f, 1.0f);
        float halfRotAngle = MathF.Acos(clampedW);
        float rotAngle = halfRotAngle * 2.0f;

        float rotAngleDeg = rotAngle * (180.0f / MathF.PI);

        Vector3 axis = new Vector3(q.X, q.Y, q.Z);

        float lengthSq =  axis.LengthSquared();

        if(lengthSq < 0.0001f)
        {
            return (rotAngleDeg, Vector3.UnitX);
        }
        
        return (rotAngleDeg, axis / MathF.Sqrt(lengthSq));

    }


    public static Matrix4x4 ConvertToMatrix(in Vector3 pos, in Quaternion rotation, in Vector3 scale)
    {
        Matrix4x4 m;

        float x2 = rotation.X + rotation.X; float y2 = rotation.Y + rotation.Y; float z2 = rotation.Z + rotation.Z;
        float wx2 = rotation.W * x2; float wy2 = rotation.W * y2; float wz2 = rotation.W * z2;
        float xx2 = rotation.X * x2; float xy2 = rotation.X * y2; float xz2 = rotation.X * z2;
        float yy2 = rotation.Y * y2; float yz2 = rotation.Y * z2; float zz2 = rotation.Z * z2;

        m.M11 = (1.0f - (yy2 + zz2)) * scale.X;
        m.M12 = (xy2 + wz2) * scale.X;
        m.M13 = (xz2 - wy2) * scale.X;
        m.M14 = 0.0f;

        m.M21 = (xy2 - wz2) * scale.Y;
        m.M22 = (1.0f - (xx2 + zz2)) * scale.Y;
        m.M23 = (yz2 + wx2) * scale.Y;
        m.M24 = 0.0f;

        m.M31 = (xz2 + wy2) * scale.Z;
        m.M32 = (yz2 - wx2) * scale.Z;
        m.M33 = (1.0f - (xx2 + yy2)) * scale.Z;
        m.M34 = 0.0f;

        m.M41 = pos.X;
        m.M42 = pos.Y;
        m.M43 = pos.Z;
        m.M44 = 1.0f;

        return m;
    }

    public static Vector3 GetMatrixScale(in Matrix4x4 m)
    {
        Vector3 scale = new Vector3(
            new Vector3(m.M11, m.M12, m.M13).Length(),
            new Vector3(m.M21, m.M22, m.M23).Length(),
            new Vector3(m.M31, m.M32, m.M33).Length());
        return scale;
    }

    public static Matrix4x4 ConvertToTransposedMatrix(in Vector3 pos, in Quaternion rotation, in Vector3 scale)
    {
        Matrix4x4 m;

        float x2 = rotation.X + rotation.X; float y2 = rotation.Y + rotation.Y; float z2 = rotation.Z + rotation.Z;
        float wx2 = rotation.W * x2; float wy2 = rotation.W * y2; float wz2 = rotation.W * z2;
        float xx2 = rotation.X * x2; float xy2 = rotation.X * y2; float xz2 = rotation.X * z2;
        float yy2 = rotation.Y * y2; float yz2 = rotation.Y * z2; float zz2 = rotation.Z * z2;

        m.M11 = (1.0f - (yy2 + zz2)) * scale.X;
        m.M21 = (xy2 + wz2) * scale.X;
        m.M31 = (xz2 - wy2) * scale.X;
        m.M41 = 0.0f;

        m.M12 = (xy2 - wz2) * scale.Y;
        m.M22 = (1.0f - (xx2 + zz2)) * scale.Y;
        m.M32 = (yz2 + wx2) * scale.Y;
        m.M42 = 0.0f;

        m.M13 = (xz2 + wy2) * scale.Z;
        m.M23 = (yz2 - wx2) * scale.Z;
        m.M33 = (1.0f - (xx2 + yy2)) * scale.Z;
        m.M43 = 0.0f;

        m.M14 = pos.X;
        m.M24 = pos.Y;
        m.M34 = pos.Z;
        m.M44 = 1.0f;

        return m;
    }

    public static float ToRadians(float num)
    {
        return num * (MathF.PI / 180.0f);
    }



    public static int FindIndex<T>(IReadOnlyList<T> list, Func <T, bool> match)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (match(list[i])) return i;
        }
        return -1;
    }
}