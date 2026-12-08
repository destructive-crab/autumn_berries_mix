namespace mix.gameplay.abilities;

public struct BasicAttackSkill
{
    public int Damage;
    public string SoundPath;

    public BasicAttackSkill(int damage, string assetPath)
    {
        Damage = damage;
        SoundPath = assetPath;
    }
}