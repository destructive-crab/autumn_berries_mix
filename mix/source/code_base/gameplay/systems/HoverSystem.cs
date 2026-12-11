using System.Numerics;
using destruct;
using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.renderer;
using destruct.scenes;
using mix.inputs;

namespace destruct.postprocessing;

public struct Hovered {}
public struct Hoverable {}

public sealed class HoverSystem : ISystem, IInputsProcessSystem
{
    public string DebugName() => nameof(HoverSystem);

    private IEnumerable<int> entities = [];
    private ECSWorld world;
    
    private IGeneralInputService inputService;
    
    private EntityComponentPool<Hovered> hoveredPool;

    [Inject]
    private void Inject(ECSWorld world, IGeneralInputService levelInputService)
    {
        hoveredPool = world.Pool<Hovered>();
        world.Filter()
            .In<Hoverable>()
            .In<Scale>()
            .In<Position>()
            .Subscribe((e) =>
            {
                entities = e.ToArray();
            });

        this.world = world;
        this.inputService = levelInputService;
    }

    public void ProcessInputs(bool guiWasOverlapped)
    {
        if (guiWasOverlapped) return;
        
        foreach (int entity in entities)
        {
            Vector2 p = world.Comp<Position>(entity).ToV2();
            
            if (world.Pool<Origin>().Has(entity))
            {
                ref Origin o = ref world.Pool<Origin>().Get(entity);
                p -= o.ToV2();
            }
            
            ref Scale s = ref world.Pool<Scale>().Get(entity);

            Vector2 mp = inputService.GlobalMousePosition;
            Vector2 ep = UTL.UnitsToPixels(p.X, p.Y);
            Vector2 es = UTL.UnitsToPixels(s.X, s.Y);

            var hovered = hoveredPool.Has(entity);
            
            if (!hovered &&
                mp.X > ep.X && mp.Y > ep.Y &&
                mp.X < ep.X + es.X && mp.Y < ep.Y + es.Y)
            {
                LGR.PM(entity + " " + mp + " " + es + " " + ep);
                hoveredPool.New(entity);
            }
            else if (hovered && !(mp.X > ep.X && mp.Y > ep.Y &&
                 mp.X < ep.X + es.X && mp.Y < ep.Y + es.Y))
            {
                hoveredPool.Remove(entity);
            }
        }
    }
}
