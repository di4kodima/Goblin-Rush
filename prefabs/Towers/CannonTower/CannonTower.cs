using System;
using System.Collections.Generic;
using Godot;

public partial class CannonTower : Area2D
{
	[Export] public float Damage { get; set; } = 25f;

	private Cannon _cannon;

	private Timer _reloadTimer;
	private readonly List<Enemy> _targetedEnemies = new();
	private Enemy _targetEnemy;

	public override void _Ready()
	{
		_reloadTimer = GetNodeOrNull<Timer>("ReloadTimer");
		_cannon = GetNode<Cannon>("Cannon");

		if (_reloadTimer != null)
		{
			_reloadTimer.Timeout += OnReloadTimerTimeout;
		}

		AreaEntered += OnAreaEntered;
		AreaExited += OnAreaExited;
	}

	public override void _ExitTree()
	{
		if (_reloadTimer != null)
		{
			_reloadTimer.Timeout -= OnReloadTimerTimeout;
		}

		AreaEntered -= OnAreaEntered;
		AreaExited -= OnAreaExited;
	}

	public override void _Process(double delta)
	{
		if (_targetEnemy == null || !IsInstanceValid(_targetEnemy) || !_targetEnemy.IsInsideTree())
		{
			_targetEnemy = null;
			return;
		}

		_cannon.AimTowards(_targetEnemy.GlobalPosition, delta, turnSpeedRadPerSec: 8f);
	}

	private void OnReloadTimerTimeout()
	{
		_targetEnemy = GetNextValidTarget();

		if (_targetEnemy == null)
			return;

		// Не стреляем в противоположную сторону, но и не требуем идеального 0.000 рад
		if (!_cannon.IsAimedAt(_targetEnemy.GlobalPosition, maxAngleErrorRad: 0.30f))
			return;

		_cannon.Shot(_targetEnemy);
	}


	private Enemy GetNextValidTarget()
	{
		if (_targetedEnemies.Contains(_targetEnemy)) return _targetEnemy;

		for (int i = 0; i < _targetedEnemies.Count; i--)
		{
			Enemy candidate = _targetedEnemies[i];
			if (candidate == null || !IsInstanceValid(candidate) || !candidate.IsInsideTree())
			{
				_targetedEnemies.RemoveAt(i);
				continue;
			}

			return candidate;
		}

		return null;
	}

	private void OnAreaEntered(Area2D area)
	{
		GD.Print($"Сигнал AreaEntered сработал! area={area.Name}, parent={area.GetParent()?.Name}");
		Enemy enemy = ResolveEnemy(area);
		if (enemy == null || !enemy.IsInGroup("enemies"))
			return;

		if (!_targetedEnemies.Contains(enemy))
		{
			_targetedEnemies.Add(enemy);
			GD.Print($"Вошла зона врага: {enemy.Name}, враги: {_targetedEnemies}");
		}
	}

	private void OnAreaExited(Area2D area)
	{
		Enemy enemy = ResolveEnemy(area);
		if (enemy == null)
			return;

		if (_targetedEnemies.Remove(enemy))
		{
			GD.Print($"Вышла зона врага: {enemy.Name}, враги: {_targetedEnemies.Count}");
		}
	}

	private static Enemy ResolveEnemy(Area2D area)
	{
		if (area == null || !IsInstanceValid(area))
			return null;

		Node candidate = area.GetParent() ?? area;
		if (candidate is Enemy enemy)
			return IsInstanceValid(enemy) ? enemy : null;
		return null;
	}
}