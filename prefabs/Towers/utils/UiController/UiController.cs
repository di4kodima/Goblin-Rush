using System.Runtime.Serialization;
using Godot;

public partial class UiController : Node, ITowerStateListener
{
	[Export] private Tower _actor;
	[Export] private HoverZone _hoverZone;
	private Timer _closeTimer;

	private bool _hoverZoneInside;
	private bool _radialInside;
	private bool _isPinned;
	private TowerItemState _state = TowerItemState.PREVIEW;

	public override void _Ready()
	{
		_closeTimer = new Timer { OneShot = true, WaitTime = 0.1f };
		AddChild(_closeTimer);

		_closeTimer.Timeout += OnCloseTimerTimeout;

		if (_hoverZone != null)
		{
			_hoverZone.MouseEntered += OnHoverZoneEntered;
			_hoverZone.MouseExited += OnHoverZoneExited;
		}

		if (RadialMenu.Instance != null)
		{
			GD.Print("Привязка успкешна");
			RadialMenu.Instance.MouseEntered += OnRadialEntered;
			RadialMenu.Instance.MouseExited += OnRadialExited;
		}

		RefreshMenu();
	}

	public override void _ExitTree()
	{
		CloseMenu();
		if (_closeTimer != null && IsInstanceValid(_closeTimer))
			_closeTimer.Stop();
		_closeTimer.Timeout -= OnCloseTimerTimeout;

		if (_hoverZone != null && IsInstanceValid(_hoverZone))
		{
			_hoverZone.MouseEntered -= OnHoverZoneEntered;
			_hoverZone.MouseExited -= OnHoverZoneExited;
		}

		if (RadialMenu.Instance != null && IsInstanceValid(RadialMenu.Instance))
		{
			RadialMenu.Instance.MouseEntered -= OnRadialEntered;
			RadialMenu.Instance.MouseExited -= OnRadialExited;
		}
	}

	public void OnTowerStateChanged(TowerItemState state)
	{
		_state = state;
		if (_state == TowerItemState.PREVIEW)
			_isPinned = false;

		RefreshMenu();
	}

	public void SetPinned(bool pinned)
	{
		_isPinned = pinned;
		RefreshMenu();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		var menu = RadialMenu.Instance;
		if (menu == null || !IsInstanceValid(menu))
			return;

		if (@event is InputEventMouseMotion)
		{
			if (menu.Visible && !menu.IsCursorInsideRing())
				OnRadialExited();
			return;
		}

		if (@event is InputEventMouseButton mouseEvent &&
				mouseEvent.Pressed &&
				mouseEvent.ButtonIndex == MouseButton.Left)
		{
			// Если меню принадлежит этому контроллеру и открыто — проверяем клик "вне"
			if (menu.UiController != this && menu.UiController != null)
				return;

			bool clickedInsideRadial = menu.IsCursorInsideRing();

			if (!clickedInsideRadial && !_hoverZoneInside)
			{
				_isPinned = false;
				_radialInside = false;
				_closeTimer.Stop();
				CloseMenu();
			}
			else if (_hoverZoneInside)
			{
				OpenMenu();
			}
		}
	}

	public bool IsNodeInsideTowerOrMenu(Node node)
	{
		if (node == null || !IsInstanceValid(node))
			return false;

		// Клик по самой башне или любому её дочернему элементу
		if (_actor != null && IsInstanceValid(_actor) && (node == _actor || _actor.IsAncestorOf(node)))
			return true;

		// Клик по самому RadialMenu или его кнопкам
		if (RadialMenu.Instance != null && IsInstanceValid(RadialMenu.Instance) &&
				(node == RadialMenu.Instance || RadialMenu.Instance.IsAncestorOf(node)))
			return true;

		return false;
	}


	private void OnHoverZoneEntered()
	{
		GD.Print("HOVER IN");
		_hoverZoneInside = true;
		// _closeTimer.Stop();
		// RefreshMenu();
	}

	private void OnHoverZoneExited()
	{
		GD.Print("HOVER OUT");
		_hoverZoneInside = false;
		ScheduleCloseIfNeeded();
	}

	private void OnRadialEntered()
	{
		GD.Print("Radial IN");
		_radialInside = true;
		_closeTimer.Stop();
		RefreshMenu();
	}

	private void OnRadialExited()
	{
		if (!_radialInside) return;
		GD.Print("Radial OUT");
		_radialInside = false;
		ScheduleCloseIfNeeded();
	}

	private void ScheduleCloseIfNeeded()
	{
		if (_state == TowerItemState.PREVIEW || _isPinned)
			return;

		if (!_hoverZoneInside && !_radialInside && IsInstanceValid(_closeTimer) && _closeTimer.IsInsideTree())
			_closeTimer.Start();
	}

	private void OnCloseTimerTimeout()
	{
		if (!_hoverZoneInside && !_radialInside && !_isPinned)
			RefreshMenu();
	}

	private void RefreshMenu()
	{
		if (RadialMenu.Instance == null)
			return;

		bool shouldShow = _state == TowerItemState.PLACED && (_isPinned || _hoverZoneInside || _radialInside || _closeTimer?.TimeLeft > 0);
		if (shouldShow) OpenMenu();
		else CloseMenu();
	}

	public void OpenMenu()
	{
		if (RadialMenu.Instance == null || _state == TowerItemState.PREVIEW)
			return;

		if (RadialMenu.Instance.UiController != null && RadialMenu.Instance.UiController != this) return;

		RadialMenu.Instance.UiController = this;
		RadialMenu.Instance.AttachToTower(_actor);
		RadialMenu.Instance.Visible = true;
	}

	public void CloseMenu()
	{
		if (RadialMenu.Instance == null || _state == TowerItemState.PREVIEW)
			return;

		RadialMenu.Instance.UiController = null;
		RadialMenu.Instance.Visible = false;
	}
}
