using Godot;
using System;

public partial class Enemy : PathFollow2D
{
    [Export] private float _hp = 100;
    [Export] public float Speed = 120.0f;
    [Export] public AnimatedSprite2D AnimSprite;

    // Порог, чтобы анимация не дёргалась на диагоналях
    [Export] public float AxisDeadzone = 0.05f;
    private HpBar _hpBar;

    public bool IsMoving = true;

    public Vector2 MoveDirection;

    public override void _Ready()
    {
        Rotates = false;
        Loop = false;

        _hpBar = GetNode<HpBar>("HpBar");
        base._Ready();
    }
    public override void _PhysicsProcess(double delta)
    {
        if (!IsMoving)
            return;

        float dt = (float)delta;
        Vector2 prevPos = GlobalPosition;

        Progress += Speed * dt;

        Vector2 deltaPos = GlobalPosition - prevPos;
        if (deltaPos.LengthSquared() > 0.0001f)
        {
            MoveDirection = deltaPos.Normalized();
            UpdateAnimation(deltaPos);
        }

        Curve2D curve = GetParentCurve();
        if (curve != null && Progress >= curve.GetBakedLength())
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
        if (GetParent() is Path2D path2D)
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

    public void DealDamage(float damage)
    {
        _hp -= damage;
        if (_hp <= 0) QueueFree();
        _hpBar.Value = _hp;
    }
}
