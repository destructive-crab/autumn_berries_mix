using destruct;
using destruct.debug;
using destruct.ecs;
using destruct.renderer;

namespace mix.gameplay.abilities;

public static class GameplayUTL
{
    public static int GetUnitOfSkill(this ECSWorld world, int ability)
    {
        return world.Comp<UnitAbility>(ability).OwnerUnit;
    }

    public static Vec2I GetCelPosition(this ECSWorld world, int cellId)
    {
        return world.Comp<Cell>(cellId).Position;
    }
    
    public static Vec2I TilePosition(this ECSWorld world, int tile)
    {
        return world.Comp<Cell>(world.Comp<Tile>(tile).CellId).Position;
    }

    public static int GetCellIdOfUnit(this GameMap map, int unitId)
    {
        return map.GetCellOfTile(unitId);
    }
    
    public static Vec2I GetCellPositionOfUnitFromSkill(this ECSWorld world, int ability)
    {
        return world.TilePosition(world.Comp<UnitAbility>(ability).OwnerUnit);
    }

    public static bool TryFaceEntitySpriteTowardsAnotherEntity(ECSWorld world, int aEntity, int bEntity)
    {
        if (!world.HasIn<Sprite, Position>(aEntity) || !world.HasIn<Position>(bEntity)) return false;
        
        world.Comp<Sprite>(aEntity).MirroredHorizontal 
            = world.Comp<Position>(aEntity).X > world.Comp<Position>(bEntity).X;
        
        return true;
    }
    
    public static bool TryFaceEntitySpriteTowardsPosition(ECSWorld world, int aEntity, Vec2I position)
    {
        if (!world.HasIn<Sprite, Position>(aEntity)) return false;
        
        world.Comp<Sprite>(aEntity).MirroredHorizontal = world.Comp<Position>(aEntity).X > position.X;
        
        return true;
    }
    

    public static List<Vec2I> CastRay(this GameMap gameMap, Vec2I startPosition, Vec2I direction)
    {
        List<Vec2I> result = [];
        direction = new(Math.Clamp(direction.X, -1, 1), Math.Clamp(direction.Y, -1, 1));
        
        if (direction == Vec2I.Zero) return result;

        Vec2I current = startPosition+direction;

        while (gameMap.Contains(current) && (!gameMap.CellHasEntityWith<BlockCell>(current) || gameMap.CellHasEntityWith<BlockCell>(current) && gameMap.CellHasEntityWith<Health>(current)))
        {
            result.Add(current);
            current += direction;
        }

        LGR.PENUMERABLE(result);
        return result;
    }
}