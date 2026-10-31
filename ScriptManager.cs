using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

public interface Se3DScript
{
    void Start() { }
    void Update(float deltaTime) { }

}

public static class Se3DScriptManager
{
    private static readonly List<Se3DScript> _scriptsTempList = new List<Se3DScript>();
    private static Se3DScript[] _scriptsArray = Array.Empty<Se3DScript>();
    public static IReadOnlyList<Se3DScript> _mainScripts => _scriptsArray;

    public static void LoadScripts()
    {
        string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scripts");
        string dllPath = Path.Combine(folderPath, "Se3DScripts.dll");

        if(!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
        if(!File.Exists(dllPath)) return;

        // loads the compiled  Se3DScripts.dll into memory
        Assembly assembly = Assembly.LoadFrom(dllPath);

        // Scans for any class in that .dll, removing raw interfaces and abstract classes
        var scriptTypes = assembly.GetTypes()
            .Where(t => typeof(Se3DScript).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
        
        foreach (var type in scriptTypes)
        {
            // checks if type is of type Se3DScript
            if(Activator.CreateInstance(type) is Se3DScript script)
            {
                _scriptsTempList.Add(script);
            }
        }

        // scriptsArray equals the _scripts list converted to an array
        _scriptsArray = _scriptsTempList.ToArray();
    }

    public static void StartScripts()
    {
        foreach(var script in _scriptsArray)
        {
            script.Start();
        }
    }

    public static void UpdateScripts(float deltaTime)
    {
        foreach(var script in _scriptsArray)
        {
            script.Update(deltaTime);
        }
    }

}


