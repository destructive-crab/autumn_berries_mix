using destruct;
using destruct.assets;
using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.imgui;
using destruct.postprocessing;
using destruct.renderer;
using destruct.scenes;
using mix.gameplay.map;
using mix.gameplay.overlay;
using mix.inputs;
using Newtonsoft.Json;
using Raylib_cs;

namespace mix.code_base.editor;

public sealed class EditorScene : ECSScene, IDependenciesProvider
{
    public override IDependenciesProvider[] GetProviders() => [this];
    
    private GameMap gameMap;
    private Camera camera;
    private readonly UltimateInputService inputService = new();
    private TileFactory tileFactory;

    protected override void OnSceneLoaded()
    {
        gameMap.Create(10,10);
        tileFactory.CreateTileFromID(TileIds.AutumnTerrain, 0,0);
        
        camera.CurrentCamera = new Camera2D();
        camera.CurrentCamera.Zoom = 0.5f;
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SpriteRendererSystem(World), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new GameMapSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new HoverSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SelectionSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CameraControlsSystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new TilePlacingSystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CellSelectionSystemsRoot(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CellSelectionRedirector(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new EditorGUISystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CursorSystem(), Systems));
        
    }

    public void ClearLevel()
    {
        foreach (var entity in World.Filter().In<Tile>().Evaluate().Entities.ToArray())
        {
            World.Delete(entity);
        }
        gameMap.Create(10, 10);
    }

    public string ExportLevel()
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

        return JsonConvert.SerializeObject(new Level(gameMap.LayerWidth, gameMap.LayerHeight, tiles));
    }

    public void ImportLevel(Level level)
    {
        ClearLevel();
        
        for (int x = 0; x < level.Width; x++)
        { 
            for (int y = 0; y < level.Height; y++)
            {
                string[] cellTiles = level.Tiles[UTL.XYToIndex(x,y,level.Width,level.Height)];
                for (var i = 0; i < cellTiles.Length; i++)
                {
                    if (string.IsNullOrEmpty(cellTiles[i])) continue;
                    tileFactory.CreateTileFromID(cellTiles[i], x, y);
                    LGR.PM($"Created tile on {x} {y}");
                }
            }
        }
    }

    public void PlayLevel()
    {
        
    }
    
    public override Task DisposeScene()
    {
        Assets.UnloadAll();
        return base.DisposeScene();
    }

    public override void PrepareRenderer()
    {
        foreach (var inputsProcessor in Systems.Filter<IInputsProcessSystem>())
        {
            inputsProcessor.ProcessInputs(deGUI.GUIWasOverlapped());
        }
        
        foreach (var gameLogic in Systems.Filter<IGameLogicSystem>())
            gameLogic.Process();
        
        World.FinishECSLogicUpdate();
        
        foreach (var preWorldRenderer in Systems.Filter<IPreRendererSystem>())
            preWorldRenderer.PreRenderer();
    }

    public override void Renderer()
    {
        foreach (var renderer in Systems.Filter<IRendererSystem>())
            renderer.Render();
        
        Raylib.BeginMode2D(camera.CurrentCamera);
        {
            foreach (var renderer in Systems.Filter<IWorldRendererSystem>())
                renderer.RenderWorld();
        }
        Raylib.EndMode2D();
        
        foreach (var postRenderer in Systems.Filter<IPostWorldRendererSystem>())
        {
            postRenderer.PostWorldRenderer();
        }
        
        deGUI.BeginGUI();
        {
            foreach (var guiSystem in Systems.Filter<IGUISystem>())
            {
                guiSystem.DrawGUI();
            }
        }
        deGUI.EndGUI();
        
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
    private Camera ProvideCameraForDI()
    {
        camera = new Camera();
        return camera;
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