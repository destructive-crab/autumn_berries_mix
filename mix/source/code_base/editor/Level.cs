using Newtonsoft.Json;

namespace destruct.editor;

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
        string levelJson = File.ReadAllText(levelPath);

        Level? deserializedObject = JsonConvert.DeserializeObject<Level?>(levelJson);
        level = deserializedObject.Value;

        return deserializedObject != null;
    }
}