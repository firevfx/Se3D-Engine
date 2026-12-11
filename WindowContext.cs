using Silk.NET.Windowing;
using Silk.NET.Maths;
using Silk.NET.Input;
using Silk.NET.OpenGL;
using System.Numerics;
public class WindowContext
{
    public IWindow window { get; private set; }
    public BufferContextSetup BufferSetup { get; private set; }
    public int ScreenWidth { get; private set; }
    public int ScreenHeight { get; private set; }


    public WindowContext(string title, int initialScreenWidth, int initialScreenHeight)
    {
        ScreenWidth = initialScreenWidth;
        ScreenHeight = initialScreenHeight;
        WindowOptions options = WindowOptions.Default with 
        {
            Size = new Vector2D<int>(ScreenWidth, ScreenHeight),
            Title = title,
            FramesPerSecond = 60,
            UpdatesPerSecond = 60,
            VSync = false
        };


        BufferSetup = new BufferContextSetup();

        window = Window.Create(options);
    }

    public void Load()
    {
        BufferSetup.WindowContextSetup(window);
        SetupInput();

    }

    public void ClearBufferContext()
    {
        BufferSetup.Clear();
    }

    public void ResizeFrameBuffer(Vector2D<int> newSize)
    {
        if(newSize.X == 0 || newSize.Y == 0) return;
        ScreenWidth = newSize.X;
        ScreenHeight = newSize.Y;

        BufferSetup.FrameBufferResize(newSize); // scales up your objects accordingly and proportionally if your window resizes
    }

    public void Close()
    {
        BufferSetup.Dispose();
    }

    

    void KeyDown(IKeyboard keyboard, Key key, int keyCode) 
    {
        if (key == Key.Escape)
        {
        window.Close();
        }
    }

    void OnMouseMove(IMouse mouse, Vector2 position)
    { 
        Se3DInput.GetMouseDelta(position.X, position.Y);
    }

    public void SetupInput()
    {
        IInputContext inputContext = window.CreateInput();
        for(int i = 0; i < inputContext.Keyboards.Count; i++)
        {
            inputContext.Keyboards[i].KeyDown += KeyDown;
        }  
        for(int i = 0; i < inputContext.Mice.Count; i++)
        {
            inputContext.Mice[i].Cursor.CursorMode = CursorMode.Raw;
            inputContext.Mice[i].MouseMove += OnMouseMove;
        }  

        Se3DInput.SetupInput(inputContext);
    }


}