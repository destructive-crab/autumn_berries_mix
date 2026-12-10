namespace destruct.postprocessing;

public struct AnimationClip
{
    public string Name;
    public AnimationClipFrame[] Frames;
    public bool Cycle;

    public int DurationMS()
    {
        int total = 0; 
        foreach (AnimationClipFrame frame in Frames) total += frame.FrameDurationMS;
        return total;
    }
}