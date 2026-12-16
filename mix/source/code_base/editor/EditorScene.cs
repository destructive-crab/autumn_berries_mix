using destruct.DI;
using destruct.ecs;
using destruct.features.camera;
using destruct.gameplay.systems;
using destruct.postprocessing;
using destruct.renderer;
using destruct.scenes;
using mix.gameplay.map;
using mix.gameplay.overlay;
using mix.inputs;
using Newtonsoft.Json;

namespace destruct.editor;

public sealed class EditorScene : WorldScene
{
    public override IDependenciesProvider[] GetProviders() => [this];
    
    private GameMap gameMap;
    private readonly UltimateInputServiceForWorldScenes inputService = new();
    private TileFactory tileFactory;

    protected override ISystem[] ConfigureSystems()
    {
        return
        [
            new GameMapSystem(),
            new HoverSystem(),
            new SelectionSystem(),
            new ControllableCamerasSystem(),
            new TilePlacingSystem(),
            new CellSelectionSystemsRoot(),
            new CellSelectionRedirector(),
            new EditorGUISystem(),
            new CursorSystem(),
            new ControllableCamerasSystem(),
            new CameraSystem(),
            new GameMapGridRendererSystem(gameMap)
        ];
    }

    protected override void PrepareWorld()
    {
        gameMap.Create(10,10);
        
        World.New()
            .With(new WorldCamera(true))
            .With<ControllableCamera>()
            .With(new Position())
            .With(new Scale(1,1))
            .With(new Rotation());
    }

    public void ClearLevel()
    {
        foreach (var entity in World.Filter().In<Tile>().Evaluate().Entities.ToArray())
        {
            World.Delete(entity);
        }
        gameMap.Create(10, 10);
    }

    public Level ExportLevel()
    {
        string[][] tiles = new string[gameMap.LayerWidth*gameMap.LayerHeight][];
            
        for (int x = 0; x < gameMap.LayerWidth; x++)
        { 
            for (int y = 0; y < gameMap.LayerHeight; y++)
            {
                var cellTiles = gameMap.GetCell(x, y).Entities;
                var cellIndex = UTL.XYToIndex(x, y, gameMap.LayerWidth, gameMap.LayerHeight);

                tiles[cellIndex] = new string[cellTiles.Count];
                
                for (var i = 0; i < cellTiles.Count; i++)
                {
                    tiles[cellIndex][i] = World.Comp<Tile>(cellTiles[i]).TileId;
                }
            }
        }

        return new Level(gameMap.LayerWidth, gameMap.LayerHeight, tiles);
    }

    public string ExportLevelJson()
    {
        return JsonConvert.SerializeObject(ExportLevel());
    }

    public void ImportLevel(Level level)
    {
        ClearLevel();
        tileFactory.CreateLevel(0, 0, level);
    }

    public async Task PlayLevel()
    {
        await Game.G<SceneSwitcher>().SwitchTo(new LevelScene(ExportLevel()));
    }

    [Provide(true)]
    private EditorContext ProvideEditorContextForDI()
    {
        var context = new EditorContext();
        context.AddTile(TileIds.AutumnTerrain, new());
        context.AddTile(TileIds.AutumnTree, new());
        context.AddTile(TileIds.Ghost, new());
        context.AddTile(TileIds.Chainy, new());
        context.AddTile(TileIds.Siberian, new());
        return context;
    }

    [Provide(true)]
    private ECSWorld ProvideECSWorldForDI() => World;

    [Provide(true)]
    private TileFactory ProvideTileFactoryForDI()
    {
        tileFactory = new TileFactory();
        return tileFactory;
    }
    
    [Provide(true)]
    private GameMap ProvideGameMapForDI()
    {
        gameMap = Game.G<DIKernel>().InjectWithBase(new GameMap());
        
        return gameMap;
    }
    
    [Provide(true)]
    private IGeneralInputService ProvideGeneralInputServiceForDI() => inputService;

    [Provide(true)]
    private OverlayFactory ProvideOverlayFactoryForDI() => new();

    [Provide(true)]
    private IGridInputService ProvideGridInputServiceForDI() => inputService;
    
    [Provide(true)]
    private IGameplayInputService ProvideGameplayInputServiceForDI() => inputService;
    
    [Provide(true)]
    private ICameraInputSystem ProvideCameraMovementInputServiceForDI() => inputService;
    
    [Provide(true)]
    private EditorScene ProvideEditorSceneForDI() => this;
}