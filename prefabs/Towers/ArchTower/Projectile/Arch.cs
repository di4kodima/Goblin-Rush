using Godot;

public partial class Arch : CharacterBody2D
{
	private Vector2 _targetPos;
	private Enemy _target;
	private float _distanceToTarget = float.MaxValue;

	[Export]
	public int Speed;

	public void setup(Enemy target)
	{
		_target = target;
		_targetPos = target.GlobalPosition;
		LookAt(_targetPos);
	}

	public override void _Process(double delta)
    {
		MoveLocalX(Speed * (float)delta, false);
        float newDistanceToTarget = (_targetPos - GlobalPosition).Length();
        if (newDistanceToTarget > _distanceToTarget)
		{
			QueueFree();
			if (_target != null)
			{
				if (IsInstanceValid(_target) && _target.IsInsideTree())
					_target?.HealthComponent.DealDamage(20);
			}
		}
		_distanceToTarget = newDistanceToTarget;
	}
}
