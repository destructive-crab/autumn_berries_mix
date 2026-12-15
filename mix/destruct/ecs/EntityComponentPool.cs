using destruct.debug;

namespace destruct.ecs;

public sealed class EntityComponentPool<TComponent> : IEntityComponentPool
    where TComponent : struct
{
    public Type Type { get; }
    public int Count => componentsCount - freeComponents.Count;

    private TComponent[] components;
    private int[] entityToComponent;
    
    private readonly Queue<int> freeComponents = new();
    
    private readonly HashSet<int> wereRemovedOnFrame = new();
    private readonly HashSet<int> wereAddedOnFrame = new();

    private int entitiesCapacity;
    private int poolCapacity;

    private int componentsCount = 0;

    public event Action<int> OnComponentDataChanged;
    
    public event Action<EntityComponentPool<TComponent>, int> OnNew;
    public event Action<EntityComponentPool<TComponent>, int> OnRemoved;
    
    private readonly ECSWorld world;

    public EntityComponentPool(int poolCapacity, int entitiesCapacity, ECSWorld world)
    {
        Type = typeof(TComponent);
        
        this.entitiesCapacity = entitiesCapacity;
        this.world = world;
        this.poolCapacity = poolCapacity;

        components = new TComponent[poolCapacity];
        entityToComponent = new int[entitiesCapacity];
    }

    private int GetNewComponentIndexFor(int entityId)
    {
        while(entityToComponent.Length <= entityId)
        {
            entitiesCapacity *= 2;
            Array.Resize(ref entityToComponent, entitiesCapacity);
        }
        
        if (entityToComponent[entityId] != 0)
            throw new Exception($"Component already added to {entityId}");
        
        int index = -1;
        if (freeComponents.Count > 0)
        {
            index = freeComponents.Dequeue();
        }
        else
        {
            componentsCount++;
            index = componentsCount;

            if (index >= components.Length)
            {
                poolCapacity *= 2;
                Array.Resize(ref components, poolCapacity);
                LGR.PM($"Pool capacity increased {poolCapacity} {components.Length} for index {index}");
            }
        }

        return index;
    }

    public void Changed(int entityId)
    {
        OnComponentDataChanged?.Invoke(entityId);
    }
    
    public int New(int entityId)
    {
        if (Has(entityId))
        {
            return GetIndex(entityId);
        }
        int index = GetNewComponentIndexFor(entityId);
        
        entityToComponent[entityId] = index;
        
        wereAddedOnFrame.Add(entityId);
        OnNew?.Invoke(this, entityId);

        world.AddComponentTo(entityId, EntityComponent<TComponent>.TypeIndex);
        
        return index;
    }


    public ref TComponent New(int entityId, ComponentConfiguration<TComponent> configuration)
    {
        int index = GetNewComponentIndexFor(entityId);
        
        entityToComponent[entityId] = index;
        configuration?.Invoke(ref components[index]);
        
        OnNew?.Invoke(this, entityId);

        world.AddComponentTo(entityId, EntityComponent<TComponent>.TypeIndex);
        wereAddedOnFrame.Add(entityId);
        
        return ref components[index];
    }
    
    public bool Has(int entityId)
    {
        return entityToComponent.Length > entityId && entityId >= 0 && entityToComponent[entityId] != 0;
    }
    
    public void Remove(int entityId)
    {
        if (!Has(entityId))
        {
            throw new Exception($"No component {typeof(TComponent).Name} attached to {entityId}. Can not remove it");
        }

        int componentIndex = GetIndex(entityId);
        components[componentIndex] = default;
        freeComponents.Enqueue(componentIndex);
        entityToComponent[entityId] = 0;

        wereRemovedOnFrame.Add(entityId);
        world.RemoveComponentFor(entityId, EntityComponent<TComponent>.TypeIndex);
        OnRemoved?.Invoke(this, entityId);
    }

    public bool WasAdded(int entityId)   => wereAddedOnFrame.Contains(entityId);
    public bool WasRemoved(int entityId) => wereRemovedOnFrame.Contains(entityId);

    public void ResetFlags()
    {
        wereAddedOnFrame.Clear();
        wereRemovedOnFrame.Clear();
    }
    
    public ref TComponent New(Entity entity, ComponentConfiguration<TComponent> configuration = null)
        => ref New(entity.Id, configuration);

    public object GetItem(int entityId)
    {
        return components[GetIndex(entityId)];
    }

    public ref TComponent Get(int entityId)
    {
        if (!Has(entityId))
            throw new Exception($"No component {typeof(TComponent).Name} attached to {entityId}");

        return ref components[GetIndex(entityId)];
    }
    

    private int GetIndex(int entityId) 
        => entityToComponent[entityId];
}