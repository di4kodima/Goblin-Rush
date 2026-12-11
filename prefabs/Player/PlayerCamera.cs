using Godot;

public partial class PlayerCamera : Camera2D
{
	[Export(PropertyHint.Range, "0,10,0.05")]
	public float Accelerate { get; set; } = 1.0f;

	[Export(PropertyHint.Range, "0.05,1,0.05")]
	public float ZoomStep { get; set; } = 0.1f;

	[Export(PropertyHint.Range, "0.1,10,0.1")]
	public float MinZoom { get; set; } = 0.5f;

	[Export(PropertyHint.Range, "0.1,10,0.1")]
	public float MaxZoom { get; set; } = 2.5f;

	[Export]
	public bool ScalePanSpeedWithZoom { get; set; } = true;

	private bool _isDrag = false;

	public override void _Ready()
	{
		ClampZoom(Zoom.X);
	}

	public override void _ExitTree()
	{
		SetDragging(false);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseButtonEvent)
		{
			if (mouseButtonEvent.ButtonIndex == MouseButton.Middle)
			{
				SetDragging(mouseButtonEvent.Pressed);
			}
			else if (mouseButtonEvent.Pressed && mouseButtonEvent.ButtonIndex == MouseButton.WheelUp)
			{
				SetZoomLevel(Zoom.X + ZoomStep);
			}
			else if (mouseButtonEvent.Pressed && mouseButtonEvent.ButtonIndex == MouseButton.WheelDown)
			{
				SetZoomLevel(Zoom.X - ZoomStep);
			}
		}

		if (@event is InputEventMouseMotion mouseMotionEvent && _isDrag)
		{
			float zoomFactor = ScalePanSpeedWithZoom && Zoom.X > 0.001f ? 1f / Zoom.X : 1f;
			Position -= mouseMotionEvent.Relative * Accelerate * zoomFactor;
		}
	}

	private void SetZoomLevel(float targetZoom)
	{
		float min = Mathf.Min(MinZoom, MaxZoom);
		float max = Mathf.Max(MinZoom, MaxZoom);
		float clamped = Mathf.Clamp(targetZoom, min, max);
		Zoom = new Vector2(clamped, clamped);
	}

	private void ClampZoom(float targetZoom)
	{
		SetZoomLevel(targetZoom);
	}

	private void SetDragging(bool dragging)
	{
		if (_isDrag == dragging)
			return;

		_isDrag = dragging;
		Input.SetDefaultCursorShape(_isDrag ? Input.CursorShape.Drag : Input.CursorShape.Arrow);
	}
}