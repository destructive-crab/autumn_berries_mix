using destruct.scenes;
using Raylib_cs;

namespace destruct.editor;

public class GameMapGridRendererSystem : ISystem, IWorldRendererSystem 
{
    public string DebugName() => nameof(GameMapGridRendererSystem);

    private GameMap gameMap;
    
    public GameMapGridRendererSystem(GameMap gameMap)
    {
        this.gameMap = gameMap;
    }
    
    public void RenderWorld()
    {
        for (int x = -1; x < gameMap.LayerWidth; x++)
        {
            Raylib.DrawLine(UTL.UnitsToPixels(x)+Global.PixelsPerUnit/2, 
                -Global.PixelsPerUnit/2,  UTL.UnitsToPixels(x)+Global.PixelsPerUnit/2, 
                UTL.UnitsToPixels(gameMap.LayerHeight-1)+Global.PixelsPerUnit/2, Color.White);
        }
        
        for (int y = -1; y < gameMap.LayerHeight; y++)
        {
            Raylib.DrawLine(-Global.PixelsPerUnit/2, UTL.UnitsToPixels(y)+Global.PixelsPerUnit/2, UTL.UnitsToPixels(gameMap.LayerWidth-1)+Global.PixelsPerUnit/2, UTL.UnitsToPixels(y)+Global.PixelsPerUnit/2, Color.White);
        }
    }
}