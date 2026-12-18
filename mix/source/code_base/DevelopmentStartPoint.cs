using System.Reflection;
using destruct;
using destruct.assets;

public partial class DevelopmentStartPoint : GameStartPoint
{
    public override bool AllowDebug() => false;

    public override async void Complete()
    {
        Assets.Assembly = Assembly.GetExecutingAssembly();
        base.Complete();

        await Game.G<SceneSwitcher>().SwitchTo(new StartScreen());
    }
}