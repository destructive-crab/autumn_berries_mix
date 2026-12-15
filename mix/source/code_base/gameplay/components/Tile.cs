namespace destruct;

public struct Tile
{
    public string TileId;
    public int CellId;

    public Tile(string tileId)
    {
        TileId = tileId;
    }
}

public struct Name
{
    public string Value;

    public Name(string value)
    {
        Value = value;
    }
}

public struct PointCost
{
    public int Value;

    public PointCost(int value)
    {
        Value = value;
    }
}

public struct Damage
{
    public int Value;

    public Damage(int value)
    {
        Value = value;
    }
}

public struct Description
{
    public string Value;

    public Description(string value)
    {
        Value = value;
    }
}

public struct AbilityOwner
{
    public int Value;

    public AbilityOwner(int value)
    {
        Value = value;
    }
}
