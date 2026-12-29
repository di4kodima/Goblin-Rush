using Godot;

public partial class PlayerCamera : Camera2D
{
	[Export(PropertyHint.Range, "0,10,0.05")]
	public float Accelerate { get; set; } = 1.0f;

	[Export(PropertyHint.Range, "0.05,1,0.05")]
	public float ZoomStep { get; set; } = 0.1f;

	[Export(PropertyHint.Range, "0.1,10,0.1")]
	public float MinZoom { get; set; } = 1f;

	[Export(PropertyHint.Range, "0.1,10,0.1")]
	public float MaxZoom { get; set; } = 2.5f;

	[Export]
	public bool ScalePanSpeedWithZoom { get; set; } = true;

	private bool _isDrag = false;
	private bool _hasLimits = false;

	public void Setup(TileMapLayer tileMapLayer)
	{
		if (tileMapLayer?.TileSet == null)
			return;

		Rect2I usedRect = tileMapLayer.GetUsedRect();
		Vector2I tileSize = tileMapLayer.TileSet.TileSize;
		Vector2 globalScale = tileMapLayer.GlobalScale;
		Vector2 globalPos = tileMapLayer.GlobalPosition;

		LimitLeft = Mathf.RoundToInt(globalPos.X + usedRect.Position.X * tileSize.X * globalScale.X);
		LimitTop = Mathf.RoundToInt(globalPos.Y + usedRect.Position.Y * tileSize.Y * globalScale.Y);
		LimitRight = Mathf.RoundToInt(globalPos.X + usedRect.End.X * tileSize.X * globalScale.X);
		LimitBottom = Mathf.RoundToInt(globalPos.Y + usedRect.End.Y * tileSize.Y * globalScale.Y);
		_hasLimits = true;

		ClampPositionToLimits();
	}

	public override void _Ready()
	{
		ClampZoom(Zoom.X);
		ClampPositionToLimits();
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
				ClampPositionToLimits();
			}
			else if (mouseButtonEvent.Pressed && mouseButtonEvent.ButtonIndex == MouseButton.WheelDown)
			{
				SetZoomLevel(Zoom.X - ZoomStep);
				ClampPositionToLimits();
			}
		}

		if (@event is InputEventMouseMotion mouseMotionEvent && _isDrag)
		{
			float zoomFactor = ScalePanSpeedWithZoom && Zoom.X > 0.001f ? 1f / Zoom.X : 1f;
			Position -= mouseMotionEvent.Relative * Accelerate * zoomFactor;
			ClampPositionToLimits();
		}
	}

	private void ClampPositionToLimits()
	{
		if (!_hasLimits || !IsInsideTree())
			return;

		Vector2 viewportSize = GetViewportRect().Size;
		Vector2 halfView = viewportSize * 0.5f / Zoom;

		float minX = LimitLeft + halfView.X;
		float maxX = LimitRight - halfView.X;
		float minY = LimitTop + halfView.Y;
		float maxY = LimitBottom - halfView.Y;

		Vector2 pos = Position;

		if (minX <= maxX)
			pos.X = Mathf.Clamp(pos.X, minX, maxX);
		else
			pos.X = (LimitLeft + LimitRight) * 0.5f;

		if (minY <= maxY)
			pos.Y = Mathf.Clamp(pos.Y, minY, maxY);
		else
			pos.Y = (LimitTop + LimitBottom) * 0.5f;

		Position = pos;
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
