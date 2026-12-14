using destruct.debug;
using destruct.DI;
using destruct.imgui;
using destruct.scenes;
using Raylib_cs;

namespace mix.code_base.editor;

public sealed class EditorGUISystem : IGUISystem
{
    public string DebugName() => nameof(EditorGUISystem);

    [Inject] private readonly EditorContext editorContext;

    public void DrawGUI()
    {
        deGUI.BeginContainer(0, 0, 200, deGUI.ConH());
        {
            deGUI.FillContainer(new (0,0,0,100));
            deGUI.TextXCenter("Tiles", 0, 20, Color.White);

            foreach (string tile in editorContext.Tiles())
            {
                if (deGUI.ButtonWFull(tile, deGUI.NextY(), 40))
                {
                    editorContext.SetCurrentTile(tile);
                }
            }
        }
    }
}