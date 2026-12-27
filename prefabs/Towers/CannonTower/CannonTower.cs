using Godot;

public partial class CannonTower : Tower
{
	private Cannon _cannon;
	private Enemy _targetEnemy;
	private Timer _reloadTimer;


    public override void _Ready()
	{
		_reloadTimer = GetNodeOrNull<Timer>("ReloadTimer");
		_cannon = GetNode<Cannon>("Tower/Cannon");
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

	protected void OnReloadTimerTimeout()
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