#version 330 core

out vec4 FragColor;
//in vec4 vertexColor;
in vec2 vUV0;

uniform sampler2D baseTexture;

void main()
{
    FragColor = texture(baseTexture, vUV0);
}

