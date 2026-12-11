namespace destruct;

public struct DeathEntityWithAnimationSpawner
{
    public string AnimationContainerPath;
    public string Animation;

    public DeathEntityWithAnimationSpawner(string animationContainerPath, string animation)
    {
        AnimationContainerPath = animationContainerPath;
        Animation = animation;
    }
}