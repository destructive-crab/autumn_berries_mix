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
