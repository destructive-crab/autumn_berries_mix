using destruct.DI;
using destruct.gameplay.systems;
using destruct.tweens;
using mix.gameplay.abilities;
using mix.gameplay.overlay;

namespace destruct.gameplay.units.siberian;

public struct PushAttackSkill
{
}

public struct Pushable
{
    
}

public sealed class PushAttackSystem : UnitSkillSystem<PushAttackSkill>, IGameLogicSystem
{
    public string DebugName() => nameof(PushAttackSystem);
    
    [Inject] private GameMap gameMap;
    [Inject] private SelectionSystem selectionSystem;
    [Inject] private OverlayFactory overlayFactory;

    public void Process() => UpdateSelections();

    protected override void SelectImp(int skillId)
    {
        Vec2I position = World.GetCellPositionOfUnitFromSkill(skillId);
        IEnumerable<Vec2I> cells = gameMap.GetExistingCellsAroundPositionThatHaveEntityWith<Pushable>(position);
                
        AddEntitiesToSelectionBuffer(overlayFactory.SpawnAttackPointers(cells));

        selectionSystem.PushAsFirstProcessor(this);
    }
    
    protected override void DeselectCurrentImp()
    {
        selectionSystem.RemoveProcessor(this);
    }
    
    public override bool ValidateSelection(int selectedEntity)
    {
        if (!World.HasIn<Cell>(selectedEntity) || !gameMap.CellHasEntityWith<Pushable>(selectedEntity))
            return true;
        if (!gameMap.IsStraightNeighbors(selectedEntity, gameMap.GetCellOfTile(CurrentSkillOwner())))
            return true;

        PerformAttack(gameMap.GetTopTileWith<Pushable>(selectedEntity));
        return false;
    }

    private void PerformAttack(int pushableTile)
    {
        CurrentTurn().RemovePoints(CurrentSkillCost());
        
        Vec2I originalTilePosition = World.TilePosition(pushableTile);
        Vec2I currentUnitPosition = World.TilePosition(CurrentSkillOwner());

        Vec2I moveVector = originalTilePosition - currentUnitPosition;
        Vec2I goalPosition = originalTilePosition + moveVector;

        int damage = DamageOfCurrent();
        
        GameplayUTL.TryFaceEntitySpriteTowardsAnotherEntity(World, CurrentSkillOwner(), pushableTile);
        
        Game.AudioService.PlaySound(AudioAssets.HammerAudio, 1f, 1f);

        if (!gameMap.Contains(goalPosition) || gameMap.CellHasEntityWith<BlockCell>(goalPosition))
        {
            Tweens.MoveTween(World, pushableTile, originalTilePosition + moveVector.ToVector2()/3, 10, () =>
            {
                if (World.HasIn<Health>(pushableTile))
                {
                    HealthUTL.Hit(World, pushableTile, damage*2);
                }

                Tweens.MoveTween(World, pushableTile, originalTilePosition, 5);
            });
        }
        else
        {
            HealthUTL.Hit(World, pushableTile, damage);
            Tweens.MoveTween(World, pushableTile, goalPosition, 10, () =>
            {
                gameMap.MoveTile(pushableTile, goalPosition);
            });
        }
        
        CurrentTurn().RemovePoints(2);
        World.RemoveFrom<Selected>(CurrentId);
    }
}