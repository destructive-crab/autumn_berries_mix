using destruct.DI;
using destruct.ecs;
using destruct;
using destruct.debug;
using destruct.postprocessing;
using destruct.renderer;

namespace mix.gameplay.overlay;

public struct CursorAnimationReaction
{
    public bool StopReactions;
    
    public bool PauseOnIdle;
    
    public string Idle;
    public string Hovered;
    public string Pressed;

    public CursorAnimationReaction(string idle, string hovered)
    {
        Idle = idle;
        Hovered = hovered;
    }
}

public sealed class OverlayFactory
{
    [Inject] private ECSWorld world;


    private int[] SpawnMultiple(IEnumerable<Vec2I> positions, Func<Vec2I, int> factory)
    {
        int[] result = new int[positions.Count()];
        int i = 0;
        
        foreach (Vec2I position in positions)
        {
            result[i] = factory(position);
            i++;
        }

        return result;
    }
    
    public int[] SpawnArrows(IEnumerable<Vec2I> positions, Vec2I origin) 
        => SpawnMultiple(positions, (p) => SpawnArrow(p, p-origin));

    public int[] SpawnSelectableArrows(IEnumerable<Vec2I> positions, Vec2I origin)
        => SpawnMultiple(positions, (p) => SpawnSelectableArrow(p, p-origin));
    
    public int SpawnArrow(Vec2I p, Vec2I dir) => SpawnArrow(p.X, p.Y, dir);
    
    public int SpawnArrow(int x, int y, Vec2I dir)
    {
        Entity entity = world.New();
        int entityId = entity.Id;
        world.Pool<Sprite>().New(entityId);
        entity.With(new Rotation(dir.Angle()));
        world.Pool<SpriteAnimation>().New(entityId);

        entity.With(new Animator(OverlayAssets.ArrowOverlayAnimationContainer, 
            ["idle", "hovered"], 
            new([], [new AnimatorCondition("idle", true)],    "idle"), 
            new([], [new AnimatorCondition("hovered", true)], "hovered"),
            new(["spawn"], [], "spawn")
        ));
        
        world.Comp<Animator>(entityId).Trigger("spawn");
        
        world.Pool<Position>().New(entityId, (ref Position p) => p.Set(x, y, Const.TerrainOverlayZ));
        world.Pool<Scale>().New(entityId, (ref Scale s) => s.Set(1,1));
        world.Pool<Origin>().New(entityId, (ref Origin o) => o.Set(0.5f, 0.5f));

        return entityId;
    }

    public int SpawnSelectableArrow(Vec2I p, Vec2I moveDir)
    {
        int arrow = SpawnArrow(p, moveDir);
        
        world.AddComponentTo<Hoverable>(arrow);
        world.AddComponentTo(arrow, new CursorAnimationReaction("idle", "hovered"));
        
        return arrow;
    }
    
    public int CreateSelectedCellOverlay(ECSWorld world)
    {
        return world.New()
            .With(new Position(0,0,Const.TerrainOverlayZ))
            .With(new Scale(1,1))
            .With(new Origin(0.5f, 0.5f))
            .With(Sprite.From(OverlayAssets.SelectedCellBorder)).Id;
    }

    public int CreatePointedCellOverlay(ECSWorld world)
    {
        return world.New()
            .With(new Position(0, 0, Const.TerrainOverlayZ))
            .With(new Scale(1,1))
            .With(new Origin(0.5f, 0.5f))
            .With(Sprite.From(OverlayAssets.PointedCellBorder)).Id;
    }

    public int[] SpawnAttackPointers(IEnumerable<Vec2I> positions)
        => SpawnMultiple(positions, SpawnAttackPointer);


    public int SpawnAttackPointer(Vec2I p) => SpawnAttackPointer(p.X, p.Y);
    
    public int SpawnAttackPointer(int x, int y)
    {
        return world.New()
            .With<Position>(new Position(x, y, Const.TerrainOverlayZ))
            .With<Scale>(new Scale(1, 1))
            .With<Origin>(new Origin(0.5f, 0.5f))
            .With<Sprite>(Sprite.From(OverlayAssets.AttackPointer))
            .Id;
    }
}