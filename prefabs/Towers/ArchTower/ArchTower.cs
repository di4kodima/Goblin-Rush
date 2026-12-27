using Godot;

public partial class ArchTower : Tower
{
	private Bow _bow;
	public Bow Bow => _bow;
	private Enemy _targetEnemy;

	public override void _Ready()
	{
		_reloadTimer = GetNodeOrNull<Timer>("ReloadTimer");
		_bow = GetNode<Bow>("Tower/Bow");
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

		_bow.AimTowards(_targetEnemy.GlobalPosition, delta, turnSpeedRadPerSec: 8f);
	}

	protected override void OnReloadTimerTimeout()
	{
		_targetEnemy = _fireZone.GetNextValidTarget();

		if (_targetEnemy == null)
			return;

		// Не стреляем в противоположную сторону, но и не требуем идеального 0.000 рад
		if (!_bow.IsAimedAt(_targetEnemy.GlobalPosition, maxAngleErrorRad: 0.30f))
			return;

		_bow.Shot(_targetEnemy);
	}
}