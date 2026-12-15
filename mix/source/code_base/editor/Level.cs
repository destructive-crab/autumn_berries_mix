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
}