using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
    [Export] public float Speed = 120.0f;
    [Export] public PathFollow2D PathFollow;
    [Export] public AnimatedSprite2D AnimSprite;

    // Порог, чтобы анимация не дёргалась на диагоналях
    [Export] public float AxisDeadzone = 0.05f;

    public bool IsMoving = true;

    enum MoveDirection
    {
        Left,
        Right,
        Up,
        Down
    }

    public override void _Ready()
    {
        PathFollow ??= GetParent() as PathFollow2D;

        if (PathFollow != null)
        {
            PathFollow.Rotates = false;
            PathFollow.Loop = false;
        }
        base._Ready();
    }
    public override void _PhysicsProcess(double delta)
    {
        if (!IsMoving || PathFollow == null)
            return;

        float dt = (float)delta;
        Vector2 prevPos = PathFollow.GlobalPosition;

        PathFollow.Progress += Speed * dt;

        Vector2 deltaPos = PathFollow.GlobalPosition - prevPos;
        if (deltaPos.LengthSquared() > 0.0001f)
        {
            UpdateAnimation(deltaPos);
        }

        Curve2D curve = GetParentCurve();
        if (curve != null && PathFollow.Progress >= curve.GetBakedLength())
        {
            OnReachedEnd();
        }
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

    private Curve2D GetParentCurve()
    {
        if (PathFollow?.GetParent() is Path2D path2D)
        {
            return path2D.Curve;
        }

        return null;
    }

    protected virtual void OnReachedEnd()
    {
        IsMoving = false;
        // Здесь можно снять HP базы, вызвать сигнал/событие и т.д.
        Events.Instance?.EmitSignal(Events.SignalName.EnemyReachedBase, this);
        QueueFree();
    }
}
