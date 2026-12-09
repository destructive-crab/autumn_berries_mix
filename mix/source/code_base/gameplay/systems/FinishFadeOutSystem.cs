using destruct;
using destruct.DI;
using destruct.scenes;
using Raylib_cs;

namespace mix.code_base.gameplay.systems;

public sealed class FinishFadeOutSystem : IPostWorldRendererSystem
{
    public string DebugName() => nameof(FinishFadeOutSystem);
    private float alpha = 0;
    private float speed = 2;

    [Inject] private ILevelScene levelScene;
    
    public void PostWorldRenderer()
    {
        if (levelScene.Finished)
        {
            alpha += Game.DeltaTime * speed;

            Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), new Color(0, 0, 0, alpha));
        }
    }
}