using Godot;

public partial class Cannonball : CharacterBody2D
{
	private Vector2 _direction;
	private Vector2 _targetPos;
	private Enemy _target;
	private float _damage;
	private float _distanceToTarget = float.MaxValue;

	[Export]
	public int Speed;

	public void setup(Vector2 position, float direction, Enemy target, Vector2 targetPos, float damage)
	{
		_targetPos = targetPos;
		_damage = damage;
		GlobalPosition = position;
		_direction = Vector2.Right.Rotated(direction);
		Rotation = direction;
		_target = target;
	}

	public override void _Process(double delta)
	{
		GlobalPosition += _direction * (float)delta * Speed;


		float newDistanceToTarget = (_targetPos - GlobalPosition).Length();
		if (newDistanceToTarget > _distanceToTarget)
		{
			QueueFree();
			if (_target != null)
			{
				if (IsInstanceValid(_target) && _target.IsInsideTree())
					_target?.HealthComponent.DealDamage(_damage);
			}
		}
		_distanceToTarget = newDistanceToTarget;
	}
}
