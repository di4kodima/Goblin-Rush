using Godot;

public interface ITowerStateListener
{
	void OnTowerStateChanged(TowerItemState state);
}

public partial class CannonTower : Tower
{
	[Export] public float Damage { get; set; } = 25f;

	private Cannon _cannon;

	private Timer _reloadTimer;
	private FireZone _fireZone;
	private Enemy _targetEnemy;

	public override void SetTowerItemState(TowerItemState state)
	{
		_towerItemState = state;
		ApplyStateToChildren(this, state);

		if (state == TowerItemState.PLACED)
		{
			_reloadTimer?.Start();
		}
		else
		{
			_reloadTimer?.Stop();
		}
	}

	private static void ApplyStateToChildren(Node root, TowerItemState state)
	{
		foreach (Node child in root.GetChildren())
		{
			if (child is ITowerStateListener listener)
			{
				listener.OnTowerStateChanged(state);
			}
			ApplyStateToChildren(child, state);
		}
	}

	public override void _Ready()
	{
		_reloadTimer = GetNodeOrNull<Timer>("ReloadTimer");
		_cannon = GetNode<Cannon>("Cannon");
		_fireZone = GetNode<FireZone>("FireZone");

		if (_reloadTimer != null) _reloadTimer.Timeout += OnReloadTimerTimeout;
	}

	public override void _ExitTree()
	{
		if (_reloadTimer != null) _reloadTimer.Timeout -= OnReloadTimerTimeout;
	}

	public override void _Process(double delta)
	{
		if (_towerItemState == TowerItemState.PREVIEW) return;
		if (_targetEnemy == null || !IsInstanceValid(_targetEnemy) || !_targetEnemy.IsInsideTree())
		{
			_targetEnemy = null;
			return;
		}

		_cannon.AimTowards(_targetEnemy.GlobalPosition, delta, turnSpeedRadPerSec: 8f);
	}

	private void OnReloadTimerTimeout()
	{
		_targetEnemy = _fireZone.GetNextValidTarget();

		if (_targetEnemy == null)
			return;

		// Не стреляем в противоположную сторону, но и не требуем идеального 0.000 рад
		if (!_cannon.IsAimedAt(_targetEnemy.GlobalPosition, maxAngleErrorRad: 0.30f))
			return;

		_cannon.Shot(_targetEnemy);
	}
}