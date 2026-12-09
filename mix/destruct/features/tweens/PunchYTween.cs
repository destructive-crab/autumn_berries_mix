using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.renderer;
using destruct.scenes;
using destruct.tweens;

namespace destruct;

public struct PunchYTween
{
    public Action OnCompleted;
    public float YScaleGoal;
    
    public PunchYTween(Action onCompleted)
    {
        OnCompleted = onCompleted;
        YScaleGoal = 0.6f;
        
    }
    
    public PunchYTween(float yScaleGoal)
    {
        YScaleGoal = yScaleGoal;
    }
    
    public PunchYTween(Action onCompleted, float yScaleGoal)
    {
        OnCompleted = onCompleted;
        YScaleGoal = yScaleGoal;
    }
}

public sealed class PunchYTweenSystem : IWorldRendererSystem
{
    public string DebugName() => nameof(PunchYTweenSystem);

    private ECSWorld world;
    private IFilter tweens;

    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;
        tweens = world.Filter()
            .In<PunchYTween>()
            .In<Scale>()
            .Evaluate();
    }

    public void RenderWorld()
    {
        foreach (int tweenEntity in tweens.Entities)
        {
            ref PunchYTween tween = ref world.Comp<PunchYTween>(tweenEntity);
            
            if (world.Comp<Scale>(tweenEntity).Y > tween.YScaleGoal)
            {
                world.Comp<Scale>(tweenEntity).Y = 1 - Tweens.EaseOutQuint(1 - world.Comp<Scale>(tweenEntity).Y,
                    1 - tween.YScaleGoal);
            }
            else
            {
                world.Comp<Scale>(tweenEntity).Y = Tweens.EaseOutQuint(world.Comp<Scale>(tweenEntity).Y, tween.YScaleGoal);
            }

            if (world.Comp<Scale>(tweenEntity).Y <= tween.YScaleGoal)
            {
                world.RemoveFrom<PunchYTween>(tweenEntity);
                tween.OnCompleted?.Invoke();
            }
        }
    }
}

