namespace destruct.postprocessing;

public struct SpriteAnimation
{
    public bool Paused;
    
    public AnimationClip Clip;
    
    public int ClipFrame;
    
    public float TimeLeftToNextFrame;

    public bool IsEmpty() => string.IsNullOrEmpty(Clip.Name);

    public SpriteAnimation(AnimationClip clip)
    {
        Clip = clip;
    }

    public void SetClip(AnimationClip clip)
    {
        Clip = clip;
        ClipFrame = -1;
    }
}