#version 330

in vec2 fragTexCoord;
in vec2 fragTexCoord2;

uniform sampler2D baseTexture; 
uniform sampler2D lightMapTexture; 

out vec4 finalColor;

void main()
{
    vec4 baseColor = texture(baseTexture, fragTexCoord);
    vec4 lightmapColor = texture(lightMapTexture, fragTexCoord2);
    finalColor = baseColor * lightmapColor;
}