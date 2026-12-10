using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;

namespace mix.gameplay.abilities;

public abstract class UnitSkillSystem<TSkill> : SelectionProcessor
    where TSkill : struct
{
    protected int CurrentId = ECS.INVALID_ENTITY;
    protected ECSWorld World;
    protected TurnState TurnState;
    
    protected IFilter skillsFilter;

    protected readonly HashSet<int> SelectionTemporaryEntitiesBuffer = new();

    [Inject]
    protected void Inject(ECSWorld world, TurnState turnState)
    {
        World = world;
        TurnState = turnState;

        skillsFilter = World.Filter().In<TSkill>().Evaluate();
        
        AfterWorldInjected();
    }

    protected virtual void AfterWorldInjected() { }

    protected void AddEntitiesToSelectionBuffer(IEnumerable<int> entities)
    {
        foreach (int entity in entities) SelectionTemporaryEntitiesBuffer.Add(entity);
    }

    protected void ClearSelectionEntitiesBuffer()
    {
        World.Delete(SelectionTemporaryEntitiesBuffer);
        SelectionTemporaryEntitiesBuffer.Clear();
    }

    protected void UpdateSelections()
    {
        foreach (int skillEntityId in skillsFilter.Entities)
        {
            if (World.WasRemovedFrom<Selected>(skillEntityId)) DeselectSkill(skillEntityId);
            if (World.WasAddedTo<Selected>(skillEntityId))     Select(skillEntityId);
        }
    }

    protected ref TSkill CurrentSkill()
    {
        return ref World.Comp<TSkill>(CurrentId);
    }
    
    protected PlayerTurn CurrentTurn() => TurnState.CurrentTurn as PlayerTurn;

    protected void Select(int abilityId)
    {
        CurrentId = abilityId;
        SelectImp(abilityId);
    }
    
    protected virtual void SelectImp(int skillId) { }

    private void DeselectSkill(int skillEntityId)
    {
        if (ECS.IsInvalidEntityID(CurrentId))
        {
            throw new Exception($"Cannot deselect {typeof(TSkill).Name} current skill because none skills are selected");
        }
        
        if (skillEntityId != CurrentId)
        {
            throw new Exception($"Cannot deselect {typeof(TSkill).Name} skill because current selected skill is different");
        }
        
        ECS.ResetToInvalid(ref CurrentId);
        DeselectCurrentImp();
        ClearSelectionEntitiesBuffer();
    }

    protected virtual void DeselectCurrentImp() { }
}