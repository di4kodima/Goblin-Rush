using Godot;
using System;

public partial class Enemy : PathFollow2D
{
    [Export] public AnimatedSprite2D AnimSprite;

    // Порог, чтобы анимация не дёргалась на диагоналях
    [Export] public float AxisDeadzone = 0.05f;

    private MoveComponent _moveComponent;
    public MoveComponent MoveComponent
    {
        get => _moveComponent;
    }

    private HealthComponent _healthComponent;
    public HealthComponent HealthComponent
    {
        get => _healthComponent;
    }

    public override void _Ready()
    {
        Rotates = false;
        Loop = false;

        _moveComponent = GetNode<MoveComponent>("MoveComponent");
        _healthComponent = GetNode<HealthComponent>("HealthComponent");
        _moveComponent.OnReachedEnd += OnReachedEnd;
        _healthComponent.HpDownToZero += OnHpEnded;
    }

    public override void _ExitTree()
    {
        _moveComponent.OnReachedEnd -= OnReachedEnd;
    }


    public override void _PhysicsProcess(double delta)
    {
        Vector2 deltaPos = _moveComponent.DeltaPos;
        if (deltaPos.LengthSquared() > 0.0001f)
        {
            UpdateAnimation(deltaPos);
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

    protected virtual void OnReachedEnd()
    {
        // Здесь можно снять HP базы, вызвать сигнал/событие и т.д.
        Events.Instance.EmitSignal(Events.SignalName.EnemyReachedBase, this);
        QueueFree();
    }

    protected virtual void OnHpEnded()
    {
        QueueFree();
    }
}
