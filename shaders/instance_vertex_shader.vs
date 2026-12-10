#version 330 core

/// vertex attribute layouts. It goes Position, Normal, Texcoords0, Texcoords 1 as per the vertex struct
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aNormal;
layout (location = 2) in vec2 aUV0;
layout (location = 3) in vec2 aUV1;
layout (location = 4) in mat4 instanceTransform;

out vec2 vUV0;
out vec2 vUV1;

out vec3 normal;
out vec3 FragPos;

uniform mat4 projection;
uniform mat4 view;

void main()
{
    vUV0 = aUV0;
    vUV1 = aUV1;
    gl_Position = (projection * view * instanceTransform) * vec4(aPos, 1.0);

    FragPos = vec3(instanceTransform * vec4(aPos, 1.0));

    // note: Inverse is taxing for shaders so if possible, calculate normal matrix on the CPU and then pass it in as a uniform.
    normal = mat3(transpose(inverse(instanceTransform))) * aNormal;
}
    