using destruct.debug;
using destruct.gameplay.systems;
using destruct.renderer;
using destruct.ecs;
using destruct.DI;
using Raylib_cs;

namespace destruct.features.camera;

public struct WorldCamera
{
    public bool IsCurrent;

    public WorldCamera(bool isCurrent)
    {
        IsCurrent = isCurrent;
    }
}

public sealed class CameraSystem : IGameLogicSystem
{
    public string DebugName() => nameof(CameraSystem);

    private IFilter    cameras;
    private ECSWorld   world;
    private WorldScene worldScene;

    [Inject]
    private void Inject(ECSWorld world, WorldScene worldScene)
    {
        this.world = world;
        this.worldScene = worldScene;
        
        cameras = world.Filter()
            .In<WorldCamera>()
            .In<Scale>()
            .In<Rotation>()
            .In<Position>();
    }
    
    public void Process()
    {
        int currentCameraEntity = ECS.INVALID_ENTITY;
        
        foreach (int entity in cameras.Entities)
        {
            if (world.HasIn<WorldCamera>(entity))
                currentCameraEntity = entity;
        }

        if (ECS.IsInvalidEntityID(currentCameraEntity)) return;
        
        worldScene.WorldCamera.Offset   = new(Raylib.GetScreenWidth() / 2f, Raylib.GetScreenHeight() / 2f);
        
        worldScene.WorldCamera.Zoom     = world.Comp<Scale>(currentCameraEntity).Y;
        worldScene.WorldCamera.Rotation = world.Comp<Rotation>(currentCameraEntity).Angle;
        worldScene.WorldCamera.Target   = UTL.UnitsToPixels(world.Comp<Position>(currentCameraEntity));
    }
}