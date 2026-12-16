
public sealed class BufferArray<T> where T : unmanaged
{
    public T[] MainBuffer;
    public int BufferTracker = 0;

    public BufferArray(int alloc)
    {
        MainBuffer = new T[alloc];
    }

    public Span<T> GetAllFromBuffer()
    {
        return new Span<T>(
            MainBuffer,
            0,
            BufferTracker
        );
    }

    public void AddToBuffer(in T slice)
    {
        MainBuffer[BufferTracker++] = slice;
    }

    public Span<T> GetFromBuffer(int start, int count)
    {
        return new Span<T>(
            MainBuffer,
            start,
            count
        );
    }
}