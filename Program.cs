using Silk.NET.Windowing;
using Silk.NET.Maths;
using Silk.NET.OpenGL;

class se3dEngine
{
   public static void Main()
   {
      const int initialScreenWidth = 1280;
      const int initialScreenHeight = 720;

      WindowContext MainWindowContext = new WindowContext("Se3D Engine", initialScreenWidth, initialScreenHeight);
      Se3DScene? MainScene = null;
      
      IWindow Window = MainWindowContext.window;
       
      void OnLoad()
      {
         MainWindowContext.Load();
         /// define scene after the window context has loaded
         GL gl = MainWindowContext.BufferSetup.gl;
         MainScene = new Se3DScene(gl, initialScreenWidth, initialScreenHeight);
         MainScene.Load();
      }

      void OnUpdate(double deltaTime) /// CPU updates only, and anything that should be passed to the GPU (OnRender())
      {
         MainScene?.Update(deltaTime);
      }

      void OnRender(double deltaTime) // GPU-updates only such as rendering, lighting, etc.
      {
         MainWindowContext.ClearBufferContext();
         MainScene?.Render();
      }

      void OnFrameBufferResize(Vector2D<int> newSize)
      {
         MainWindowContext.ResizeFrameBuffer(newSize);
         MainScene?.Resize(newSize);
      }

      void OnWindowClosing()
      {
         MainScene?.Close();
         MainWindowContext.Close();
      }

      Window.Load += OnLoad;
      Window.Update += OnUpdate;
      Window.Render += OnRender;
      Window.FramebufferResize += OnFrameBufferResize;
      Window.Closing += OnWindowClosing;

      Window.Run();

   }
}