using destruct.debug;
using destruct.DI;
using destruct.ecs;
using destruct.gameplay.systems;
using destruct.imgui;
using destruct.scenes;
using mix.gameplay.abilities;
using Raylib_cs;

namespace mix.code_base.gameplay.systems;

public struct ComponentReference
{
    public int ComponentId;

    public ComponentReference(int componentId)
    {
        ComponentId = componentId;
    }

    public static ComponentReference Create<TComponent>() 
        where TComponent : struct
    {
        return new(EntityComponent<TComponent>.TypeIndex);
    }
}

public sealed class PlayerUnitGUISystem : IGUISystem
{
    public string DebugName() => nameof(PlayerUnitGUISystem);

    private IFilter abilities;
    
    private int currentSkill = -1;
    private ECSWorld world;

    [Inject]
    private void Inject(ECSWorld world)
    {
        this.world = world;
        abilities = world
            .Filter()
            .In<UnitAbility>()
            .Evaluate();
    }
    
    public void DrawGUI()
    {
        deGUI.BeginContainer(0, deGUI.ConH() - 140, 350, 140);
        {
            deGUI.ContainerBorder();
            deGUI.FillContainer(new Color(0, 0, 0, 100));
            

            if (!world.HasIn<Selected>(currentSkill))
                ECS.ResetToInvalid(ref currentSkill);
            
            foreach (int entity in abilities.Entities)
            {
                ref UnitAbility skill = ref world.Comp<UnitAbility>(entity);
                
                if (!world.HasIn<Selected>(skill.OwnerUnit)) continue;
                
                if (currentSkill == entity && 
                    deGUI.ImageButton(skill.SelectedIcon, 10 + deGUI.NextX(), 10, 60, 60))
                {
                    world.RemoveFrom<Selected>(entity);
                    
                    ECS.ResetToInvalid(ref currentSkill);
                }
                else if(currentSkill != entity && deGUI.ImageButton(skill.DefaultIcon, 10 + deGUI.NextX(), 10, 60, 60))
                {
                    if (!ECS.IsInvalidEntityID(currentSkill) && world.HasIn<Selected>(currentSkill))
                    {
                        world.RemoveFrom<Selected>(currentSkill);
                    }
                    
                    world.AddComponentTo<Selected>(entity);

                    currentSkill = entity;
                }
            } 
        }
        deGUI.EndContainer();
    }
}