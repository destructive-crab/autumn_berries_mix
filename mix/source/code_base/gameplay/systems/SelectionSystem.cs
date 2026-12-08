using destruct.DI;
using destruct.ecs;
using destruct.scenes;
using destruct.postprocessing;
using mix.inputs;

namespace destruct.gameplay.systems;

public struct Selected { }
public struct Selectable { }

public abstract class SelectionProcessor
{
    public abstract bool Validate(int selectedEntity);
}

public sealed class SelectionSystem : ISystem, IInputsProcessSystem
{
    public string DebugName() => nameof(SelectionSystem);

    private ECSWorld world; 
    
    private IGeneralInputService inputService;
    
    private EntityComponentPool<Selected> selectedPool;

    private readonly List<int> hoveredEntitiesSorted = new();
    private int currentSelected = -1;
    
    private readonly List<SelectionProcessor> processors = new();
    private readonly Queue<SelectionProcessor> toRemove = new();

    [Inject]
    private void Inject(ECSWorld world, IGeneralInputService levelInputService)
    {
        this.world = world;
        selectedPool = world.Pool<Selected>();
        world.Filter()
            .In<Hovered>()
            .In<Selectable>()
            .Subscribe((e) =>
            {
                hoveredEntitiesSorted.Clear();
                hoveredEntitiesSorted.AddRange(e);
                hoveredEntitiesSorted.Sort((a,b) => UTL.CompareZOrderInPosition(a,b,world));
            });

        inputService = levelInputService;
    }

    public void PushAsLastProcessor(SelectionProcessor p)
    {
        processors.Add(p);
    }
    
    public void PushAsFirstProcessor(SelectionProcessor p)
    {
        processors.Insert(0, p);
    }
    
    public void RemoveProcessor(SelectionProcessor p)
    {
        toRemove.Enqueue(p);
    }

    public void PushProcessorAfter<TProcessor>(SelectionProcessor p)
        where TProcessor : SelectionProcessor
    {
        for (var i = 0; i < processors.Count; i++)
        {
            if (processors[i] is TProcessor)
            {
                processors.Insert(i+1, p);
                return;
            }
        }
    }
    
    public void PushProcessorBefore<TProcessor>(SelectionProcessor p)
        where TProcessor : SelectionProcessor
    {
        for (var i = 0; i < processors.Count; i++)
        {
            if (processors[i] is TProcessor)
            {
                processors.Insert(i, p);
                return;
            }
        }
    }
    
    public void ProcessInputs(bool guiWasOverlapped)
    {
        if (guiWasOverlapped) return;
        
        if (inputService.LeftMouseButtonDown)
        {
            foreach (int entity in hoveredEntitiesSorted)
            {
                if (currentSelected != -1)
                {
                    selectedPool.Remove(currentSelected);
                }
                
                foreach (SelectionProcessor processor in processors)
                    if (!processor.Validate(entity)) return;
                
                selectedPool.New(entity);
                currentSelected = entity;

                while (toRemove.TryDequeue(out var p))
                    processors.Remove(p);
                
                return;
            }
        }
    }
}