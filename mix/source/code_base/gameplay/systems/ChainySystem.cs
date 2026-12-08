using destruct;
using destruct.assets;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.scenes;
using mix.gameplay.abilities;

namespace mix.code_base.gameplay.systems;

public abstract class OverlayBuilder
{
    public abstract void Build();
    public abstract void Destroy();
}

public sealed class MoveAbilityOverlayBuilder : OverlayBuilder
{
    [Inject] private ECSWorld world;
    private int entity;
    
    public override void Build()
    {
    }

    public override void Destroy()
    {
    }
}

public sealed class ChainySystem : ISystem, IGameLogicSystem
{
    enum Abilities
    {
        Move,
        Attack
    }
    
    public string DebugName() => nameof(ChainySystem);
    
    public void Process()
    {
    }

    private int chainyId;
    
    private ECSWorld world;
    
    private int moveAbility;
    private int attackAbility;
    
    [Inject]
    private void Inject(ECSWorld world)
    {
        moveAbility = world.New()
            .With(new UnitAbility())
            .With(new Name("Chainy Move"))
            .With(new Description("One step move"))
            .With(new PointCost(1)).Id;
        
        attackAbility = world.New()
            .With(new UnitAbility())
            .With(new Name("Chainy Attack"))
            .With(new Description(""))
            .With(new Damage(1))
            .With(new PointCost(1)).Id;
    }
}