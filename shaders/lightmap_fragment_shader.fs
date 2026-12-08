#version 330 core

in vec2 vUV0;
in vec2 vUV1;

uniform sampler2D baseTexture; 
uniform sampler2D lightmapTexture; 

out vec4 FragColor;

void main()
{
    vec4 baseColor = texture(baseTexture, vUV0);
    vec4 lightmapColor = texture(lightmapTexture, vUV1);

    //FragColor = vec4(vUV1, 0.0, 1.0);                           // test 1
    //FragColor = vec4(texture(lightmapTexture, vUV1).rgb, 1.0);  // test 2
    FragColor = baseColor * lightmapColor;
    //FragColor = vec4(baseColor.rgb * lightmapColor, baseColor.a);
}