using Silk.NET.Input;
using System.Numerics;


internal static class Se3DInput
{
    static double lastX;
    static double lastY;

    static bool firstMouse;
    static float sensitivity;

    internal static void SetupInput(float sens)
    {
        firstMouse = true;
        sensitivity = sens;
    }
    
    
    internal static Vector2 GetMouseDelta(double xPos, double yPos)
    {
        if(firstMouse) /// To prevent snapping if the mouse first touches the window.
        {
            lastX = xPos;
            lastY = yPos;
            firstMouse = false;
        }

        float xOffset = (float)(xPos - lastX);
        float yOffset = (float)(yPos - lastY);
        lastX = xPos;
        lastY = yPos;

        xOffset *= sensitivity;
        yOffset *= sensitivity;
        return new Vector2(xOffset, yOffset);
    }
}