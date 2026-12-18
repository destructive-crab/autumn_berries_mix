using destruct.assets;
using destruct.DI;
using destruct.ecs;
using destruct.postprocessing;
using destruct.renderer;

namespace destruct.gameplay.systems;

public sealed class HealthSystem : IGameLogicSystem
{
    public string DebugName() => nameof(HealthSystem);

    private IFilter healthFilter;
    private ECSWorld world;
    [Inject] private GameMap gameMap;
    
    private readonly Dictionary<int, int> healthLastFrame = new();
    
    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;
        healthFilter = world.Filter().In<Health>().Evaluate();
    }
    
    public void Process()
    {
        foreach (int entity in healthFilter.Entities)
        {
            if (world.Comp<Health>(entity).Current <= 0)
            {
                if (world.HasIn<DeathEntityWithAnimationSpawner>(entity))
                {
                    var deathAnimation = world.Comp<DeathEntityWithAnimationSpawner>(entity);
                    
                    world.New()
                        .With(world.Comp<Position>(entity))
                        .With(Scale.One())
                        .With(world.Comp<Origin>(entity))
                        .With(new Sprite())
                        .With(new SpriteAnimation(Assets.AnimationContainers.Load(deathAnimation.AnimationContainerPath).Get(deathAnimation.Animation)))
                        .With<DeleteEntityAfterAnimationFinished>();
                }
                
                gameMap.QuitMap(entity);
                world.Delete(entity);
            }
            
            //healthLastFrame.Add(entity, world.GetFrom<Health>(entity).Current);
        }
    }

    private void PlayDeathAnimationAndDelete(int entity)
    {
        world.Delete(entity);
    }
}