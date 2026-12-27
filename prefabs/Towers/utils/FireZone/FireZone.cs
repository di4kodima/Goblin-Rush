using Godot;
using System.Collections.Generic;

public partial class FireZone : CollisionShape2D, ITowerStateListener
{
	[Export] private Area2D _actor;
	[Export] private HoverZone _hoverZone;
	[Export] public Color EnemyColorInFireZone { get; set; } = new Color(5.062f, 3.945f, 0.0f, 1.0f);

	private readonly List<Enemy> _targetedEnemies = new();
	private Enemy _targetEnemy;
	private TowerItemState _currentState = TowerItemState.PREVIEW;

	private RangeIndicator _rangeIndicator;
	public RangeIndicator RangeIndicator
	{
		get
		{
			if (_rangeIndicator == null) _rangeIndicator = GetNode<RangeIndicator>("RangeIndicator");
			return _rangeIndicator;
		}
	}

	private bool _isAreaSubscribed;
	private bool _isHoverZoneSubscribed;
	private bool _shouldHighlightEnemies;
	private bool _getShouldHighlightEnemies => _currentState == TowerItemState.PREVIEW || _shouldHighlightEnemies;

	public override void _Ready()
	{
		_rangeIndicator = GetNode<RangeIndicator>("RangeIndicator");
		_rangeIndicator.Setup(_hoverZone);
		_rangeIndicator.SetRadius(((CircleShape2D)Shape).Radius);
		SubscribeAreaEvents();
		SubscribeHoverZoneEvents();
	}

	public override void _ExitTree()
	{
		UnsubscribeAreaEvents();
		UnsubscribeHoverZoneEvents();
		ResetTargetedEnemiesHighlited();
		_targetedEnemies.Clear();
		_targetEnemy = null;
	}

	public Enemy GetNextValidTarget()
	{
		if (_targetedEnemies.Contains(_targetEnemy)) return _targetEnemy;

		for (int i = 0; i < _targetedEnemies.Count; i++)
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

	public void OnTowerStateChanged(TowerItemState state)
	{
		_currentState = state;
	}

	private void SubscribeAreaEvents()
	{
		if (_isAreaSubscribed || _actor == null)
			return;

		_actor.AreaEntered += OnAreaEntered;
		_actor.AreaExited += OnAreaExited;
		_isAreaSubscribed = true;
	}

	private void UnsubscribeAreaEvents()
	{
		if (!_isAreaSubscribed || _actor == null)
			return;

		_actor.AreaEntered -= OnAreaEntered;
		_actor.AreaExited -= OnAreaExited;
		_isAreaSubscribed = false;
	}

	private void OnAreaEntered(Area2D area)
	{
		Enemy enemy = ResolveEnemy(area);
		if (enemy == null || !enemy.IsInGroup("enemies"))
			return;

		if (!_targetedEnemies.Contains(enemy)) _targetedEnemies.Add(enemy);
		if (_getShouldHighlightEnemies) MakeTargetEnemieHighlited(enemy);
	}

	private void OnAreaExited(Area2D area)
	{
		Enemy enemy = ResolveEnemy(area);
		if (enemy == null)
			return;

		_targetedEnemies.Remove(enemy);
		if (_getShouldHighlightEnemies) ResetTargetEnemieHightlited(enemy);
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

	private void MakeTargetEnemieHighlited(Enemy enemy)
	{
		enemy.GetNode<AnimatedSprite2D>("AnimatedSprite2D").Modulate = EnemyColorInFireZone;
	}

	private void ResetTargetEnemieHightlited(Enemy enemy)
	{
		enemy.GetNode<AnimatedSprite2D>("AnimatedSprite2D").Modulate = new Color(1, 1, 1);
	}

	private void MakeTargetedEnemiesHighlited()
	{
		_targetedEnemies.ForEach(MakeTargetEnemieHighlited);
	}

	private void ResetTargetedEnemiesHighlited()
	{
		_targetedEnemies.ForEach(ResetTargetEnemieHightlited);
	}

	private void SubscribeHoverZoneEvents()
	{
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
		MakeTargetedEnemiesHighlited();
		_shouldHighlightEnemies = true;
	}

	private void OnHoverZoneMouseExited()
	{
		ResetTargetedEnemiesHighlited();
		_shouldHighlightEnemies = false;
	}
}
