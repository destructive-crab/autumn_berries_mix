using System.Numerics;
using System.Security.Cryptography;
using destruct.ecs;
using destruct.scenes;
using Raylib_cs;

namespace destruct.renderer;

public static class RendererUTL
{
    public static Vector2 GetRendererPosition(ECSWorld w, int entity)
    {
        if (w.HasIn<DrawOffset>(entity))
        {
            return w.Comp<Position>(entity).ToV2() * Global.PixelsPerUnit + w.Comp<DrawOffset>(entity).OffsetInPixels;
        }
        
        return w.Comp<Position>(entity).ToV2() * Global.PixelsPerUnit;
    }
}

public sealed class SpriteRendererSystem : ISystem, IWorldRendererSystem
{
    public string DebugName() => nameof(SpriteRendererSystem);
    
    private readonly ECSWorld world;
    
    private readonly EntityComponentPool<Sprite> texturesPool;
    private readonly EntityComponentPool<Position> positionPool;

    private readonly List<int> entities = new();
    
    public SpriteRendererSystem(ECSWorld world)
    {
        this.world = world;
        texturesPool = world.Pool<Sprite>();
        positionPool = world.Pool<Position>();
        
        world.Filter()
            .In<Sprite>()
            .In<Position>()
            .In<Origin>()
            .In<Scale>()
            .Subscribe(UpdateEntitiesToRender)
            .Evaluate();
    }

    private void UpdateEntitiesToRender(IEnumerable<int> entities)
    {
        this.entities.Clear();
        this.entities.AddRange(entities);
        
        this.entities.Sort((a, b) => UTL.CompareSpritesRendererOrder(a, b, world));
    }

    public void RenderWorld()
    {
        this.entities.Sort((a, b) => UTL.CompareSpritesRendererOrder(a, b, world));
        foreach (int entity in entities)
        {
            Sprite sprite = texturesPool.Get(entity);

            if (sprite.Fragment.Texture == null)
            {
                //LGR.PW($"Null texture on sprite of {entity}");
                continue;
            }
            if (sprite.Hidden) continue;
            
            Position position = positionPool.Get(entity);
            Vector2 origin = world.Comp<Origin>(entity).ToV2();
            Vector2 scale = world.Comp<Scale>(entity).ToV2();
            
            Color color = Color.White;
            if (world.HasIn<RendererColor>(entity)) color = world.Comp<RendererColor>(entity).Value;
            
            float rotation = 0;
            if (world.HasIn<Rotation>(entity)) rotation = world.Comp<Rotation>(entity).Angle;
            
            Rectangle destinationRect = new(RendererUTL.GetRendererPosition(world, entity), sprite.Fragment.Rect.Width, sprite.Fragment.Rect.Height);
            
            destinationRect.Width  *= scale.X;
            destinationRect.Height *= scale.Y;

            Rectangle sourceRect = sprite.Fragment.Rect;
            
            origin = new(origin.X * destinationRect.Width, origin.Y * destinationRect.Height);
            
            if (sprite.MirroredHorizontal)
            {
                sourceRect.Width *= -1;
                origin.X = destinationRect.Width - origin.X;
            }

            if (sprite.MirroredVertical)
            {
                sourceRect.Height *= -1;
                origin.Y = destinationRect.Height - origin.Y;
            }

            Raylib.DrawTexturePro(sprite.Fragment.Texture.Get(), sourceRect, destinationRect, origin, rotation, color);
        }
    }
}