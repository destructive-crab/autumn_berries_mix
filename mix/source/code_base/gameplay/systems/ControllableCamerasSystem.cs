using destruct.DI;
using destruct.ecs;
using destruct.features.camera;
using destruct.renderer;
using destruct.scenes;
using mix.gameplay.overlay;
using mix.inputs;

namespace destruct.postprocessing;

public struct ControllableCamera { }

public sealed class ControllableCamerasSystem : ISystem, IInputsProcessSystem 
{
    public string DebugName() => nameof(ControllableCamerasSystem);

    [Inject] private ICameraInputSystem inputService;
    
    private IFilter filter;
    private ECSWorld world;

    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;

        filter = world.Filter()
            .In<WorldCamera>()
            .In<Position>()
            .In<Scale>()
            .In<ControllableCamera>();
    }

    public void ProcessInputs(bool guiWasOverlapped)
    {
        if (guiWasOverlapped) return;

        foreach (int entity in filter.Entities)
        {
            if (!world.Comp<WorldCamera>(entity).IsCurrent) continue;
            
            ref Scale    scale    = ref world.Comp<Scale>(entity);
            ref Position position = ref world.Comp<Position>(entity);

            var delta = inputService.GetCameraPositionDelta() / scale.Y;

            position.X -= UTL.PixelsToUnits(delta.X);
            position.Y -= UTL.PixelsToUnits(delta.Y);
            
            scale.X += inputService.GetCameraZoomDelta()/10;
            scale.Y += inputService.GetCameraZoomDelta()/10;
            scale.Y = Math.Clamp(scale.Y, 0.3f, 2);
        }
    }
}