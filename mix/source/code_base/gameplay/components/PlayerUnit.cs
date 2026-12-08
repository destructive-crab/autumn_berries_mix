
namespace destruct;

public struct PlayerUnit
{
    public int[] Abilities;
    public int PreviousSelectedAbility;

    public bool Selected;

    public PlayerUnit()
    {
        Default();
    }

    public void Default()
    {
        PreviousSelectedAbility = -1;
    }
}
