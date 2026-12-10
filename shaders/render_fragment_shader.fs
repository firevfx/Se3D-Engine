#version 330 core

out vec4 FragColor;
in vec2 vUV0;
in vec3 normal;
in vec3 FragPos;

uniform sampler2D baseTexture;
uniform vec3 lightPos;
uniform vec3 viewPos;

vec3 blinnPhong()
{
    vec4 lightColor = vec4(1.0, 1.0, 1.0, 1.0); // white
    float ambientStrength = 0.075;
    vec3 ambient = ambientStrength * lightColor.rgb;
    vec3 norm = normalize(normal);
    vec3 lightDir = normalize(lightPos - FragPos);
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 diffuse = diff * lightColor.rgb;
    vec3 objectColor = texture(baseTexture, vUV0).rgb;

    float specularStrength = 1.0;
    vec3 viewDir = normalize(viewPos - FragPos);

    /// negate lightDir because "reflect" expects from light source to fragment, but we have it the other way around based on lightDir
    vec3 reflectDir = reflect(-lightDir, norm); 

    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 128);
    vec3 specular = specularStrength * spec * lightColor.rgb;

    vec3 result = (ambient + diffuse + specular) * objectColor;
    return result;
}

void main()
{
    //blinn phong. Has ambient, diffuse, and specular
    vec3 result = blinnPhong();
    FragColor = vec4(result, 1.0);
    //FragColor = texture(baseTexture, vUV0);
}

 