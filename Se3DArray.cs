/// Don't ask why I did this, it's so micro, but I'll just leave it here and probably not delete it.
//// I KNOW this provides almost no difference right now in terms of performance. 
/// But it's already in a bit of my code and really helps flatten multi-jump arrays into single names so I don't have to type as much
/// And no bounds check... I guess, even though no difference yet for it. 


using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public readonly ref struct Se3DArray<T>
{
    private readonly ReadOnlySpan<T> span;
    public Se3DArray(ReadOnlySpan<T> _span)
    {
        span = _span;

    }

    public ref readonly T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
        #if DEBUG
            if((uint)index >= (uint)span.Length)
            {
                ThrowIndexOutOfRangeException();
            }
        #endif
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