using destruct;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.renderer;
using mix.code_base.gameplay.systems;
using mix.gameplay.overlay;

namespace mix.gameplay.abilities;

public sealed class BasicAttackSystem : UnitSkillSystem<BasicAttackSkill>, IGameLogicSystem
{
    public string DebugName() => nameof(BasicAttackSystem);

    [Inject] private OverlayFactory overlayFactory;
    [Inject] private SelectionSystem selectionSystem;
    [Inject] private GameMap gameMap;

    public void Process() => UpdateSelections();

    protected override void SelectImp(int skillId) 
    {
        Vec2I position = World.GetCellPositionOfUnitFromSkill(skillId);
        IEnumerable<Vec2I> cells = gameMap.GetExistingCellsAroundPositionThatHaveEntityWith<Health>(position);
                
        AddEntitiesToSelectionBuffer(overlayFactory.SpawnAttackPointers(cells));

        selectionSystem.PushAsFirstProcessor(this);
    }

    protected override void DeselectCurrentImp()
    {
        selectionSystem.RemoveProcessor(this);
    }

    public override bool ValidateSelection(int selectedEntity)
    {
        if (CurrentId == ECS.INVALID_ENTITY)
        {
            throw new Exception($"No ability selected but selection processor of {nameof(BasicAttackSystem)} is not removed from selection system");
        }
        
        if (World.HasIn<Cell>(selectedEntity) && gameMap.IsNeighbors(selectedEntity, gameMap.GetCellOfTile(World.GetUnitOfSkill(CurrentId))))
        {
            if (gameMap.TryGetTopTileWith<Health>(selectedEntity, out var tileToAttack))
            {
                PerformHit(tileToAttack);
                World.RemoveFrom<Selected>(CurrentId);
                return false;
            }
        }

        return true;
    }

    private void PerformHit(int entityToHit)
    {
        if (CurrentId == ECS.INVALID_ENTITY) throw new Exception("Cannot perform hit because no skill selected");
        
        Game.AudioService.PlaySound(CurrentSkill().SoundPath, 0.8f, UTL.RandomPitchForSound());
        HealthUTL.Hit(World, entityToHit, CurrentSkill().Damage);
        World.AddComponentTo<PerformingChainsawAttack>(CurrentSkillOwner());

        GameplayUTL.TryFaceEntitySpriteTowardsAnotherEntity(World, CurrentSkillOwner(), entityToHit);
        
        //if (World.HasIn<Animator>(attackerUnit))
        //{
        //    ref Animator animator = ref World.GetFrom<Animator>(attackerUnit);
        //    
        //    if (AnimatorUTL.AnimatorHasState(World, attackerUnit, "basic_attack"))
        //        animator.HasTrigger("basic_attack");
        //}
        
        CurrentTurn().RemovePoints(1);
    }
}