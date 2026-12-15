using destruct.assets;
using destruct.debug;

namespace mix.code_base.editor;

public sealed class EditorContext
{
    public enum EditorMode
    {
        Brush
    }
    
    private readonly Dictionary<string, TextureFragment> tilePreviews = new();

    public IEnumerable<string> Tiles()               => tilePreviews.Keys;
    public TextureFragment GetPreview(string tileId) => tilePreviews[tileId];
    
    public string CurrentSelectedTile { get; private set; }
    
    public EditorMode CurrentMode { get; set; }

    public string CurrentLevelFile { get; private set; }

    public void AddTile(string id, TextureFragment previewTexture)
    {
        tilePreviews.Add(id, previewTexture);
    }

    public void SetCurrentTile(string tile)
    {
        if (!tilePreviews.ContainsKey(tile))
        {
            LGR.PERR($"No tile with id {tile} was registered in editor context");
            return;
        }
        CurrentSelectedTile = tile;
    }

    public void SetEditingLevelFile(string path)
    {
        if (!File.Exists(path)) LGR.PERR("Cannot set level file that not exist");

        CurrentLevelFile = path;
    }
}