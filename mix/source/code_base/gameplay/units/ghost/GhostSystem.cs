using autumn_berries_mix;
using destruct;
using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.renderer;
using destruct.tweens;
using mix.gameplay.abilities;
using mix.gameplay.overlay;

namespace destruct.gameplay.units.ghost;

public struct Ghost
{
    public int Damage;

    public Ghost(int damage)
    {
        Damage = damage;
    }
}

public struct EnemyUnitTakingTurn
{
    
}

public sealed class GhostSystem : IGameLogicSystem
{
    public string DebugName() => nameof(GhostSystem);

    private IFilter filter;
    private ECSWorld world;

    private GameplayFilters filters;
    private GameMap gameMap;

    [Inject] private OverlayFactory overlayFactory;
    
    private int planOverlay = ECS.INVALID_ENTITY;

    private Dictionary<int, IEnumerable<int>> predictionOverlays = new();

    private const int GhostMoveRecursionLimit = 3;

    [Inject]
    private void Inject(ECSWorld world, GameplayFilters filters, GameMap map)
    {
        this.world = world;
        this.filters = filters;
        this.gameMap = map;
        
        filter = world.Filter()
            .In<Ghost>()
            .In<EnemyUnit>()
            .Evaluate();
    }


    public void Process()
    {
        foreach (int ghostId in filter.Entities)
        {
            ref EnemyUnit ghostUnit = ref world.Comp<EnemyUnit>(ghostId);
            
            if (ghostUnit.ReadyToTakeTurn && !ghostUnit.TakingTurn)
            {
                MakeMove(ghostId);
                ghostUnit.TakingTurn = true;
            }
            
            if (world.WasRemovedFrom<Selected>(ghostId)) TryDestroyPlanOverlay(ghostId);
            if (world.WasAddedTo<Selected>(ghostId))     CreatePlanOverlay(ghostId);
        }
    }

    public void CreatePlanOverlay(int forGhost)
    {
        TryDestroyPlanOverlay(forGhost);
        
        Vec2I moveDir = CalculateMoveDirection(forGhost);
        Vec2I p = world.TilePosition(forGhost);
        
        predictionOverlays.Add(forGhost, overlayFactory.SpawnAttackPointers(gameMap.CastRay(p, moveDir)));
    }
    
    public bool TryDestroyPlanOverlay(int forGhost)
    {
        if (!ECS.IsInvalidEntityID(forGhost) && predictionOverlays.TryGetValue(forGhost, out var overlay))
        {
            LGR.PENUMERABLE(overlay);
            world.Delete(overlay);
            predictionOverlays.Remove(forGhost);
            return true;
        }

        return false;
    }

    private async Task MakeMove(int entity)
    {
        AudioService.SoundLoopController loop = new();
        Game.AudioService.PlaySoundLoop(SFX.GhostIdle, 0.9f, UTL.RandomPitchForSound(), loop);

        var moveDir = CalculateMoveDirection(entity);

        if (moveDir == Vec2I.Zero) return;
        
        await MakeMove(entity, world.TilePosition(entity), moveDir);
        
        loop.Stop();
        world.Comp<EnemyUnit>(entity).ReadyToTakeTurn = false;
        world.Comp<EnemyUnit>(entity).TakingTurn = false;
    }

    private Vec2I CalculateMoveDirection(int ghostId)
    {
        try
        {

        List<Vec2I> bestPath = null;
        
        Vec2I startPosition = world.TilePosition(ghostId);

        foreach (int playerUnit in filters.PlayerUnits.Entities)
        {
            LGR.PM($"TRYING PLAYER UNIT {playerUnit} FOR GHOST");
            
            List<Vec2I> path = Pathfinder.FindPath(gameMap, startPosition, world.TilePosition(playerUnit));
            if (path == null) continue;
            if (bestPath == null || path.Count < bestPath.Count)
                bestPath = path;
        }

        if (bestPath == null)
        {
            LGR.PERR($"Something went wrong while defining ghost {ghostId} target path. Path was not found");
            return Vec2I.Zero;
        }

        return bestPath[0] - startPosition;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private async Task MakeMove(int entity, Vec2I start, Vec2I moveDir, int howManyTimesAlreadyWasRepeated = 0)
    {
        if (howManyTimesAlreadyWasRepeated == 0) gameMap.QuitMap(entity);
        
        world.GetOrAdd(entity, (ref RotationTween t) => 
        {
            t.Speed = 80;
            int sign = Math.Sign(moveDir.X);
            if (sign == 0) sign = 1;
            t.DestinationValue =  sign * 10;
        });
            
        Vec2I currentCell = start;

        world.Comp<Sprite>(entity).MirroredHorizontal = moveDir.X < 0;
        
        for (int i = 0; i < gameMap.CellsCount; i++)
        {
            Vec2I nextCell = currentCell + moveDir;

            if (howManyTimesAlreadyWasRepeated > GhostMoveRecursionLimit)
            {
                if (gameMap.IsCellWalkable(nextCell)) await PerformMoveTween(nextCell);

                break;
            }
            
            bool hasEntityToHit = gameMap.Contains(nextCell) && gameMap.CellHasEntityWith<Health>(nextCell);
            
            if (!gameMap.IsCellWalkable(nextCell) && !hasEntityToHit) break;
            
            currentCell = await PerformMoveTween(nextCell);
            
            if (hasEntityToHit)
            {
                foreach (var entityToHit in gameMap.GetEntitiesWith<Health>(nextCell))
                {
                    HealthUTL.Hit(world, entityToHit, world.Comp<Ghost>(entity).Damage);
                }

                Vec2I nextNextCell = currentCell + moveDir;
                if (!gameMap.Contains(nextNextCell) ||
                   (!gameMap.IsCellWalkable(nextNextCell) && 
                    !gameMap.CellHasEntityWith<Health>(nextNextCell)))
                {
                    await MakeMove(entity, currentCell, -moveDir, howManyTimesAlreadyWasRepeated+1);
                    return;
                }
            }
        }

        if (world.HasIn<RotationTween>(entity))
        {
            world.Comp<RotationTween>(entity).DestinationValue = 0;
        }
        else
        {
            world.Pool<RotationTween>().New(entity, (ref RotationTween t) =>
            {
                t.Speed = 80;
                t.DestinationValue = 0;
            });
        }

        LGR.PM($"FHOST FINISHED MOVE TO {currentCell}");
        gameMap.MoveTile(entity, currentCell);
        world.Comp<EnemyUnit>(entity).ReadyToTakeTurn = false;
            
        async Task<Vec2I> PerformMoveTween(Vec2I nextCell)
        {
            await Tweens.MoveTween(world, entity, nextCell, 3);

            currentCell = nextCell;
            return currentCell;
        }
    }
}