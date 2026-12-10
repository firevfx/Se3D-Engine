using System.Numerics;
using SharpGLTF.Schema2;
using StbImageSharp;
using Silk.NET.OpenGL;


public static class MaterialParsing
{
    private static readonly Dictionary<string, int> TextureChannels = new()
    {
        ["BaseColor"] = 0,
        ["Normal"] = 1,
        ["Emissive"] = 2,
        ["Occlusion"] = 3
    };

    public static unsafe int ParseAndSetupMaterial(in SharpGLTF.Schema2.MeshPrimitive prim, RenderBuffer renderBuffer)
    {
        var gl = renderBuffer.gl;
        var originalMaterial = prim.Material;
        if(originalMaterial == null)
        {
            return 0;
        }
    
        bool texturesExist = false;

        int[] slots = new int[TextureChannels.Count];

        foreach(var (channelName, unit) in TextureChannels)
        {
            var channel = originalMaterial.FindChannel(channelName);

            if (!channel.HasValue) continue;

            var channelTex = channel.Value.Texture;

            if (channelTex == null && channelName != "BaseColor") continue; /// FOR NOW IT ONLY DOES ALBEDO

            byte[] imageOrColorBytes = Array.Empty<byte>();
            bool isImage = default;

            

            //// NOTE: Just for now solid colors will be as a texture to remove shader branching or "isColor" checks, that way it can simply do the math with textures only'
            /// This costs little
            
            if(channelTex == null)
            {
                if(channelName == "BaseColor") /// Does this only for base color for now
                {
                    Vector4 colorP = channel.Value.Parameter;
                    byte X = SRGBtoByte(colorP.X); // R
                    byte Y = SRGBtoByte(colorP.Y); // G
                    byte Z = SRGBtoByte(colorP.Z); // B
                    byte A = (byte)(Math.Clamp(colorP.W, 0f, 1f) * 255f + 0.5f); // A
                    imageOrColorBytes = new byte[] { X, Y, Z, A };    
                    isImage = false;   
                }
            }
            else
            {
                SharpGLTF.Schema2.Image channelImage = channelTex.PrimaryImage;
                string ext = channelImage.Content.MimeType == "image/jpeg" ? ".jpg" : ".png";
                imageOrColorBytes = channelImage.Content.Content.ToArray();
                isImage = true;
            }
                /// Load Image
            string key = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(imageOrColorBytes));
                /// Searches for duplicate texture
            int foundTex = MaterialManager.FindTextureByHash(key);

            int finalTexSlot;

            if(foundTex != -1)
            {
                finalTexSlot = foundTex;
            }
            else
            {
                /// Finds a free slot to put the texture
                int freeTexSlot = MaterialManager.FindFreeTextureSlot();
                if(freeTexSlot == -1) throw new Exception("Out of texture slots");

                uint newTexID = gl.GenTexture(); /// ID


                gl.ActiveTexture(TextureUnit.Texture0 + unit); /// picks the right slot for this channel
                gl.BindTexture(TextureTarget.Texture2D, newTexID);

                ReadOnlySpan<byte> pixelData;
                uint width;
                uint height;

                /// checks whether its an image or solid color
                if(isImage)
                {
                    ImageResult image = ImageResult.FromMemory(imageOrColorBytes, ColorComponents.RedGreenBlueAlpha);
                    width = (uint)image.Width;
                    height = (uint)image.Height;
                    pixelData = image.Data.AsSpan();
                }   
                else
                {
                    /// If its a solid color, make it a 1x1 texture;
                    width = 1;
                    height = 1;
                    pixelData = imageOrColorBytes;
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
                    pixelData
                );

                /// repeats the image if off range. Standard behavior. S and T represent X and Y
                gl.TextureParameter(newTexID, TextureParameterName.TextureWrapS, (int)Silk.NET.OpenGL.TextureWrapMode.Repeat);
                gl.TextureParameter(newTexID, TextureParameterName.TextureWrapT, (int)Silk.NET.OpenGL.TextureWrapMode.Repeat);

                /// Min is for textures reducing in size, Mag is for increasing in size.
                gl.TextureParameter(newTexID, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
                gl.TextureParameter(newTexID, TextureParameterName.TextureMagFilter, (int) TextureMinFilter.Linear);

                /// Generates a mipmap for this texture, basically allowing it to dynamically scale in resolution depending on distance
                gl.GenerateMipmap(TextureTarget.Texture2D);

                gl.BindTexture(TextureTarget.Texture2D, newTexID);

                MaterialManager.AddTextureIDToManager(newTexID, freeTexSlot); 
                MaterialManager.AddHashedImageBytes(key, freeTexSlot);

                finalTexSlot = freeTexSlot;

            }
            
            int unitSlot = TextureChannels[channelName];
            slots[unitSlot] = finalTexSlot;
        }

        int albedoSlot = slots[TextureChannels["BaseColor"]];
        int normalSlot = slots[TextureChannels["Normal"]];
        int emissiveSlot = slots[TextureChannels["Emissive"]];
 
        MaterialEntity mat = new MaterialEntity(albedoSlot, normalSlot, emissiveSlot);

        //// Checks if the material exists
        int foundMatIndex = MaterialManager.FindExistingMaterial(ref mat);

        int finalMatIndex;

        if(foundMatIndex != -1)
        {
            finalMatIndex = foundMatIndex;
        }
        else
        {
            /// INSTEAD finds a free slot for a new material
            int freeMatSlot = MaterialManager.FindFreeMaterialSlot();
            if(freeMatSlot == -1) throw new Exception("Out of material slots");
            MaterialManager.AddMaterialEntity(mat, freeMatSlot);
            finalMatIndex = freeMatSlot;
        }

        return finalMatIndex;     
    }

    public static byte SRGBtoByte(float linear)
    {
        linear = Math.Clamp(linear, 0f, 1f);
        float s = linear <= 0.0031308f ? 12.92f * linear : 1.055f * MathF.Pow(linear, 1f / 2.4f) - 0.055f;
        return (byte)(s * 255f + 0.5f);
    }

    public static void InitializeDefaultMaterial(GL gl)
    {
        byte[] whiteTextureBytes = {255, 255, 255, 255};
        uint id = gl.GenTexture();
        uint width = 1;
        uint height = 1;
        
        gl.ActiveTexture(TextureUnit.Texture0);

        gl.BindTexture(TextureTarget.Texture2D, id);
        gl.TexImage2D(
        TextureTarget.Texture2D, 
            0,
            InternalFormat.Srgb8Alpha8,
            width,
            height,
            0, // leftover
            PixelFormat.Rgba,
            PixelType.UnsignedByte,
            whiteTextureBytes.AsSpan()
        );

        /// repeats the image if off range. Standard behavior. S and T represent X and Y
        gl.TextureParameter(id, TextureParameterName.TextureWrapS, (int)Silk.NET.OpenGL.TextureWrapMode.Repeat);
        gl.TextureParameter(id, TextureParameterName.TextureWrapT, (int)Silk.NET.OpenGL.TextureWrapMode.Repeat);

        /// Min is for textures reducing in size, Mag is for increasing in size.
        gl.TextureParameter(id, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
        gl.TextureParameter(id, TextureParameterName.TextureMagFilter, (int) TextureMinFilter.Linear);

        /// Generates a mipmap for this texture, basically allowing it to dynamically scale in resolution depending on distance

        gl.BindTexture(TextureTarget.Texture2D, id);

        MaterialManager.InitializeDefaultMaterialSlot(id);
    }

}


