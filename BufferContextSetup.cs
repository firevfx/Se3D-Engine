using Silk.NET.Windowing;
using Silk.NET.Maths;
using System.Numerics;
using Silk.NET.OpenGL;

public class BufferContextSetup : IDisposable
{
    public GL gl { get; private set; } 
    public BufferContextSetup()
    {
        gl = null!;
    }

    public void FrameBufferResize(Vector2D<int> newSize)
    {
        gl.Viewport(newSize);
    }

    public void WindowContextSetup(IWindow window)
    {
        gl = window.CreateOpenGL();
        gl.Enable(EnableCap.Multisample); // enable multi-sampling to remove jagged lines
    }

    public void Clear()
    {
        gl.ClearColor(0.5f, 0.5f, 0.5f, 1.0f); // the color of your screen when your window is wiped;
        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit); // wipes the previous drawing and depth to display the previous line's color;
    }

    public void Dispose() => gl.Dispose();
}