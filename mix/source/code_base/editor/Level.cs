using Newtonsoft.Json;

namespace mix.code_base.editor;

public struct Level
{
    public int Width;
    public int Height;

    public string[][] Tiles;

    public Level(int width, int height, string[][] tiles)
    {
        Width = width;
        Height = height;
        Tiles = tiles;
    }

    public static bool From(string levelPath, out Level level)
    {
        if (levelPath.StartsWith("assets/"))
        {
            levelPath = Path.Combine(AppContext.BaseDirectory, levelPath);
        }
        string levelJson = File.ReadAllText(levelPath);

        Level? deserializedObject = JsonConvert.DeserializeObject<Level?>(levelJson);
        level = deserializedObject.Value;

        return deserializedObject != null;
    }
}