using destruct;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.renderer;
using destruct.tweens;
using mix.gameplay.overlay;

namespace mix.gameplay.abilities;

public sealed class MoveAbilitySystem : UnitSkillSystem<MoveAbility>, IGameLogicSystem
{
    public string DebugName() => nameof(MoveAbilitySystem);
  
    [Inject] private readonly OverlayFactory  overlayFactory;
    [Inject] private readonly GameMap         gameMap;
    [Inject] private readonly SelectionSystem selectionSystem;

    public void Process() => UpdateSelections();

    protected override void SelectImp(int entity)
    {
        Vec2I position = World.GetCellPositionOfUnitFromSkill(entity);
        IEnumerable<Vec2I> availableCellsToMove = gameMap.GetExistingCellsAroundPositionThatDoesNotHaveEntitiesWith<BlockCell>(position);
        
        AddEntitiesToSelectionBuffer(overlayFactory.SpawnArrows(availableCellsToMove, position));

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

    public override bool ValidateSelection(int selectedEntity)
    {
        if (ECS.IsInvalidEntityID(CurrentId)) return true;

        if (!World.HasIn<Cell>(selectedEntity)) return true;
        if (gameMap.CellHasEntityWith<BlockCell>(selectedEntity)) return true;
        
        var p = World.Comp<Cell>(selectedEntity).Position;
        
        if (gameMap.IsNeighbors(selectedEntity, gameMap.GetCellOfTile(World.GetUnitOfSkill(CurrentId))))
        {
            PerformMove(CurrentId, p);
            World.RemoveFrom<Selected>(CurrentId);
        }

        return true;
    }
}