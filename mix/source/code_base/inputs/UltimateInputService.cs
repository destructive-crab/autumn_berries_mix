using System.Numerics;
using destruct.DI;
using mix.gameplay.overlay;
using Raylib_cs;

namespace mix.inputs;

public sealed class UltimateInputService : IGeneralInputService, IGridInputService, IGameplayInputService, ICameraInputSystem
{
    [Inject] private Camera camera;
    
    private bool stopped = false;

    public Vector2 ScreenMousePosition => Raylib.GetMousePosition();
    public Vector2 GlobalMousePosition => Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), camera.CurrentCamera);
    public bool LeftMouseButtonDown => !stopped && Raylib.IsMouseButtonPressed(MouseButton.Left);
    public bool RightMouseButtonDown => !stopped && Raylib.IsMouseButtonDown(MouseButton.Right);

    public Vector2 GetCameraPositionDelta()
    {
        if (!Raylib.IsMouseButtonDown(MouseButton.Right) || stopped)
            return new(0, 0);
        
        Vector2 d = Raylib.GetMouseDelta();
        return d;
    }

    public float GetCameraZoomDelta()
    {
        if (stopped) return 0;
        
        return Raylib.GetMouseWheelMoveV().Y;
    }

    public bool IsCellSelectionPressed()
    {
        return !stopped && Raylib.IsMouseButtonReleased(MouseButton.Left);
    }

    public void Stop()
    {
        stopped = true;
    }
}