using Silk.NET.Input;
using System.Numerics;


public static class Se3DInput
{
    public static double lastX;
    public static double lastY;

    public static double currentX;
    public static double currentY;

    public static bool firstMouse;

    public static IInputContext inputContext;

    internal static void SetupInput(IInputContext _inputContext)
    {
        firstMouse = true;
        inputContext = _inputContext;
    }

    internal static Vector2 GetMouseDelta(double xPos, double yPos, float sensitivity)
    {
        currentX = xPos;
        currentY = yPos;
        if(firstMouse) /// To prevent snapping if the mouse first touches the window.
        {
            lastX = currentX;
            lastY = currentY;
            firstMouse = false;
        }

        float xOffset = (float)(currentX - lastX);
        float yOffset = (float)(currentY - lastY);
        lastX = currentX;
        lastY = currentY; 

        xOffset *= sensitivity;
        yOffset *= sensitivity;

        return new Vector2(xOffset, yOffset);
    }
    
    
    public static Vector2 GetMouseDelta()
    {
        if(firstMouse) /// To prevent snapping if the mouse first touches the window.
        {
            lastX = currentX;
            lastY = currentY;
            firstMouse = false;
        }

        float xOffset = (float)(currentX - lastX);
        float yOffset = (float)(currentY - lastY);
        lastX = currentX;
        lastY = currentY; 

        return new Vector2(xOffset, yOffset);
    }


    public static bool IsKeyDown(Key key)
    {
        return inputContext.Keyboards != null && inputContext.Keyboards[0].IsKeyPressed(key);
    }
}