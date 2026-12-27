using Godot;

public partial class RangeIndicator : Node2D
{
	[Export] public float Radius { get; set; } = 180f;
	[Export] public Color FillColor { get; set; } = new Color(0.2f, 0.8f, 1.0f, 0.14f);
	[Export] public Color BorderColor { get; set; } = new Color(0.2f, 0.8f, 1.0f, 0.75f);
	[Export] public float BorderWidth { get; set; } = 2f;

	private HoverZone _hoverZone;
	private bool _isHoverZoneSubscribed;

	public void Setup(HoverZone hoverZone)
	{
		_hoverZone = hoverZone;
		SubscribeHoverZoneEvents();
	}

	public override void _ExitTree()
	{
		UnsubscribeHoverZoneEvents();
	}

	public void SetRadius(float radius)
	{
		Radius = radius;
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawCircle(Vector2.Zero, Radius, FillColor);
		DrawArc(Vector2.Zero, Radius, 0f, Mathf.Tau, 64, BorderColor, BorderWidth, antialiased: true);
	}

	private void SubscribeHoverZoneEvents()
	{
		GD.Print($"{_isHoverZoneSubscribed}, {_hoverZone}");
		if (_isHoverZoneSubscribed || _hoverZone == null) return;
		_hoverZone.MouseEntered += OnHoverZoneMouseEntered;
		_hoverZone.MouseExited += OnHoverZoneMouseExited;
		_isHoverZoneSubscribed = true;
	}

	private void UnsubscribeHoverZoneEvents()
	{
		if (!_isHoverZoneSubscribed || _hoverZone == null) return;
		_hoverZone.MouseEntered -= OnHoverZoneMouseEntered;
		_hoverZone.MouseExited -= OnHoverZoneMouseExited;
	}

	private void OnHoverZoneMouseEntered()
	{
		Visible = true;
	}

	private void OnHoverZoneMouseExited()
	{
		Visible = false;
	}
}
