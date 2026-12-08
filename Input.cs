using Silk.NET.Input;
using System.Numerics;


public static class Se3DInput
{
    public static double lastX;
    public static double lastY;

    public static double currentX;
    public static double currentY;

    public static bool firstMouse;

    public static Vector2 accumDelta;

    public static IInputContext? inputContext;

    internal static void SetupInput(IInputContext _inputContext)
    {
        firstMouse = true;
        inputContext = _inputContext;
    }

    internal static void GetMouseDelta(double xPos, double yPos)
    {
        currentX = xPos;
        currentY = yPos;
        if(firstMouse) /// To prevent snapping if the mouse first touches the window.
        {
            lastX = currentX;
            lastY = currentY;
            firstMouse = false;
        }

        float xAccum = (float)(xPos - lastX);
        float yAccum = (float)(yPos - lastY);

        accumDelta += new Vector2(xAccum, yAccum);
        lastX = xPos;
        lastY = yPos; 
    }
    
    
    public static Vector2 GetMouseDelta()
    {
        Vector2 delta = accumDelta;
        accumDelta = Vector2.Zero;
        return delta;
    }


    public static bool IsKeyDown(Key key)
    {
        return inputContext.Keyboards != null && inputContext.Keyboards[0].IsKeyPressed(key);
    }
}