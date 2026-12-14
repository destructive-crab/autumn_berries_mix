namespace mix.inputs;

public interface IGameplayInputService
{
    bool Stopped { get; }
    void StopPlayerInputs();
    void StartPlayerInputs();
}