using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.scenes;
using mix.gameplay.overlay;
using destruct.postprocessing;
using destruct.renderer;

namespace destruct.gameplay.systems;

public interface ISystemBasedOnCellSelection : ISystem
{
    void Active();
    void OnCellSelected(int cell);
}

public sealed class CellSelectionSystemsRoot : ISystem
{
    public string DebugName() => nameof(CellSelectionSystemsRoot);
    
    public int CurrentSelectedCell = -1;
    
    public ISystemBasedOnCellSelection Current { get; private set; }
    private ISystemBasedOnCellSelection previous;
    
    protected ECSWorld World;
    
    private int pointedCellOverlayEntity;
    private int selectedCellOverlayEntity;

    private int selectedCell;
    
    [Inject]
    protected void Inject(ECSWorld world, OverlayFactory overlayFactory)
    {
        this.World = world;
        
        pointedCellOverlayEntity = overlayFactory.CreatePointedCellOverlay(world);
        selectedCellOverlayEntity = overlayFactory.CreateSelectedCellOverlay(world);

        LGR.PM($"IDS FOR POINTED OVERLAY AND SELECTED OVERLAY: {pointedCellOverlayEntity} {selectedCellOverlayEntity}");
        
        world.Filter()
            .In<Selected>()
            .In<Cell>()
            .Subscribe(UpdateSelectedCell)
            .Evaluate();
        
        world.Filter()
            .In<Hovered>()
            .Subscribe((e) =>
        {
            if (e.Count() == 0) return;
            
            world.Comp<Sprite>(pointedCellOverlayEntity).Hidden = e.Last() == CurrentSelectedCell;
            
            world.Comp<Position>(pointedCellOverlayEntity).X = world.Comp<Position>(e.Last()).X;
            world.Comp<Position>(pointedCellOverlayEntity).Y = world.Comp<Position>(e.Last()).Y;
        }).Evaluate();
    }

    private void UpdateSelectedCell(IEnumerable<int> cells)
    {
        if (cells.Count() != 1) return;

        CurrentSelectedCell = cells.Last();
        World.Comp<Position>(selectedCellOverlayEntity).Set(World.Comp<Position>(CurrentSelectedCell));
            
        Current?.OnCellSelected(CurrentSelectedCell);
        World.Pool<Sprite>().Get(pointedCellOverlayEntity).Hidden = true;
    }

    public void FocusOn(ISystemBasedOnCellSelection system)
    {
        previous = Current;
        Current = system;
        Current.Active();
    }

    public void FocusPrevious()
    {
        (Current, previous) = (previous, Current);
        Current.Active();
    }
}