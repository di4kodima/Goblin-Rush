using Godot;
using System;

public partial class Enemy : PathFollow2D
{
    [Export] public int MoneyAward = 15;
    // Порог, чтобы анимация не дёргалась на диагоналях
    [Export] public float AxisDeadzone = 0.05f;

    private MoveComponent _moveComponent;
    public MoveComponent MoveComponent
    {
        get
        {
            if (_moveComponent is null)
                _moveComponent = GetNode<MoveComponent>("MoveComponent");
            return _moveComponent;
        }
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

    protected virtual void OnReachedEnd()
    {
        // Здесь можно снять HP базы, вызвать сигнал/событие и т.д.
        Events.Instance.EmitSignal(Events.SignalName.EnemyReachedBase, this);
        QueueFree();
    }

    protected virtual void OnHpEnded()
    {
        QueueFree();
        Player.Instance.Wallet.Value += MoneyAward;
    }
}
