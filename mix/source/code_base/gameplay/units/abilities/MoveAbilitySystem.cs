using destruct;
using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.renderer;
using destruct.tweens;
using mix.gameplay.overlay;

namespace mix.gameplay.abilities;

public static class GameplayUTL
{
    public static int GetUnitOfSkill(this ECSWorld world, int ability)
    {
        return world.Comp<UnitAbility>(ability).OwnerUnit;
    }

    public static Vec2I GetCelPosition(this ECSWorld world, int cellId)
    {
        return world.Comp<Cell>(cellId).Position;
    }
    
    public static Vec2I GetCellPositionOfTile(this ECSWorld world, int tile)
    {
        return world.Comp<Cell>(world.Comp<Tile>(tile).CellId).Position;
    }

    public static int GetCellIdOfUnit(this GameMap map, int unitId)
    {
        return map.GetCellOfTile(unitId);
    }
    
    public static Vec2I GetCellPositionOfUnitFromSkill(this ECSWorld world, int ability)
    {
        return world.GetCellPositionOfTile(world.Comp<UnitAbility>(ability).OwnerUnit);
    }
}

public sealed class MoveAbilitySystem : SelectionProcessor, IGameLogicSystem
{
    public string DebugName() => nameof(MoveAbilitySystem);
    
    [Inject] private readonly OverlayFactory overlayFactory;
    [Inject] private readonly GameMap gameMap;
    [Inject] private readonly SelectionSystem selectionSystem;
    
    private ECSWorld world;
    private TurnState turnState;

    private IFilter abilities;
    private int currentSkill;
    private List<int> currentOverlay;
    private HashSet<Vec2I> availableCells = new();
    
    protected PlayerTurn CurrentTurn => turnState.CurrentTurn as PlayerTurn;

    [Inject]
    private void Inject(ECSWorld world, TurnState turnState)
    {
        this.world = world;
        this.turnState = turnState;
        abilities = world.Filter().In<MoveAbility>();
    }
    
    public void Process()
    {
        foreach (int entity in abilities.Entities)
        {
            if (world.Comp<UnitAbility>(entity).WasDeselected) Deselect(entity);
            if (world.Comp<UnitAbility>(entity).WasSelected)   Select(entity);
        }
    }

    private void Select(int entity)
    {
        currentSkill = entity;
        Vec2I position = world.GetCellPositionOfUnitFromSkill(entity);
        IEnumerable<Vec2I> cells = gameMap.GetExistingCellsAroundPositionThatDoesNotHaveEntitiesWith<BlockCell>(position);
                
        foreach (var vec2I in cells) availableCells.Add(vec2I);
                
        currentOverlay = overlayFactory.SpawnArrows(cells, position);

        selectionSystem.PushAsFirstProcessor(this);
    }

    private void Deselect(int entity)
    {
        if (entity != currentSkill) throw new Exception("Move Ability was deselected. But its not current ability in system");
                
        currentSkill = -1;
        world.Delete(currentOverlay);
        availableCells.Clear();
        selectionSystem.RemoveProcessor(this);
    }

    private void PerformMove(int abilityId, Vec2I destPosition)
    {
        int unit = world.GetUnitOfSkill(abilityId);

        if (world.HasIn<Sprite>(unit))
        {
            world.Comp<Sprite>(unit).MirroredHorizontal = world.Comp<Position>(unit).X > destPosition.X;
        }
        
        world.Pool<PositionTween>().New(unit, (ref PositionTween t) =>
        {
            CurrentTurn.Mute = true;
            List<AudioService.SoundLoopController> walkSounds = new(2);
            foreach (int entity in gameMap.GetEntities(destPosition))
            {
                if (world.HasIn<TileWalkSound>(entity))
                {
                    string soundAssetPath = world.Comp<TileWalkSound>(entity).SoundAssetPath;
                    AudioService.SoundLoopController loopController = new AudioService.SoundLoopController();
                    Game.AudioService.PlaySoundLoop(soundAssetPath, 0.4f, Random.Shared.Next(90, 101)/100f, loopController);
                    walkSounds.Add(loopController);
                }
            }
            t.Destination = destPosition;
            t.Speed = 2;

            if (world.HasIn<SinScaleTween>(unit))
            {
                world.Comp<SinScaleTween>(unit).Speed += 2;
                world.AddComponentFor(unit, new SinRotationTween(10, 20));
                    
                t.Completed += () =>
                {
                    CurrentTurn.Mute = false;
                    world.RemoveFrom<SinRotationTween>(unit);
                    world.Comp<Rotation>(unit).Angle = 0;
                    world.Comp<SinScaleTween>(unit).Speed -= 2;
                    foreach (var loop in walkSounds) loop.Stop();
                }; 
            }
        });

        gameMap.MoveTile(world.GetUnitOfSkill(abilityId), destPosition);
        world.Pool<Selected>().Remove(abilityId);
        CurrentTurn.RemovePoints(1);
    }

    public override bool Validate(int selectedEntity)
    {
        LGR.PM(selectedEntity + " " + currentSkill);
        if (currentSkill == -1) return true;
        if (world.HasIn<Cell>(selectedEntity))
        {
            var p = world.Comp<Cell>(selectedEntity).Position;
            LGR.PENUMERABLE(availableCells);
            if (availableCells.Contains(p))
            {
                PerformMove(currentSkill, p);
                Deselect(currentSkill);
            }
        }

        return true;
    }
}