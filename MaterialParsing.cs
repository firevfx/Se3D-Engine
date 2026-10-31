using System.Numerics;
using Raylib_cs;
using SharpGLTF.Schema2;


public static class MaterialParsing
{
    private static readonly (string Channel, MaterialMapIndex Map)[] TextureChannels =
    {
        ("BaseColor",         MaterialMapIndex.Albedo),
        ("Normal",            MaterialMapIndex.Normal),
        ("Emissive",          MaterialMapIndex.Emission),
        ("Occlusion",         MaterialMapIndex.Occlusion), 
    };

    public static unsafe int ParseAndSetupMaterial(in SharpGLTF.Schema2.MeshPrimitive prim)
    {
        var originalMaterial = prim.Material;
        if(originalMaterial == null)
        {
            return 0;
        }
        
        int[] slots = new int[11]; /// Amount of channels it has is 11 I think, I'll verify this later

        Raylib_cs.Color tint = Raylib_cs.Color.White; /// sets it to white first 
        
        bool texturesExist = false;

        foreach(var (channelName, mapIndex) in TextureChannels)
        {
            var channel = originalMaterial.FindChannel(channelName);

            if (!channel.HasValue) continue;

            var channelTex = channel.Value.Texture;
            
            if(channelTex == null)
            {
                if(channelName == "BaseColor") /// Does this only for base color for now
                {
                    Vector4 colorP = channel.Value.Parameter;
                    tint = new Raylib_cs.Color(
                        SRGBtoByte(colorP.X),     // red
                        SRGBtoByte(colorP.Y),     // green
                        SRGBtoByte(colorP.Z),     // blue
                        (byte)(Math.Clamp(colorP.W, 0f, 1f) * 255f + 0.5f));
                }
            }
            else
            {
                Texture2D rayTex = new Texture2D(); // Sets up the variable beforehand

                SharpGLTF.Schema2.Image channelImage = channelTex.PrimaryImage;

                string ext = channelImage.Content.MimeType == "image/jpeg" ? ".jpg" : ".png";
                byte[] imageBytes = channelImage.Content.Content.ToArray();

                /// Load Image
                string imageKey = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(imageBytes));

                /// Searches for duplicate texture
                int foundTex = MaterialManager.FindTextureByHash(imageKey);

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

                    Raylib_cs.Image rayImage = Raylib.LoadImageFromMemory(ext, imageBytes);
                    rayTex = Raylib.LoadTextureFromImage(rayImage);
                    Raylib.UnloadImage(rayImage);

                    MaterialManager.AddTextureToManager(ref rayTex, freeTexSlot); 
                    MaterialManager.AddHashedImageBytes(imageKey, freeTexSlot);

                    finalTexSlot = freeTexSlot;
                }

                texturesExist = true; // textures do in fact exist

                slots[(int)mapIndex] = finalTexSlot;
            }
            
        }

        bool isWhite = tint.R == 255 && tint.G == 255 && tint.B == 255 && tint.A == 255; /// Checks if tint is white

        if(!texturesExist && isWhite) return 0; // checks if no textures exist AND the tint is white, indicating a fully blank material

        int albedo = slots[(int)MaterialMapIndex.Albedo];
        int normal = slots[(int)MaterialMapIndex.Normal];
        int emissive = slots[(int)MaterialMapIndex.Emission];

        Raylib_cs.Color colorKey;
        if (albedo == 0)
            colorKey = tint;     // no albedo texture
        else
            colorKey = Raylib_cs.Color.White;

        MaterialEntity mat = new MaterialEntity(albedo, normal, emissive, colorKey);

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

            Raylib_cs.Material raylibMat = Raylib.LoadMaterialDefault(); // Set it to default first


            //// Assigns the material these texture channels
            for(int m = 0; m < slots.Length; m++)
            {
                if(slots[m] > 0) /// Checks if the slot is greater than 0, aka not the white texture
                {
                    Raylib.SetMaterialTexture(ref raylibMat, (MaterialMapIndex)m, MaterialManager._texs[slots[m]]);
                }
            }
            
            if(slots[(int)MaterialMapIndex.Albedo] == 0 && !isWhite) /// Makes sure to check it isnt white as it defaults to white anyway
                raylibMat.Maps[(int)MaterialMapIndex.Albedo].Color = tint;
            
            MaterialManager.AddMaterialToManager(ref raylibMat, freeMatSlot);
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
}


