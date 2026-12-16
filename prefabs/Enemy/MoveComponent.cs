using Godot;
using System;

public partial class MoveComponent : Node
{

	[Export] private Enemy _actor;
	[Export] private int _speed;
	private bool _isStatic;
	private bool _isReady;

	[Export]
	public bool IsStatic
	{
		get => _isStatic;
		set
		{
			_isStatic = value;
			ApplyStaticState();
		}
	}

	public Vector2 MoveDirection;
	private Vector2 _deltaPos;
	public Vector2 DeltaPos
	{
		get
		{
			Vector2 prevPos = _actor.GlobalPosition;
			return _actor.GlobalPosition - prevPos;
		}
	}

	[Signal] public delegate void OnReachedEndEventHandler();

	public override void _Ready()
	{
		_isReady = true;
		ApplyStaticState();
	}

	private void ApplyStaticState()
	{
		if (!_isReady || _actor == null || !IsInstanceValid(_actor))
			return;

		_actor.ProcessMode = _isStatic
			? ProcessModeEnum.Disabled
			: ProcessModeEnum.Inherit;
	}

	public override void _Process(double delta)
	{
		_actor.Progress += _speed * (float)delta;

		Curve2D curve = GetParentCurve();
		if (curve != null && _actor.Progress >= curve.GetBakedLength())
		{
			EmitSignal(SignalName.OnReachedEnd);
		}
	}

	private Curve2D GetParentCurve()
	{
		if (_actor.GetParent() is Path2D path2D)
		{
			return path2D.Curve;
		}

		return null;
	}
}
