using destruct;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.scenes;
using mix.gameplay.overlay;

namespace mix.code_base.editor;

public sealed class TilePlacingSystem : SelectionProcessor, ISystem
{
    [Inject] private readonly ECSWorld world;
    [Inject] private readonly GameMap gameMap;
    [Inject] private readonly TileFactory tileFactory;
    [Inject] private readonly EditorContext editorContext;

    public string DebugName() => nameof(TilePlacingSystem);

    [Inject]
    private void Inject(SelectionSystem selectionSystem)
    {
        selectionSystem.PushAsFirstProcessor(this);
    }
    
    public override bool ValidateSelection(int selectedEntity)
    {
        if (!world.HasIn<Cell>(selectedEntity)) return true;

        if (editorContext.CurrentMode == EditorContext.EditorMode.Brush)
        {
            var cellPosition = world.Comp<Cell>(selectedEntity).Position;
            if (string.IsNullOrEmpty(editorContext.CurrentSelectedTile)) return true;
            tileFactory.CreateTileFromID(editorContext.CurrentSelectedTile, cellPosition);
        }
        
        return true;
    }
}