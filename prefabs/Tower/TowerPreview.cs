using Godot;

public partial class TowerPreview : Node2D
{
	[Export] public Color ValidColor { get; set; } = new(0.3f, 1.0f, 0.3f, 0.6f);
	[Export] public Color InvalidColor { get; set; } = new(1.0f, 0.3f, 0.3f, 0.6f);

	private Vector2 _lastPos = new(float.MinValue, float.MinValue);

	public override void _Ready()
	{
		Visible = true;
	}

	public void Move(Vector2 globalPos, bool canPlace)
	{
		Visible = true;
		Modulate = canPlace ? ValidColor : InvalidColor;

		if (_lastPos.IsEqualApprox(globalPos))
			return;

		_lastPos = globalPos;
		GlobalPosition = globalPos;
	}

	public void HidePreview()
	{
		Visible = false;
		_lastPos = new(float.MinValue, float.MinValue);
	}
}