using destruct.assets;
using destruct.debug;
using destruct.developer_tools;
using destruct.DI;
using destruct.gameplay;
using destruct.gameplay.systems;
using destruct.gameplay.units.ghost;
using destruct.gameplay.units.siberian;
using destruct.graphics;
using destruct.scenes;
using mix.gameplay.overlay;
using mix.gameplay.map;
using destruct.tweens;
using mix.gameplay.abilities;
using destruct.postprocessing;
using destruct.renderer;
using destruct.editor;
using destruct.features.camera;
using mix.inputs;
using Raylib_cs;

namespace destruct;

public interface ILevelScene
{
    public bool Finished { get; }
    public void Finish(bool playerWon);
}

public sealed class LevelScene : WorldScene, ILevelScene 
{
    private readonly UltimateInputServiceForWorldScenes inputService = new();
    private TileFactory tileFactory;
    private GameMap gameMap;

    private TurnState turnState;
    private List<Vec2I> path;

    private Level level;

    public bool Finished { get; private set; }

    public override IDependenciesProvider[] GetProviders()
    {
        return [this];
    }
    
    public LevelScene(Level level)
    {
        this.level = level;
    }


    protected override ISystem[] ConfigureSystems()
    {
        return
        [
            new BackgroundSystem(),
            new SpriteRendererSystem(World),
            new FinishFadeOutSystem(),
            new SinScaleTweenSystem(),
            new SinRotationTweenSystem(),
            new PunchYTweenSystem(),
            new GameMapSystem(),
            new HoverSystem(),
            new SelectionSystem(),
            new ControllableCamerasSystem(),
            new AnimatorSystem(),
            new AnimationSystem(),
            new CellSelectionSystemsRoot(),
            new CellSelectionRedirector(),
            new AnimationCursorReactionSystem(),
            new MoveAbilitySystem(),
            new PushAttackSystem(),
            new BasicAttackSystem(),
            new PositionTweenSystem(),
            new RotationTweenSystem(),
            new ColorTweenSystem(),
            new ChainyStateMachine(),
            new PlayerUnitGUISystem(),
            new CursorSystem(),
            new SelectionSoundSystem(),
            new HUDSystem(),
            new HealthBarsSystem(),
            new DebugHUDSystem(),
            new ConsoleSystem(),
            new HealthSystem(),
            new GhostSystem(),
            new LevelFinishSystem(),
            new CameraSystem()
        ];
    }

    protected override void PrepareWorld()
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
        
        World.BlockFiltersEvaluation();
        
        gameMap.Create(level.Width, level.Height);
        tileFactory.CreateLevel(0,0,level);

        World.UnblockFiltersEvaluationAndEvaluate();
        
        turnState.StartTurnCycle(new PlayerTurn());
        
        Game.AudioService.PlayMusic("assets/audio/main_theme.ogg", 40);

        float scale = Math.Min(
            Raylib.GetScreenWidth()  / UTL.UnitsToPixels(level.Width + 1),
            Raylib.GetScreenHeight() / UTL.UnitsToPixels(level.Height + 1)
            );

        scale = Math.Clamp(scale, 0.1f, 4);
        
        World.New()
            .With(new WorldCamera(true))
            .With<ControllableCamera>()
            .With(new Position(level.Width/2f, level.Height/2f, 0))
            .With(new Scale(scale))
            .With(new Rotation());
    }

    public void Finish(bool playerWon)
    {
        inputService.StopPlayerInputs();
        Finished = true;
        DrawGUI = false;
    }

    [Provide(true)]
    private ILevelScene ProvideLevelSceneForDI() => this;
    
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