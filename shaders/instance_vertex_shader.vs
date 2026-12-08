#version 330 core

/// vertex attribute layouts. It goes Position, Normal, Texcoords0, Texcoords 1 as per the vertex struct
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aNormal;
layout (location = 2) in vec2 aUV0;
layout (location = 3) in vec2 aUV1;
layout (location = 4) in mat4 instanceTransform;

uniform mat4 projection;
uniform mat4 view;

out vec4 vertexColor;
out vec2 vUV0;
out vec2 vUV1;

void main()
{
    vUV0 = aUV0;
    vUV1 = aUV1;
    gl_Position = (projection * view * instanceTransform) * vec4(aPos, 1.0);
    vertexColor = vec4(0.5, 0.0, 0.0, 1.0);
}