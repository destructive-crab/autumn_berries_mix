using destruct;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.gameplay.units;

namespace mix.code_base.gameplay.systems;

public sealed class LevelFinishSystem : IGameLogicSystem
{
    public string DebugName() => nameof(LevelFinishSystem);

    private IFilter enemyUnits;
    private IFilter playerUnits;
    
    private ECSWorld world;
    private ILevelScene levelScene;

    [Inject]
    private void Inject(ECSWorld world, ILevelScene levelScene)
    {
        this.world = world;
        this.levelScene = levelScene;
        
        enemyUnits = world.Filter()
            .In<Health>()
            .In<EnemyUnit>()
            .Evaluate();
        
        playerUnits = world.Filter()
            .In<Health>()
            .In<EnemyUnit>()
            .Evaluate();
    }

    public void Process()
    {
        //possible add a draw
        if (enemyUnits.Entities.Count() == 0)       levelScene.Finish(false);
        else if (playerUnits.Entities.Count() == 0) levelScene.Finish(true);
    }
}