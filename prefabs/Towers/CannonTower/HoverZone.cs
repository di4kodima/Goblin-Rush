using Godot;

public partial class HoverZone : Area2D, ITowerStateListener
{
	private bool _isHovered;
	private bool _isHoverSubscribed;
	private TowerItemState _currentState = TowerItemState.PREVIEW;

	public bool IsHovered => _isHovered;

	public override void _Ready()
	{
		SubscribeHoverEvents();
		ApplyState(_currentState);
	}

	public override void _ExitTree()
	{
		UnsubscribeHoverEvents();
	}

	public void OnTowerStateChanged(TowerItemState state)
	{
		_currentState = state;
		ApplyState(state);
	}

	private void ApplyState(TowerItemState state)
	{
		bool isPreview = state == TowerItemState.PREVIEW;

		// Отключаем реакцию на курсор во время превью
		InputPickable = !isPreview;

		if (isPreview)
			_isHovered = false;
	}

	private void SubscribeHoverEvents()
	{
		if (_isHoverSubscribed)
			return;

		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
		_isHoverSubscribed = true;
	}

	private void UnsubscribeHoverEvents()
	{
		if (!_isHoverSubscribed)
			return;

		MouseEntered -= OnMouseEntered;
		MouseExited -= OnMouseExited;
		_isHoverSubscribed = false;
	}

	private void OnMouseEntered()
	{
		if (_currentState == TowerItemState.PREVIEW)
			return;

		_isHovered = true;
	}

	private void OnMouseExited()
	{
		_isHovered = false;
	}
}
