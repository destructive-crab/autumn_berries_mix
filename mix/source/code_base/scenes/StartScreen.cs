using destruct;
using destruct.assets;
using destruct.debug;
using destruct.DI;
using destruct.imgui;
using destruct.editor;
using Raylib_cs;

namespace destruct;

public sealed class StartScreen : Scene, IDependenciesProvider
{
    public override IDependenciesProvider[] GetProviders() 
        => [this];

    protected override void OnSceneLoaded()
    {
        LGR.PM("FONT LOADED");
        deGUI.Font = Assets.Fonts.Load(GUIAssets.MainFont);
        LGR.PM("FONT LOADED");
        deGUI.NewStyle()
            .ImportBorder(8, GUIAssets.Border)
            .SetDefaultButtonIdleColor(Color.Gray)
            .SetDefaultButtonHoveredColor(Color.White)
            .SetDefaultButtonPressedColor(Color.Gray);
    }

    public override async void Renderer()
    {
        deGUI.BeginGUI();
        {
            deGUI.FillContainer(Color.Magenta);
            deGUI.BeginContainerCenter(deGUI.ConW()/3 * 2, deGUI.ConH()/3 * 2);
            {
                deGUI.FillContainer(Color.Purple);
                
                int buttonH = 30;

                deGUI.BeginMarginContainerX(30);
                {
                    deGUI.TextXCenter("AUTUMN BERRIES MIX", deGUI.RelativeCenterY()-80, 30, Color.Black);
                    
                    var startPressed = deGUI.ButtonWFull("Start", deGUI.CenteredYFor(buttonH), buttonH);
                    
                    if (startPressed)
                    {
                        deGUI.EndGUI();
                        Level.From("assets/levels/first_level.json", out var level);
                        await Game.G<SceneSwitcher>().SwitchTo(new LevelScene(level));
                        return;
                    }
                    
                    deGUI.ElementBorder();
                    
                    deGUI.YSpace(20);
                    
                    var editorPressed = deGUI.ButtonWFull("Editor", deGUI.NextY(), buttonH);
                    
                    if (editorPressed)
                    {
                        deGUI.EndGUI();
                        await Game.G<SceneSwitcher>().SwitchTo(new EditorScene());
                        return;
                    }
                    deGUI.ElementBorder();
                    
                    deGUI.YSpace(20);
                    
                    deGUI.ButtonWFull("Exit", deGUI.NextY(), buttonH);
                    deGUI.ElementBorder();
                }
                deGUI.EndContainer();
                
                deGUI.ContainerBorder();
            }
            deGUI.EndContainer();
        }
        deGUI.EndGUI();
    }
}