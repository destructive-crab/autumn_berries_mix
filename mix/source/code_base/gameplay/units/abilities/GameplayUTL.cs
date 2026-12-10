using destruct;
using destruct.ecs;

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
    
    public static Vec2I GetCellPositionOfTile(this ECSWorld world, int tile)
    {
        return world.Comp<Cell>(world.Comp<Tile>(tile).CellId).Position;
    }

    public static int GetCellIdOfUnit(this GameMap map, int unitId)
    {
        return map.GetCellOfTile(unitId);
    }
    
    public static Vec2I GetCellPositionOfUnitFromSkill(this ECSWorld world, int ability)
    {
        return world.GetCellPositionOfTile(world.Comp<UnitAbility>(ability).OwnerUnit);
    }
}