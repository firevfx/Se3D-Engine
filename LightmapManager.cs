using System.Text;
using Silk.NET.OpenGL;
using StbImageSharp;

public class LightmapImageContext
{
    public uint lightmapTexID { get; private set; }

    public int lightmapUnit = 4;

    public GL gl;

    public string lightmapPath { get; private set; }

    public LightmapImageContext(GL _gl, string path)
    {
        gl = _gl;
        lightmapPath = path;
        LoadLightmapImage();
    }

    public void LoadLightmapImage()
    {
        uint lightmapID = gl.GenTexture();

        gl.ActiveTexture(TextureUnit.Texture0 + lightmapUnit);
        gl.BindTexture(TextureTarget.Texture2D, lightmapID);

        ReadOnlySpan<byte> lightmapData;
        uint width;
        uint height;
        using (var stream = File.OpenRead(lightmapPath))
        {
            ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
            lightmapData = image.Data.AsSpan();
            width = (uint)image.Width;
            height = (uint)image.Height;
        }

        gl.TexImage2D(
            TextureTarget.Texture2D, 
            0,
            InternalFormat.Srgb8Alpha8,
            width,
            height,
            0, // leftover
            PixelFormat.Rgba,
            PixelType.UnsignedByte,
            lightmapData
        );

        gl.TextureParameter(lightmapID, TextureParameterName.TextureWrapS, (int)Silk.NET.OpenGL.TextureWrapMode.ClampToEdge);
        gl.TextureParameter(lightmapID, TextureParameterName.TextureWrapT, (int)Silk.NET.OpenGL.TextureWrapMode.ClampToEdge);

        gl.TextureParameter(lightmapID, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        gl.TextureParameter(lightmapID, TextureParameterName.TextureMagFilter, (int) TextureMinFilter.Linear);

        lightmapTexID = lightmapID;

        gl.ActiveTexture(TextureUnit.Texture0);
        Console.WriteLine($"Lightmap: id={lightmapID}, {width}x{height}, unit={lightmapUnit}");
    }

}