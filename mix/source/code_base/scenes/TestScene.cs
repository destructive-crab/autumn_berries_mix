using autumn_berries_mix;
using destruct.assets;
using destruct.debug;
using destruct.developer_tools;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay;
using destruct.gameplay.systems;
using destruct.gameplay.units.ghost;
using destruct.gameplay.units.siberian;
using destruct.graphics;
using destruct.imgui;
using destruct.scenes;
using mix.gameplay.overlay;
using mix.gameplay.map;
using destruct.tweens;
using mix.gameplay.abilities;
using destruct.postprocessing;
using destruct.renderer;
using mix.code_base.gameplay.systems;
using mix.inputs;
using Raylib_cs;

namespace destruct;

public abstract class ECSScene : Scene
{
    public readonly ECSWorld World = new();
}

public interface ILevelScene
{
    public bool Finished { get; }
    public void Finish(bool playerWon);
}

public sealed class TestScene : ECSScene, ILevelScene, IDependenciesProvider
{
    private Camera camera;
    
    private readonly UltimateInputService inputService = new();
    private TileFactory tileFactory;
    private GameMap gameMap;

    private TurnState turnState;
    private List<Vec2I> path;

    public bool Finished { get; private set; }

    public override IDependenciesProvider[] GetProviders()
    {
        return [this];
    }
    
    protected override void OnSceneLoaded()
    {
        Assets.AnimationContainers.Load(AnimationContainerAssets.Chainy);
        Assets.AnimationContainers.Load(AnimationContainerAssets.Ghost);
        Assets.AnimationContainers.Load(OverlayAssets.ArrowOverlayAnimationContainer);
        Assets.Textures.Load(OverlayAssets.PointedCellBorder);
        Assets.Textures.Load(OverlayAssets.SelectedCellBorder);
        
        Game.NewPostProcessingOverride<ChannelMixer>()
            .SetRed  (0.5f, 0.5f, 0)
            .SetGreen(0,    1,    0)
            .SetBlue (0,    0,    1);

        Game.NewPostProcessingOverride<Vignette>()
            .SetColor(Color.Black)
            .SetIntensity(0.3f)
            .SetSmoothness(1)
            .SetRoundness(1);
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new BackgroundSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SpriteRendererSystem(World), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new FinishFadeOutSystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SinScaleTweenSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SinRotationTweenSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new PunchYTweenSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new GameMapSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new HoverSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SelectionSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CameraControlsSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new AnimatorSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new AnimationSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CellSelectionSystemsRoot(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CellSelectionRedirector(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new AnimationCursorReactionSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new MoveAbilitySystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new PushAttackSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new BasicAttackSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new PositionTweenSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new RotationTweenSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new ColorTweenSystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new ChainyStateMachine(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new PlayerUnitGUISystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CursorSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SelectionSoundSystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new HUDSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new HealthBarsSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new DebugHUDSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new ConsoleSystem(), Systems));

        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new HealthSystem(), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new GhostSystem(), Systems));
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new LevelFinishSystem(), Systems));
       
        gameMap.Create(4,8);
        camera.CurrentCamera = new Camera2D();
        camera.CurrentCamera.Zoom = 0.5f;

        World.BlockFiltersEvaluation();
        for (int x = 0; x < gameMap.LayerWidth; x++)
        {
            for (int y = 0; y < gameMap.LayerHeight; y++)
            {
                tileFactory.CreateTileFromID(TileIds.AutumnTerrain, x, y);
            }
        }

        World.UnblockFiltersEvaluationAndEvaluate();
        
        tileFactory.CreateTileFromID(TileIds.Chainy, 2, 4);
        tileFactory.CreateTileFromID(TileIds.Siberian, 2, 3);
        tileFactory.CreateTileFromID(TileIds.Ghost, 2, 2);
        tileFactory.CreateTileFromID(TileIds.Ghost, 2, 1);

        World.New()
            .With(new Position(10, 10, 10))
            .With(new Scale(2, 2))
            .With(Origin.Center())
            .With(new Rotation(0))
            .With(new Name("SQUARE"))
            .With(Sprite.From("assets/square.png"))
            .With<Hoverable>()
            .With<Selectable>();

        World.New()
            .With(new Position(14, 10, 10))
            .With(new Scale(2, 2))
            .With(Origin.Center())
            .With(new Rotation(0))
            .With(new Name("SQUARE"))
            .With(Sprite.From("assets/square.png"))
            .With<Hoverable>()
            .With<Selectable>();
       
        for (int x = 0; x < gameMap.LayerWidth; x++)
        {
            for (int y = 0; y < gameMap.LayerHeight; y++)
            {
                if (x == 0 || y == 0 || y == gameMap.LayerHeight - 1 || x == gameMap.LayerWidth - 1)
                {
                    tileFactory.CreateTileFromID(TileIds.AutumnTree, x, y);
                }
            }
        }
        
        turnState.StartTurnCycle(new PlayerTurn());
        
        Game.AudioService.PlayMusic("assets/audio/main_theme.ogg", 40);

        path = Pathfinder.FindPath(gameMap, new(1, 1), new(7, 2));
        if (path == null)
        {
            LGR.PERR("Failed to find path");
        }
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

        if (Finished) return;
        
        deGUI.BeginGUI();
        {
            foreach (var guiSystem in Systems.Filter<IGUISystem>())
            {
                guiSystem.DrawGUI();
            }
        }
        deGUI.EndGUI();
        
    }

    public void Finish(bool playerWon)
    {
        inputService.StopPlayerInputs();
        Finished = true;
    }

    [Provide(true)]
    private ILevelScene ProvideLevelSceneForDI() => this;

    [Provide(true)]
    private ECSWorld ProvideECSWorldForDI() => World;

    [Provide(true)]
    private Camera ProvideCameraForDI()
    {
        camera = new Camera();
        return camera;
    }
    
    [Provide(true)]
    private ITileFactory ProvideTileFactoryForDI()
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
    private TurnState ProvideTurnStateForDI()
    {
        turnState = new TurnState();
        return turnState;
    }

    [Provide(true)]
    private GameplayFilters ProvideGameplayFiltersForDI()
    {
        var a = new GameplayFilters(World);
        return a;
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
}