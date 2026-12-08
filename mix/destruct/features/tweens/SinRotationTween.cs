using destruct.DI;
using destruct.ecs;
using destruct.scenes;
using destruct;
using destruct.renderer;

namespace destruct.tweens;

public struct SinRotationTween
{
    public float CurrentSinAngle;
    
    public int Radius;
    public float Speed;

    public SinRotationTween(int radius, float speed)
    {
        Radius = radius;
        Speed = speed;
    }
}

public sealed class SinRotationTweenSystem : IPreRendererSystem
{
    public string DebugName() => nameof(SinRotationTweenSystem);

    private ECSWorld world;
    private IFilter filter;
    
    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;
        filter = world.Filter()
            .In<SinRotationTween>()
            .In<Rotation>()
            .Evaluate();
    }
    
    public void PreRenderer()
    {
        foreach (int entity in filter.Entities)
        {
            ref SinRotationTween tween = ref world.Comp<SinRotationTween>(entity);

            world.Comp<Rotation>(entity).Angle = tween.Radius * MathF.Sin(tween.CurrentSinAngle);
            
            tween.CurrentSinAngle += Game.DeltaTime*tween.Speed;
            
            if (world.Comp<SinScaleTween>(entity).CurrentSinAngle >= 360)
                world.Comp<SinScaleTween>(entity).CurrentSinAngle = 0;
        }
    }
}