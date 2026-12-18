using Godot;

public partial class Projectile : CharacterBody2D
{
	private Vector2 _direction;
	private Vector2 _targetPos;
	private Enemy _target;
	private float _distanceToTarget = float.MaxValue;

	[Export]
	public int Speed;

	private Sprite2D _texture;

	public void setup(Vector2 position, float direction, Enemy target, Vector2 targetPos)
	{
        _targetPos = targetPos;
        GlobalPosition = position;
		_direction = Vector2.Right.Rotated(direction);
		Rotation = direction;
		_target = target;
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_texture = GetNode<Sprite2D>("Sprite2D");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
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
					_target?.HealthComponent.DealDamage(20);
            }
		}
		_distanceToTarget = newDistanceToTarget;
	}
}
