using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public readonly ref struct Se3DPoolComponent<T>
{
    private readonly ReadOnlySpan<T> span;

    public Se3DPoolComponent(ReadOnlySpan<T> _span)
    {
        span = _span;

    }

    public ref readonly T this[int index]
    {

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
           // if ((uint)index >= (uint)span.Length)
           // {
                //ThrowIndexOutOfRangeException();
           // }


            ref T spanRef = ref MemoryMarshal.GetReference(span);
            return ref Unsafe.Add(ref spanRef, index);
        }
    
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowIndexOutOfRangeException()
    {
        throw new IndexOutOfRangeException("Index was outside the bounds of Se3DPoolComponent.");
    }

    public int Length => span.Length;
}