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
	public RangeIndicator RangeIndicator { get => _rangeIndicator; }

	private bool _isAreaSubscribed;
	private bool _isHoverSubscribed;
	private bool _shouldHighlightEnemies =>
		_currentState == TowerItemState.PREVIEW || (_hoverZone != null && _hoverZone.IsHovered);

	public override void _Ready()
	{
		_rangeIndicator = GetNode<RangeIndicator>("RangeIndicator");
		_rangeIndicator.SetRadius(((CircleShape2D)Shape).Radius);
		_rangeIndicator.Setup(_hoverZone);
		SubscribeAreaEvents();
		SubscribeHoverEvents();
	}

	public override void _ExitTree()
	{
		UnsubscribeAreaEvents();
		UnsubscribeHoverEvents();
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
		if (_isAreaSubscribed)
			return;

		_actor.AreaEntered += OnAreaEntered;
		_actor.AreaExited += OnAreaExited;
		_isAreaSubscribed = true;
	}

	private void UnsubscribeAreaEvents()
	{
		if (!_isAreaSubscribed)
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
		if (_shouldHighlightEnemies) MakeTargetEnemieHighlited(enemy);
	}

	private void OnAreaExited(Area2D area)
	{
		Enemy enemy = ResolveEnemy(area);
		if (enemy == null)
			return;

		_targetedEnemies.Remove(enemy);
		if (_shouldHighlightEnemies) ResetTargetEnemieHightlited(enemy);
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

	private void SubscribeHoverEvents()
	{
		if (_hoverZone == null || _isHoverSubscribed)
			return;

		_hoverZone.MouseEntered += OnMouseEntered;
		_hoverZone.MouseExited += OnMouseExited;
		_isHoverSubscribed = true;
	}

	private void UnsubscribeHoverEvents()
	{
		if (_hoverZone == null || !_isHoverSubscribed)
			return;

		_hoverZone.MouseEntered -= OnMouseEntered;
		_hoverZone.MouseExited -= OnMouseExited;
		_isHoverSubscribed = false;
	}

	private void OnMouseEntered()
	{
		MakeTargetedEnemiesHighlited();
	}

	private void OnMouseExited()
	{
		ResetTargetedEnemiesHighlited();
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
}
