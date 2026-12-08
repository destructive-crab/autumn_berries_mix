using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using mix.gameplay.abilities;

namespace mix.code_base.gameplay.systems;

public sealed class UnitAbilityFlagsResetSystem : IGameLogicSystem
{
    public string DebugName() => nameof(UnitAbilityFlagsResetSystem);

    private IFilter filter;
    private ECSWorld world;

    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;
        
        filter = world.Filter()
            .In<UnitAbility>()
            .Evaluate();
    }

    public void Process()
    {
        foreach (int entity in filter.Entities)
        {
            world.Comp<UnitAbility>(entity).WasSelected = false;
            world.Comp<UnitAbility>(entity).WasDeselected = false;
        }
    }
}