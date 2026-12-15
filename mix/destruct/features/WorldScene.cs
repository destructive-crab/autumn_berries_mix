using destruct.assets;
using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.imgui;
using destruct.renderer;
using destruct.scenes;
using destruct.features.camera;
using Raylib_cs;

namespace destruct;

public abstract class WorldScene : ECSScene, IDependenciesProvider
{
    public Camera2D WorldCamera;
   
    protected bool DrawGUI { get; set; } = true;

    public override IDependenciesProvider[] GetProviders() => [this];

    protected virtual ISystem[] ConfigureSystems() => [];

    protected virtual void PrepareWorld() { }
    protected virtual void UpdateWorld() { }
    protected virtual void DisposeWorld() { }

    protected override void OnSceneLoaded()
    {
        var systems = ConfigureSystems();
        
        foreach (ISystem system in systems)
        {
            Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(system, Systems), system.GetType());
            LGR.PM($"registered {system.DebugName()}");
        }
        
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new SpriteRendererSystem(World), Systems));
        Systems.Register(Game.G<DIKernel>().InjectWithBaseAnd(new CameraSystem(), Systems));

        PrepareWorld();
    }

    public override Task DisposeScene()
    {
        DisposeWorld();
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
        {
            gameLogic.Process();
        }

        World.FinishECSLogicUpdate();
        
        foreach (var preWorldRenderer in Systems.Filter<IPreRendererSystem>())
            preWorldRenderer.PreRenderer();
    }

    public override void Renderer()
    {
        foreach (var renderer in Systems.Filter<IRendererSystem>())
            renderer.Render();
        
        Raylib.BeginMode2D(WorldCamera);
        {
            foreach (var renderer in Systems.Filter<IWorldRendererSystem>())
                renderer.RenderWorld();
        }
        Raylib.EndMode2D();
            
        foreach (var postRenderer in Systems.Filter<IPostWorldRendererSystem>())
        {
            postRenderer.PostWorldRenderer();
        }

        if (DrawGUI)
        {
            deGUI.BeginGUI();
            {
                foreach (var guiSystem in Systems.Filter<IGUISystem>())
                {
                    guiSystem.DrawGUI();
                }
            }
            deGUI.EndGUI();
        }
        
        UpdateWorld();
    }

    [Provide(true)]
    protected WorldScene ProvideGameSceneForDI() => this;

    [Provide(true)]
    protected ECSWorld ProvideECSWorldForDI() => World;
}