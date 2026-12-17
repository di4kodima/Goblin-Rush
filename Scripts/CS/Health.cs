using Godot;
using System;

[GlobalClass]
public partial class Health : Resource
{
    [Export]
    public float MaxHP = 100;
    [Export]
    private float _hp = 100;
    public float CurentHP { get => _hp;
        set 
        {
            if (_hp != value)
                HPChanged.Invoke();
            if (value < 0)
            {
                _hp = 0;
                return;
            }
                if (value > MaxHP)
            {
                _hp = MaxHP;
                return;
            }
            _hp = value;
        } }

    public event Action ZeroHP;
    public event Action HPChanged;

    public void DealDamage(float damage)
    {
        CurentHP -= damage;

        if (CurentHP <= 0)
        {
            ZeroHP.Invoke();
        }
    }
}
