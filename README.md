# Main ideas
- Engine itself is just an GameLoop 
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

