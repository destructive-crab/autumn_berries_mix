using System.Numerics;
using destruct.DI;
using mix.gameplay.overlay;
using Raylib_cs;

namespace mix.inputs;

public sealed class UltimateInputService : IGeneralInputService, IGridInputService, IGameplayInputService, ICameraInputSystem
{
    [Inject] private Camera camera;

    public bool Stopped { get; private set; }

    public Vector2 ScreenMousePosition => Raylib.GetMousePosition();
    public Vector2 GlobalMousePosition => Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), camera.CurrentCamera);
    public bool LeftMouseButtonDown => !Stopped && Raylib.IsMouseButtonPressed(MouseButton.Left);
    public bool RightMouseButtonDown => !Stopped && Raylib.IsMouseButtonDown(MouseButton.Right);

    public Vector2 GetCameraPositionDelta()
    {
        if (!Raylib.IsMouseButtonDown(MouseButton.Right) || Stopped)
            return new(0, 0);
        
        Vector2 d = Raylib.GetMouseDelta();
        return d;
    }

    public float GetCameraZoomDelta()
    {
        if (Stopped) return 0;
        
        return Raylib.GetMouseWheelMoveV().Y;
    }

    public bool IsCellSelectionPressed()
    {
        return !Stopped && Raylib.IsMouseButtonReleased(MouseButton.Left);
    }
    
    public void StopPlayerInputs()
    {
        Stopped = true;
    }

    public void StartPlayerInputs()
    {
        Stopped = false;
    }
}