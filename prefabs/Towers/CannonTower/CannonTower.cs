using System.Collections.Generic;
using Godot;

public partial class CannonTower : Area2D
{
	[Export] public PackedScene ProjectileScene { get; set; }
	[Export] public float Damage { get; set; } = 25f;

	private Timer _reloadTimer;
	private readonly List<Enemy> _targetedEnemies = new();

	public override void _Ready()
	{
		_reloadTimer = GetNodeOrNull<Timer>("ReloadTimer");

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

	private void OnReloadTimerTimeout()
	{
		Enemy target = GetNextValidTarget();
		if (target == null)
			return;

		Vector2 targetPos = target is Node2D target2D ? target2D.GlobalPosition : GlobalPosition;
		Vector2 spawnPos = GlobalPosition - new Vector2(16, 0) + targetPos.Normalized() * 8;
		float angle = (targetPos - spawnPos).Angle();

		SpawnProjectile(spawnPos, angle, target.GlobalPosition);
	}

	private Enemy GetNextValidTarget()
	{
		for (int i = _targetedEnemies.Count - 1; i >= 0; i--)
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

	private void SpawnProjectile(Vector2 spawnPos, float angle, Vector2 target)
	{
		if (ProjectileScene == null)
			return;

		Node instance = ProjectileScene.Instantiate();
		Node container = GetTree().CurrentScene ?? GetParent();
		container?.AddChild(instance);

		if (instance is Projectile projectile)
		{
			projectile.setup(spawnPos, angle, target);
		}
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