
using destruct;
using destruct.assets;

namespace mix.gameplay.abilities;

public struct UnitAbility
{
    public int Cost;
    
    public TextureFragment DefaultIcon;
    public TextureFragment SelectedIcon;
    
    public bool WasSelected;
    public bool WasDeselected;
    
    public int OwnerUnit;

    public UnitAbility(int unitId, string pathToIconsSheet)
    {
        OwnerUnit = unitId;
        
        DefaultIcon = TextureFragment.FromZeroTo(Assets.Textures.Load(pathToIconsSheet), 
            Global.IconStandardSize, Global.IconStandardSize);
        SelectedIcon = TextureFragment.WithRect(Assets.Textures.Load(pathToIconsSheet), 
            Global.IconStandardSize, 0, Global.IconStandardSize, Global.IconStandardSize); 
    }
}

public struct MoveAbility
{
    public bool AllowDiagonal;

    public MoveAbility()
    {
        AllowDiagonal = true;
    }
}