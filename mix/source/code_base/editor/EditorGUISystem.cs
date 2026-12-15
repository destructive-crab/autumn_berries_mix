using destruct;
using destruct.debug;
using destruct.DI;
using destruct.imgui;
using destruct.scenes;
using Newtonsoft.Json;
using Raylib_cs;

namespace mix.code_base.editor;

public sealed class EditorGUISystem : IGUISystem
{
    public string DebugName() => nameof(EditorGUISystem);

    [Inject] private readonly EditorContext editorContext;
    [Inject] private readonly EditorScene editorScene;

    public async void DrawGUI()
    {
        deGUI.BeginContainer(0, 0, deGUI.ConW(), 60);
        {
            deGUI.TextCenter(editorContext.CurrentLevelFile, 30, Color.White);
            deGUI.BeginContainerCenter(deGUI.ConW() / 2, 30);
            {
                if (deGUI.ButtonWFull("Play", 30, 30))
                {
                    deGUI.EndGUI();
                    await Game.G<SceneSwitcher>().SwitchTo(new LevelScene(editorScene.ExportLevel()));
                    return;
                }
            }
            deGUI.EndContainer();
        }
        deGUI.EndContainer();
        
        deGUI.BeginContainer(20, 20, 200, deGUI.ConH());
        {
            deGUI.FillContainer(new (0,0,0,100));
            deGUI.TextXCenter("Tiles", 0, 20, Color.White);

            deGUI.YSpace(20);
            foreach (string tile in editorContext.Tiles())
            {
                if (deGUI.ButtonWFull(tile, deGUI.NextY(), 30))
                {
                    editorContext.SetCurrentTile(tile);
                }

                deGUI.ElementBorder();
                
                deGUI.YSpace(30);
            }
            
            if (deGUI.ButtonWFull("clear", deGUI.NextY(), 30))
            {
                editorScene.ClearLevel();
            }
        }
        deGUI.EndContainer();

        deGUI.BeginContainer(0, deGUI.ConH() - 50, deGUI.ConW(), 50);
        {
            deGUI.BeginContainerCenter(deGUI.ConW()/2, 50);
            {
                if (deGUI.Button("Save", 0, 0, deGUI.ConW() / 4 - 5, 40))
                {
                    string levelPath = editorContext.CurrentLevelFile;
                    if (string.IsNullOrEmpty(editorContext.CurrentLevelFile)) levelPath = EditorUTL.OpenSaveLevelDialog();
                    
                    if (!string.IsNullOrEmpty(levelPath))
                    {
                        string levelJson = editorScene.ExportLevelJson();
                        File.WriteAllText(levelPath, levelJson);
                        editorContext.SetEditingLevelFile(levelPath);
                    }
                }
                
                if (deGUI.Button("Save As", deGUI.NextX(), 0, deGUI.ConW() / 4 - 5, 40))
                {
                    string levelPath = EditorUTL.OpenSaveLevelDialog();
                    
                    if (!string.IsNullOrEmpty(levelPath))
                    {
                        string levelJson = editorScene.ExportLevelJson();
                        File.WriteAllText(levelPath, levelJson);
                        editorContext.SetEditingLevelFile(levelPath);
                    }
                }
                deGUI.XSpace(10);
                if (deGUI.Button("Open", deGUI.NextX(), 0, deGUI.ConW() / 2 - 5, 40))
                {
                    string levelPath = EditorUTL.ShowOpenLevelDialog();
                    if (!string.IsNullOrEmpty(levelPath))
                    {
                        string levelJson = File.ReadAllText(levelPath);
    
                        Level? level = JsonConvert.DeserializeObject<Level?>(levelJson);
                        
                        if (level == null) LGR.PERR("Invalid file was opened");
                        else               editorScene.ImportLevel(level.Value);
                        
                        editorContext.SetEditingLevelFile(levelPath);
                    }
                }
            }
            deGUI.EndContainer();
        }
        deGUI.EndContainer();
    }
}