using destruct.DI;
using destruct.ecs;
using destruct;
using destruct.gameplay.units;
using destruct.gameplay.units.ghost;
using destruct.gameplay.units.siberian;
using destruct.renderer;
using destruct.tweens;
using mix.code_base.editor;
using mix.code_base.gameplay.systems;
using mix.gameplay.abilities;
using Raylib_cs;

namespace mix.gameplay.overlay;

public struct TileIds
{
    //environment
    public const string AutumnTerrain = "autumn_terrain";
    public const string AutumnTree    = "autumn_tree";

    //player units
    public const string Chainy   = "chainy";
    public const string Siberian = "siberian";

    //enemy units
    public const string Ghost = "ghost";
}

public interface ITileFactory
{
    int CreateTileFromID(string id, int x, int y);
}

public sealed class TileFactory : ITileFactory
{
    [Inject] private ECSWorld world;

    public int CreateTileFromID(string id, Vec2I position) => CreateTileFromID(id, position.X, position.Y);
    public int CreateTileFromID(string id, int x, int y)
    {
        switch (id)
        {
            case TileIds.AutumnTerrain:
            {
                Entity e = world.New()
                    .With(new Position(x, y, Const.TerrainZ))
                    .With(Origin.Center())
                    .With(new DrawOffset(0, 50))
                    .With(Scale.One())
                    .With(Sprite.From(SpriteAssets.AutumnTerrain))
                    .With(new Tile(TileIds.AutumnTerrain))
                    .With(new TileWalkSound("assets/audio/autumn_grass_tile_walk.ogg"))
                    .With(new Name("Autumn Terrain"))
                    .With(new Description("Walkable terrain"));

                return e.Id;
            }
            case TileIds.AutumnTree:
            {
                Entity e = world.New()
                    .With(new Position(x, y, Const.EntitiesZ))
                    .With(Origin.CenterBottom())
                    .With(new Rotation())
                    .With(Scale.One())
                    .With(Sprite.From(SpriteAssets.AutumnTree))
                    .With(new DrawOffset(0, 40))
                    .With(new Name("Autumn Tree"))
                    .With(new Description("Tree"))
                    .With(new Tile(TileIds.AutumnTree))
                    .With<BlockCell>()
                    .With(new SinScaleTween(Random.Shared.Next(70, 90) / 10f))
                    .With(new SinRotationTween(5, Random.Shared.Next(20, 30) / 10f));

                return e.Id;
            }
            case TileIds.Chainy:
            {
                Entity tileEntity = world.New();
                
                tileEntity
                    .With<Chainy>()
                    .With(new Position(x, y, Const.EntitiesZ))
                    .With(Origin.CenterBottom())
                    .With(Scale.One())
                    .With<Rotation>()
                    .With(new SinScaleTween(3))
                    .With(Sprite.From(SpriteAssets.Chainy))
                    .With(new Tile(TileIds.Chainy))
                    .With<RendererColor>(new RendererColor(Color.White))
                    .With<BlockCell>()
                    .With<HitSound>(new HitSound(SFX.ChainyHit, 1))
                    .With(new Health(5,5))
                    .With(new Name("Chainy"))
                    .With(new Description("chain chain chain swag"))
                    .With((ref PlayerUnit u) =>
                         {
                             Entity moveAbility = world.New()
                                 .With(new UnitAbility(tileEntity.Id, "assets/units/player/move_ability.png"))
                                 .With(new Name("Move"))
                                 .With(new Description("Allows to move in every direction"))
                                 .With(new MoveAbility());
                             
                             Entity chainsawAttack = world.New()
                                 .With(new UnitAbility(tileEntity.Id, "assets/units/player/chainsaw_attack_ability.png"))
                                 .With(new BasicAttackSkill(1, SFX.Chainsaw));
                             
                             u.Default();
                             u.Abilities = [ moveAbility.Id, chainsawAttack.Id ];
                         });
                
                /*
                world.Pool<SpriteAnimation>().New(tileEntity, (ref SpriteAnimation animator) =>
                {
                    //animator.InitializeFromAse("assets/units/player/chainy.ase");
                    //animator.Play("idle");
                });
                
                tileEntity.With(new Animator("assets/units/player/chainy_by_mivioon.ase", 
                    ["move"],
                    new AnimatorState(["hit"], [], "hit"),
                    new AnimatorState(["basic_attack"], [], "basic_attack"),
                    new AnimatorState([], [new("move", true)], "move"),
                    new AnimatorState("idle")
                ));
                */
                return tileEntity.Id;
            }
            case TileIds.Siberian:
            {
                Entity tileEntity = world.New();
                
                tileEntity
                    .With(new Position(x, y, Const.EntitiesZ))
                    .With(Origin.CenterBottom())
                    .With(Scale.One())
                    .With<Rotation>()
                    .With(new SinScaleTween(3))
                    .With(Sprite.From(SpriteAssets.Siberian))
                    .With(new Tile(TileIds.Siberian))
                    .With<RendererColor>(new RendererColor(Color.White))
                    .With<BlockCell>()
                    .With<HitSound>(new HitSound(SFX.ChainyHit, 1))
                    .With(new Health(5,5))
                    .With(new Name("Siberian"))
                    .With(new Description("ohh"))
                    .With((ref PlayerUnit u) =>
                         {
                             Entity moveAbility = world.New()
                                 .With(new UnitAbility(tileEntity.Id, "assets/units/player/move_ability.png"))
                                 .With(new Name("Move"))
                                 .With(new Description("Allows to move in every direction"))
                                 .With(new MoveAbility());
                             
                             Entity pushAttack = world.New()
                                 .With(new UnitAbility(tileEntity.Id, "assets/units/player/push_attack.png"))
                                 .With(new Name("Push Attack"))
                                 .With(new Description("Damages and pushes away unit or other tile"))
                                 .With(new PushAttackSkill())
                                 .With(new Damage(1));
                             
                             u.Default();
                             u.Abilities = [ moveAbility.Id, pushAttack.Id ];
                         });
                
                /*
                world.Pool<SpriteAnimation>().New(tileEntity, (ref SpriteAnimation animator) =>
                {
                    //animator.InitializeFromAse("assets/units/player/chainy.ase");
                    //animator.Play("idle");
                });
                
                tileEntity.With(new Animator("assets/units/player/chainy_by_mivioon.ase", 
                    ["move"],
                    new AnimatorState(["hit"], [], "hit"),
                    new AnimatorState(["basic_attack"], [], "basic_attack"),
                    new AnimatorState([], [new("move", true)], "move"),
                    new AnimatorState("idle")
                ));
                */
                return tileEntity.Id;
            }
            case TileIds.Ghost:
            {
                Entity tileEntity = world.New();

                tileEntity
                    .With(new Position(x, y, Const.EntitiesZ))
                    .With(new Origin(0.5f, 1f))
                    .With(new RendererColor(Color.White))
                    .With(Scale.One())
                    .With<Rotation>()
                    .With(new SinScaleTween(3))
                    .With(Sprite.From(SpriteAssets.Ghost))
                    .With(new Tile(TileIds.Ghost))
                    .With<Pushable>()
                    .With<EnemyUnit>()
                    .With<Ghost>(new Ghost(1))
                    .With<HitSound>(new HitSound(SFX.GhostHit, 0.8f))
                    .With<BlockCell>()
                    .With(new Health(5, 5))
                    .With(new DeathEntityWithAnimationSpawner(AnimationContainerAssets.Ghost, "death"))
                    .With(new Name("Ghost"))
                    .With(new Description("oOooOooooooO"));
                
                return tileEntity.Id;
            }
        }

        throw new Exception($"Factory has no initializer for {id}");
    }

    public void CreateLevel(int positionX, int positionY, Level level)
    {
        for (int x = 0; x < level.Width; x++)
        { 
            for (int y = 0; y < level.Height; y++)
            {
                string[] cellTiles = level.Tiles[UTL.XYToIndex(x,y,level.Width,level.Height)];
                for (var i = 0; i < cellTiles.Length; i++)
                {
                    if (string.IsNullOrEmpty(cellTiles[i])) continue;
                    CreateTileFromID(cellTiles[i], positionX+x, positionY+y);
                }
            }
        }
    }
}