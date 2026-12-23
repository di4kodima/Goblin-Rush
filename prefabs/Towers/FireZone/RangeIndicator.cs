using Godot;

public partial class RangeIndicator : Node2D, ITowerStateListener
{
	public HoverZone HoverZone { get; set; }
	[Export] public float Radius { get; set; } = 180f;
	[Export] public Color FillColor { get; set; } = new Color(0.2f, 0.8f, 1.0f, 0.14f);
	[Export] public Color BorderColor { get; set; } = new Color(0.2f, 0.8f, 1.0f, 0.75f);
	[Export] public float BorderWidth { get; set; } = 2f;

	private bool _isHoverSubscribed;

	public override void _Ready()
	{ }

	public void Setup(HoverZone HoverZone)
	{
		this.HoverZone = HoverZone;
		SubscribeHoverEvents();
	}

	public override void _ExitTree()
	{
		UnsubscribeHoverEvents();
	}

	public void OnTowerStateChanged(TowerItemState state)
	{
		GD.Print($"OnTowerStateChanged {state}");
		if (state == TowerItemState.PREVIEW) Visible = true;
		else Visible = false;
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

	private void SubscribeHoverEvents()
	{
		if (HoverZone == null || _isHoverSubscribed)
			return;

		HoverZone.MouseEntered += OnMouseEntered;
		HoverZone.MouseExited += OnMouseExited;
		_isHoverSubscribed = true;
	}

	private void UnsubscribeHoverEvents()
	{
		if (HoverZone == null || !_isHoverSubscribed)
			return;

		HoverZone.MouseEntered -= OnMouseEntered;
		HoverZone.MouseExited -= OnMouseExited;
		_isHoverSubscribed = false;
	}

	private void OnMouseEntered()
	{
		Visible = true;
	}

	private void OnMouseExited()
	{
		Visible = false;
	}
}
