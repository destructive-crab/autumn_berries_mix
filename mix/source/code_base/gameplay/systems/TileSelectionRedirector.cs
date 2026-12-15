using destruct.DI;
using destruct.ecs;
using destruct.scenes;
using destruct;
using destruct.gameplay.systems;
using mix.inputs;

public sealed class CellSelectionRedirector : ISystemBasedOnCellSelection, ISystem
{
    public string DebugName() => nameof(CellSelectionRedirector);

    [Inject] private IGridInputService inputService;
    [Inject] private GameMap           map;
    [Inject] private ECSWorld          world;
    
    //overlay
    private int currentSelectedTile = -1;
    
    private CellSelectionSystemsRoot root;

    [Inject]
    private void Inject(CellSelectionSystemsRoot root)
    {
        this.root = root;
        root.FocusOn(this);
    }

    public void Active()
    {
        if (root.CurrentSelectedCell != -1)
            OnCellSelected(root.CurrentSelectedCell);
    }

    public void OnCellSelected(int cell)
    {
        if (world.Pool<Cell>().Get(cell).Entities.Count == 0) return;
        
        int topTile = world.Pool<Cell>().Get(cell).Entities[^1];

        if (topTile == currentSelectedTile) return;

        int prevSelectedTile = currentSelectedTile;
        currentSelectedTile = topTile;
        
        if (world.EntityExists(prevSelectedTile))
            world.Pool<Selected>().Remove(prevSelectedTile);
        
        world.Pool<Selected>().New(topTile);
    }
}