using destruct;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using mix.gameplay.overlay;

namespace mix.gameplay.abilities;

public sealed class BasicAttackSystem : UnitSkillSystem<BasicAttackSkill>, IGameLogicSystem
{
    public string DebugName() => nameof(BasicAttackSystem);

    [Inject] private OverlayFactory overlayFactory;
    [Inject] private SelectionSystem selectionSystem;
    [Inject] private GameMap gameMap;

    private IFilter filter;

    private IEnumerable<int> currentOverlay;

    protected override void AfterWorldInjected()
    {
        filter = World.Filter()
            .In<BasicAttackSkill>()
            .Evaluate();
    }

    public void Process()
    {
        foreach (int entity in filter.Entities)
        {
            if (World.Comp<UnitAbility>(entity).WasDeselected) Deselect();
            if (World.Comp<UnitAbility>(entity).WasSelected)   Select(entity);
        }
    }

    private void Select(int entity)
    {
        if (CurrentId != -1) Deselect();
        
        CurrentId = entity;
        
        Vec2I position = World.GetCellPositionOfUnitFromSkill(entity);
        IEnumerable<Vec2I> cells = gameMap.GetExistingCellsAroundPositionThatHaveEntityWith<Health>(position);
                
        currentOverlay = overlayFactory.SpawnAttackPointers(cells);

        selectionSystem.PushAsFirstProcessor(this);
    }

    private void Deselect()
    {
        if (CurrentId == -1)
        {
            throw new Exception($"No current ability selected. Trying to perform deselection in {nameof(BasicAttackSystem)}");
        }
        
        World.Delete(currentOverlay);
        currentOverlay = null;
        selectionSystem.RemoveProcessor(this);
        CurrentId = -1;
    }

    public override bool Validate(int selectedEntity)
    {
        if (CurrentId == ECSWorld.INVALID_ENTITY)
        {
            throw new Exception($"No ability selected but selection processor of {nameof(BasicAttackSystem)} is not removed from selection system");
        }
        
        if (World.HasIn<Cell>(selectedEntity) && gameMap.IsNeighbors(selectedEntity, gameMap.GetCellOfTile(World.GetUnitOfSkill(CurrentId))))
        {
            if (gameMap.TryGetTopTileWith<Health>(selectedEntity, out var tileToAttack))
            {
                PerformHit(tileToAttack);
                Deselect();
            }
        }

        return true;
    }

    private void PerformHit(int entityToHit)
    {
        if (CurrentId == ECSWorld.INVALID_ENTITY) throw new Exception("Cannot perform hit because no skill selected");
        
        Game.AudioService.PlaySound(CurrentSkill().SoundPath, 0.8f, UTL.RandomPitchForSound());
        HealthUTL.Hit(World, entityToHit, CurrentSkill().Damage);

        //if (World.HasIn<Animator>(attackerUnit))
        //{
        //    ref Animator animator = ref World.GetFrom<Animator>(attackerUnit);
        //    
        //    if (AnimatorUTL.AnimatorHasState(World, attackerUnit, "basic_attack"))
        //        animator.HasTrigger("basic_attack");
        //}
        
        World.RemoveFrom<Selected>(CurrentId);
        CurrentTurn().RemovePoints(1);
    }
}