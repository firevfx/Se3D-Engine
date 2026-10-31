#version 330

in vec2 fragTexCoord;
in vec2 fragTexCoord2;
in vec4 fragColor;

uniform sampler2D texture0; // base color, UV0
uniform sampler2D texture6; // lightmap, UV1, height slot
uniform vec4 colDiffuse;

out vec4 finalColor;

void main()
{
    vec4 baseColor = texture(texture0, fragTexCoord);
    vec4 lightmapColor = texture(texture6, fragTexCoord2);
    finalColor = baseColor * lightmapColor * colDiffuse * fragColor;
}