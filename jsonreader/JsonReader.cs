using System;
using System.IO;

public class JsonReader
{
    private static JsonReader _instance; 
    private static readonly string projectRoot =
        Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

    private JsonReader() { } // single instance

    public static JsonReader GetInstance() 
    {
        if (_instance == null)
            _instance = new JsonReader();

        return _instance;
    }

    public string Read(string directory, string file)
{
    string baseDir = AppContext.BaseDirectory;
    string path = Path.Combine(baseDir, directory, file);

    if (!File.Exists(path))
        throw new FileNotFoundException($"JSON file not found at: {Path.GetFullPath(path)}");

    return File.ReadAllText(path);
}

 public void Write(string directory, string file, string content)
    {
        string baseDir = AppContext.BaseDirectory;
        string dirPath = Path.Combine(baseDir, directory);
        Directory.CreateDirectory(dirPath);

        string path = Path.Combine(dirPath, file);
        File.WriteAllText(path, content);
    }
}

