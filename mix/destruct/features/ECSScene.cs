using destruct.ecs;

namespace destruct;

public abstract class ECSScene : Scene
{
    public readonly ECSWorld World = new();
}