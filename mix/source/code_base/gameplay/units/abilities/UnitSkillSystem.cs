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

    [Inject]
    protected void Inject(ECSWorld world, TurnState turnState)
    {
        World = world;
        TurnState = turnState;
        AfterWorldInjected();
    }

    protected virtual void AfterWorldInjected()
    {
        
    }

    protected ref TSkill CurrentSkill()
    {
        return ref World.Comp<TSkill>(CurrentId);
    }
    
    protected PlayerTurn CurrentTurn() => TurnState.CurrentTurn as PlayerTurn;
}