using destruct.debug;
using destruct.DI;
using destruct.ecs;

namespace destruct;

public abstract class ECSScene : Scene
{
    public readonly ECSWorld World = new();
}

public sealed class ExampleScene : Scene
{
    public override IDependenciesProvider[] GetProviders() => [];

    protected override void OnSceneLoaded()
    {
        LGR.PM("Example scene loaded");
    }
}