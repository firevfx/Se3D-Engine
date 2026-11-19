using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

public struct Se3DSystems
{
    public Se3DPhysicsWorld PhysicsWorld;
    public ThirdPersonCamera Camera;
}

public interface Se3DScriptDefinition
{
    
    void Start() { }
    void Update(float deltaTime) { }
    void InitSystems(Se3DSystems systems) { }

}

public class Se3DScriptManager
{
    private readonly List<Se3DScriptDefinition> _scriptsTempList = new List<Se3DScriptDefinition>();
    private Se3DScriptDefinition[] _scriptsArray = Array.Empty<Se3DScriptDefinition>();
    public IReadOnlyList<Se3DScriptDefinition> _mainScripts => _scriptsArray;

    public void LoadScripts(Se3DSystems systems)
    {
        string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scripts");
        string dllPath = Path.Combine(folderPath, "Se3DScripts.dll");

        if(!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
        if(!File.Exists(dllPath)) return;

        // loads the compiled  Se3DScripts.dll into memory
        Assembly assembly = Assembly.LoadFrom(dllPath);

        // Scans for any class in that .dll, removing raw interfaces and abstract classes
        var scriptTypes = assembly.GetTypes()
            .Where(t => typeof(Se3DScriptDefinition).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
        
        foreach (var type in scriptTypes)
        {
            // checks if type is of type Se3DScriptDefinition
            if(Activator.CreateInstance(type) is Se3DScriptDefinition script)
            {
                _scriptsTempList.Add(script);
                script.InitSystems(systems);

            }
        }

        // scriptsArray equals the _scripts list converted to an array
        _scriptsArray = _scriptsTempList.ToArray();
    }

    public void StartScripts()
    {
        foreach(var script in _scriptsArray)
        {
            script.Start();
        }
    }

    public void UpdateScripts(float deltaTime)
    {
        foreach(var script in _scriptsArray)
        {
            script.Update(deltaTime);
        }
    }

}


