using Godot;

public partial class Water : Node
{
	[Export] public float MinDelay { get; set; } = 0f;
	[Export] public float MaxDelay { get; set; } = 1.5f;
	[Export] public string AnimationName { get; set; } = "default";

	private AnimatedSprite2D _animSprite;
	private SceneTreeTimer _startTimer;

	public override void _Ready()
	{
		_animSprite = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
		if (_animSprite == null)
		{
			GD.PushWarning($"{Name}: не найден дочерний AnimatedSprite2D.");
			return;
		}

		_animSprite.Stop();

		float delay = (float)GD.RandRange(MinDelay, MaxDelay);
		if (delay <= 0f)
		{
			_animSprite.Play(AnimationName);
			return;
		}

		_startTimer = GetTree().CreateTimer(delay);
		_startTimer.Timeout += OnStartTimerTimeout;
	}

	public override void _ExitTree()
	{
		if (_startTimer != null && IsInstanceValid(_startTimer))
		{
			_startTimer.Timeout -= OnStartTimerTimeout;
		}
	}

	private void OnStartTimerTimeout()
	{
		if (_animSprite != null && IsInstanceValid(_animSprite))
		{
			_animSprite.Play(AnimationName);
		}
	}
}