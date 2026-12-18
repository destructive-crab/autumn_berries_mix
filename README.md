# Main ideas
- Engine itself is just a game loop. All logic and features are implemented by game modules and scenes 
- Game has an entry point class that is derived from abstract class StartPoint

- Game logic is defined in different scenes. Scene is a class that is derived from abstract class Scene
```csharp
using destruct;

public sealed class ExampleScene : Scene
{
    public override IDependenciesProvider[] GetProviders() => [];

    protected override void OnSceneLoaded()
    {
        LGR.PM("Example scene loaded");
    }
}
```
- Switching between scenes is done by accessing SceneSwitcher service in Game static class
```csharp
Game.G<SceneSwitcher>().SwitchTo(new StartScreen());
```
- General Scene logic that is shared between different scenes supposed to be implemented with scene systems
- Game logic supposed to be implemented with ECS framework. Engine already has systems for different features that are implemented with ECS systems
- Engine has strong Dependency Injection support. Most of dependencies are supposed to be resolved using DI

# ECS Ping Pong Example
Ping Pong Component
```csharp
public struct PingPong
{
    public Vector2 Direction;

    public PingPong(Vector2 direction)
    {
        Direction = direction;
    }
}
```

Ping Pong System
```csharp
public sealed class PingPongSystem : ISystem, IGameLogicSystem
{
    public string DebugName() => nameof(PingPongSystem);

    private ECSWorld world;
    private IFilter filter;

    //using DI we get ECSWorld. Then we create filter that with ping pong object archetype
    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;

        filter = world.Filter()
            .In<PingPong>()
            .In<Scale>()
            .In<Position>();
    }
    
    public void Process()
    {
        //just doing ping pong logic
        foreach (int entity in filter.Entities)
        {
            ref Position position = ref world.Comp<Position>(entity);
            ref PingPong pingPong = ref world.Comp<PingPong>(entity);
            ref Scale    scale    = ref world.Comp<Scale>(entity);
                
            position.Add(pingPong.Direction*Game.DeltaTime);

            if (position.X < 0 || position.Y < 0 || 
                UTL.UnitsToPixels(position.X + scale.X) > Raylib.GetScreenWidth() ||
                UTL.UnitsToPixels(position.Y + scale.Y) > Raylib.GetScreenHeight())
            {
                pingPong.Direction.X *= -1;
                pingPong.Direction.Y *= -1;
            }
        }
    }
}
```

Ping Pong Scene

```csharp
//here we derive from WorldScene which already has whole game loop for multiple scene interfaces. And it already has Sprite renderer system
public sealed class PingPongScene : WorldScene
{
    private const string SquareSprite = "assets/square.png";

    protected override ISystem[] ConfigureSystems()
    {
        return [new PingPongSystem()];
    }

    protected override void PrepareWorld()
    {
        //here we create two ping pong entities
        World.New()
            .With(new Position(0, 0, 0))
            .With(Scale.One())
            .With<Rotation>()
            .With<Origin>()
            .With(new RendererColor(Color.White))
            .With(new PingPong(new(2,3)))
            .With(Sprite.From(SquareSprite));
        
        World.New()
            .With(new Position(0, 0, 0))
            .With(Scale.One())
            .With<Rotation>()
            .With<Origin>()
            .With(new RendererColor(Color.Red))
            .With(new PingPong(new(5,2)))
            .With(Sprite.From(SquareSprite));

        //also we need to create current camera and reset its offset so window bounds are correct
        int cameraEntityId = CameraSystem.CreateCurrentCamera(World, 0, 0, 1).Id;
        World.Comp<WorldCamera>(cameraEntityId).Offset = Vector2.Zero;
    }
}
```

# How Game Modules work
1. Game Module is just an singleton service that will be with Game until the end.
2. Game Modules can implement IGMModuleBoot IGMModuleQuit IGMModuleTick interfaces and do logic when game is booted, when game is quitting and on every frame
3. Create your Game Module if you need to have singleton service for your game
4. Game Modules are configured in game start points

# How Game Start Points work
1. Game Start Point is an entry point that runs Game. Every Game Start Point should derive from GameStartPoint class
2. Start Point can configure Game Modules. It base GameStartPoint abstract class SceneSwitcher module and DIKernel module are already registered
3. Start Point should load first game scene

Example of start point for Ping Pong Game
```csharp
public sealed class PingPongStartPoint : GameStartPoint
{
    public override bool AllowDebug() => false;

    public override Task BuildModules(GMModulesStorage modulesStorage, GMModulesStorage debugStorage)
    {
        base.BuildModules(modulesStorage, debugStorage);
        
        modulesStorage.AutoRegister<MyGameModule>(new MyGameModule());
        debugStorage.AutoRegister<MyGameDebugModule>(new MyGameModule());

        return Task.CompletedTask;
    }

    public override async void Complete()
    {
        base.Complete();

        await Game.G<SceneSwitcher>().SwitchTo(new PingPongScene());
    }
}
```

# How DI works
1. DIKernel is a game module of DI framework that is used in engine. You need to access it by Game.G<DIKernel>()
2. DIKernel can register core dependencies and local dependencies. Core dependencies are never change in game loop. Local dependencies can be overridden every time new local dependencies are registered. Usually if you use SceneSwitcher you use local dependencies for scene dependencies
3. Game Modules and Scene Systems are included in InjectWithBase injection method
