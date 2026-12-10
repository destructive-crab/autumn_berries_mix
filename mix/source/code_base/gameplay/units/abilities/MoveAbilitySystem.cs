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

public sealed class MoveAbilitySystem : UnitSkillSystem<MoveAbility>, IGameLogicSystem
{
    public string DebugName() => nameof(MoveAbilitySystem);
    
    [Inject] private readonly OverlayFactory  overlayFactory;
    [Inject] private readonly GameMap         gameMap;
    [Inject] private readonly SelectionSystem selectionSystem;
    
    private readonly HashSet<Vec2I> availableCells = new();

    public void Process() => UpdateSelections();

    protected override void SelectImp(int entity)
    {
        Vec2I position = World.GetCellPositionOfUnitFromSkill(entity);
        IEnumerable<Vec2I> cells = gameMap.GetExistingCellsAroundPositionThatDoesNotHaveEntitiesWith<BlockCell>(position);
                
        foreach (var x in cells) availableCells.Add(x);
                
        AddEntitiesToSelectionBuffer(overlayFactory.SpawnArrows(cells, position));

        selectionSystem.PushAsFirstProcessor(this);
    }

    protected override void DeselectCurrentImp()
    {
        selectionSystem.RemoveProcessor(this);
    }

    private void PerformMove(int abilityId, Vec2I destPosition)
    {
        int unit = World.GetUnitOfSkill(abilityId);

        if (World.HasIn<Sprite>(unit))
        {
            World.Comp<Sprite>(unit).MirroredHorizontal = World.Comp<Position>(unit).X > destPosition.X;
        }
        
        World.Pool<PositionTween>().New(unit, (ref PositionTween t) =>
        {
            CurrentTurn().Mute = true;
            List<AudioService.SoundLoopController> walkSounds = new(2);
            
            foreach (int entity in gameMap.GetEntities(destPosition))
            {
                if (World.HasIn<TileWalkSound>(entity))
                {
                    string soundAssetPath = World.Comp<TileWalkSound>(entity).SoundAssetPath;
                    AudioService.SoundLoopController loopController = new AudioService.SoundLoopController();
                    Game.AudioService.PlaySoundLoop(soundAssetPath, 0.4f, Random.Shared.Next(90, 101)/100f, loopController);
                    walkSounds.Add(loopController);
                }
            }
            t.Destination = destPosition;
            t.Speed = 2;

            if (World.HasIn<SinScaleTween>(unit))
            {
                World.Comp<SinScaleTween>(unit).Speed += 2;
                World.AddComponentTo(unit, new SinRotationTween(10, 20));
                    
                t.Completed += () =>
                {
                    CurrentTurn().Mute = false;
                    World.RemoveFrom<SinRotationTween>(unit);
                    World.Comp<Rotation>(unit).Angle = 0;
                    World.Comp<SinScaleTween>(unit).Speed -= 2;
                    foreach (var loop in walkSounds) loop.Stop();
                }; 
            }
        });

        gameMap.MoveTile(World.GetUnitOfSkill(abilityId), destPosition);
        CurrentTurn().RemovePoints(1);
    }

    public override bool Validate(int selectedEntity)
    {
        if (CurrentId == -1) return true;
        if (World.HasIn<Cell>(selectedEntity))
        {
            var p = World.Comp<Cell>(selectedEntity).Position;
            if (availableCells.Contains(p))
            {
                PerformMove(CurrentId, p);
                World.RemoveFrom<Selected>(CurrentId);
            }
        }

        return true;
    }
}