using destruct.debug;

namespace destruct.ecs;

public static class ECS
{
    public const int INVALID_ENTITY = -1;
    
    public static void ResetToInvalid(ref int id) => id = INVALID_ENTITY;
    public static bool IsInvalidEntityID(in int id) => id == INVALID_ENTITY;
}

public sealed class ECSWorld
{
    private readonly Dictionary<int, IEntityComponentPool> pools = new();
    private EntityData[] entities;
    
    private int lastEntityId = 0;
    
    private readonly Queue<int> freeEntities = new();

    private readonly List<Filter> filters = new();
    private bool filtersEvaluationBlocked = false;

    public ECSWorld()
    {
        entities = new EntityData[1000];
        
        for (var i = 0; i < entities.Length; i++)
            entities[i] = new();
    }

    public int EntitiesCount()
    {
        return lastEntityId - freeEntities.Count + 1;
    }

    public void FinishECSLogicUpdate()
    {
        foreach (IEntityComponentPool pool in pools.Values)
        {
            pool.ResetFlags();
        }
    }
    
    public bool EntityExists(int entity) => !ECS.IsInvalidEntityID(entity) && GetData(entity).World != null;
    
    public bool WasAddedTo<TComponent>(int entityId) 
        where TComponent : struct
    {
        return Pool<TComponent>().WasAdded(entityId);
    }

    public bool WasRemovedFrom<TComponent>(int entityId) 
        where TComponent : struct
    {
        return Pool<TComponent>().WasRemoved(entityId);
    }

    public Entity New()
    {
        int index = -1;
        if (freeEntities.TryDequeue(out var freeEntityId))
        {
            index = freeEntityId;
        }
        else
        {
            index = lastEntityId++;
        
            if (index >= entities.Length)
            {
                Array.Resize(ref entities, entities.Length * 2);
                
                for (var i = index; i < entities.Length; i++)
                    entities[i] = new();
            }
        }
        
        Entity entity = new(index, this);
        entities[index].World = this;
        
        return entity;
    }

    public void Delete(IEnumerable<int> entityIds)
    {
        foreach (int id in entityIds) Delete(id);
    }

    public void Delete(int entityId)
    {
        if (entityId < 0 || entityId > lastEntityId)
            throw new Exception($"Invalid entity id: {entityId}");
        if (entities[entityId].World == null)
            throw new Exception("Entity is not created or was destroyed");

        for (var i = 0; i < entities[entityId].Components.Count; i++)
        {
            var component = entities[entityId].Components[i];
            pools[component].Remove(entityId);
            i--;
        }

        entities[entityId].World = null;
    }

    public void DeleteAndResetId(ref int entityId)
    {
        Delete(entityId);
        ECS.ResetToInvalid(ref entityId);
    }

    public IEntityComponentPool Pool(int index)
    {
        return pools[index];
    }
    
    public ref TComponent Comp<TComponent>(int entityId) 
        where TComponent : struct 
        => ref Pool<TComponent>().Get(entityId);

    public ref TComponent GetOrAdd<TComponent>(int entityId)
        where TComponent : struct
    {
        if (!HasIn<TComponent>(entityId)) Pool<TComponent>().New(entityId);

        return ref Comp<TComponent>(entityId);
    }
    
    public void GetOrAdd<TComponent>(int entityId, ComponentConfiguration<TComponent> configurator)
        where TComponent : struct
    {
        if (!HasIn<TComponent>(entityId)) Pool<TComponent>().New(entityId);

        configurator.Invoke(ref Comp<TComponent>(entityId));
    }
    
    public bool HasIn<TComponent>(int entityId)
        where TComponent : struct
    {
        return Pool<TComponent>().Has(entityId);
    }

    public bool HasIn<TComponent1, TComponent2>(int entityId) 
        where TComponent1 : struct
        where TComponent2 : struct 
    {
        
        return HasIn<TComponent1>(entityId) && HasIn<TComponent2>(entityId);
    }
    
    public bool HasIn<TComponent1, TComponent2, TComponent3>(int entityId) 
        where TComponent1 : struct
        where TComponent2 : struct 
        where TComponent3 : struct
    {
        
        return HasIn<TComponent1>(entityId) && HasIn<TComponent2>(entityId) && HasIn<TComponent3>(entityId);
    }

    public void RemoveFrom<TComponent>(int entity)
        where TComponent : struct
    {
        Pool<TComponent>().Remove(entity);
    }
    
    public EntityComponentPool<TComponent> Pool<TComponent>()
        where TComponent : struct
    {
        int typeIndex = EntityComponent<TComponent>.TypeIndex;

        lock (pools)
        {
            if (!pools.ContainsKey(typeIndex))
            {
                EntityComponentPool<TComponent> pool = new(entities.Length / 2, entities.Length / 2, this);
                pools.Add(typeIndex, pool);
            }
        }
        
        return pools[typeIndex] as EntityComponentPool<TComponent>;
    }

    public IFilter Filter()
    {
        var filter = new Filter(this);
        filters.Add(filter);
        return filter;
    }

    public bool EntityHas<TComponent>(int entityId)
        where TComponent : struct
    {
         int typeIndex = EntityComponent<TComponent>.TypeIndex;
         return GetData(entityId).Components.Contains(typeIndex);
    }

    public bool EntityHas<TComponent>(in Entity entity)
        where TComponent : struct
    {
        return EntityHas<TComponent>(entity.Id);
    }

    public ref EntityData GetData(int entityId)
    {
        return ref entities[entityId];
    }

    public ref EntityData GetData(in Entity entity)
    {
        return ref entities[entity.Id];
    }

    public void AddComponentTo<TComponent>(int entityId) 
        where TComponent : struct
    {
        Pool<TComponent>().New(entityId);
    }
    
    public void AddComponentTo<TComponent>(int entityId, TComponent component) 
        where TComponent : struct
    {
        Pool<TComponent>().New(entityId, (ref TComponent c) => c = component);
    }
    
    public void AddComponentTo(int entityId, int componentIndex)
    {
        if (!EntityExists(entityId))
        {
            throw new Exception($"Can not add component to non existing entity {entityId}");
        }

        if (GetData(entityId).Components == null)
        {
            LGR.PM($"{entityId} ID NULL COMPONENTS LIST!! {entities.Length}");
        }
        
        GetData(entityId).Components.Add(componentIndex);
        
        EvaluateFiltersWith(componentIndex);
    }

    public void RemoveComponentFor(int entityId, int componentIndex)
    {
        GetData(entityId).Components.Remove(componentIndex);
        EvaluateFiltersWith(componentIndex);
    }

    public void BlockFiltersEvaluation()
    {
        filtersEvaluationBlocked = true;
    }

    public void UnblockFiltersEvaluationAndEvaluate()
    {
        filtersEvaluationBlocked = false;
        EvaluateAllFilters();
    }

    public void EvaluateAllFilters()
    {
        foreach (Filter filter in filters)
        {
            EvaluateFilter(filter);
        }
    }

    private void EvaluateFiltersWith(int componentIndex)
    {
        foreach (Filter filter in filters)
            if (filter.IncludedComponents.Contains(componentIndex) || filter.ExcludedComponents.Contains(componentIndex))
                filter.Evaluate();
    }

    public void EvaluateFilter(Filter filter)
    {
        if (filtersEvaluationBlocked) return;

        var changed = true;
        filter.TrackIsChanged();
        
        for (var i = 0; i <= lastEntityId; i++)
        {
            if (entities[i].World != null)
            {
                changed = filter.AddEntityAndTrackChanges(i, entities[i]);
            }
        }

        filter.FinishTracking();
        
        if(changed)
        {
            filter.InformSubscribers();
        }
    }
}