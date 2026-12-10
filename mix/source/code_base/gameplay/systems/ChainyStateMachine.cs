using destruct.assets;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.postprocessing;
using destruct.renderer;

namespace mix.code_base.gameplay.systems;

public struct Chainy { }
public struct PerformingChainsawAttack {}

public sealed class ChainyStateMachine : IGameLogicSystem
{
    public string DebugName() => nameof(ChainyStateMachine);

    private ECSWorld world;
    private IFilter filter;

    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;
        filter = world.Filter().In<Chainy>().Evaluate();
    }

    public void Process()
    {
        foreach (int entity in filter.Entities)
        {
            if (world.HasIn<PerformingChainsawAttack>(entity))
            {
                if (world.WasAddedTo<PerformingChainsawAttack>(entity))
                    PlayChainsawAttack(entity);
                
                return;
            }
        }
    }

    private async void PlayChainsawAttack(int entity)
    {
        world.Comp<Origin>(entity).Set(160f/480f, 360/480f);
        AnimationClip clip = Assets.AnimationContainers.Load(AnimationContainerAssets.Chainy).Get("attack");
        world.AddComponentTo(entity, new SpriteAnimation(clip));
        
        await Task.Delay(clip.DurationMS());
        
        world.RemoveFrom<SpriteAnimation>(entity);
        world.RemoveFrom<PerformingChainsawAttack>(entity);
        
        GoIdle(entity);
    }

    private void GoIdle(int entity)
    {
        world.Comp<Origin>(entity).SetCenterBottom();
        world.Comp<Sprite>(entity).SetFrom(SpriteAssets.Chainy);
    }
}