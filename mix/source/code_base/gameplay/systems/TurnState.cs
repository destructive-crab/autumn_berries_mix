using destruct;
using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.units;
using mix.inputs;

namespace destruct.gameplay.systems;

public interface IPlayerTurnSystem
{
    void OnPlayerTurn(PlayerTurn playerTurn);
}
   
public sealed class TurnState 
{
    public Turn CurrentTurn { get; private set; }

    public async void StartTurnCycle(Turn turn)
    {
        CurrentTurn = turn;

        while (Game.Awake)
        {
            if (CurrentTurn is PlayerTurn)
            {
                await CurrentTurn.Perform();
                CurrentTurn = Game.G<DIKernel>().InjectWithBase(new EnemyTurn());
            }
            else if (CurrentTurn is EnemyTurn)
            {
                await CurrentTurn.Perform();
                CurrentTurn = new PlayerTurn();
            }
        }
    }
}

public abstract class Turn
{
    public abstract Task Perform();
}

public sealed class PlayerTurn : Turn
{
    public int CurrentSelectedPlayerUnit = -1;
    public int PointsLeft { get; private set; } = 3;
    public bool Mute { get; set; }

    public void RemovePoints(int points)
    {
        PointsLeft -= points;
    }

    public override async Task Perform()
    {
        while (PointsLeft > 0 || Mute)
        {
            await Task.Yield();
        }
    }
}

public sealed class EnemyTurn : Turn
{
    [Inject] private ECSWorld world;
    [Inject] private GameplayFilters filters;
    [Inject] private IGameplayInputService inputService;
    
    public override async Task Perform()
    {
        inputService.StopPlayerInputs();
            
        foreach (int entity in filters.EnemyUnits.Entities)
        {
            LGR.PM($"ENEMY {entity} IS TAKING TURN");
            world.Comp<EnemyUnit>(entity).ReadyToTakeTurn = true;
            LGR.PM("enemy unit id "+EntityComponent<EnemyUnit>.TypeIndex);
            while (world.Comp<EnemyUnit>(entity).ReadyToTakeTurn)
            {
                await Task.Yield();
            }
        }
        
        inputService.StartPlayerInputs();
    }
}
