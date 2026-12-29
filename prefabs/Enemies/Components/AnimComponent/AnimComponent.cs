using Godot;
using System;

public partial class AnimComponent : Node
{
    [Export] private Enemy _actor;
    [Export] private AnimatedSprite2D AnimSprite;
    [Export] private MoveComponent moveComponent;

    private Vector2 _lastPos;
    private Vector2 _deltaPos;
    private float AxisDeadzone = 0.05f;

    public override void _PhysicsProcess(double delta)
    {
        _deltaPos =  _actor.GlobalPosition - _lastPos;

        UpdateAnimation(_deltaPos.Normalized());

        _lastPos = _actor.GlobalPosition;

        base._PhysicsProcess(delta);
    }
    private void UpdateAnimation(Vector2 moveDelta)
    {
        if (AnimSprite == null)
            return;

        string animName = DirectionToAnim(moveDelta);
        if (AnimSprite.Animation != animName)
        {
            AnimSprite.Play(animName);
        }
    }

    private string DirectionToAnim(Vector2 dir)
    {
        if (Mathf.Abs(dir.X) > Mathf.Abs(dir.Y) + AxisDeadzone)
        {
            return dir.X > 0.0f ? "move_right" : "move_left";
        }

        return dir.Y > 0.0f ? "move_down" : "move_up";
    }

}
