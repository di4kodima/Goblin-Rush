using Godot;
using System;

public partial class HealthComponent : Node
{
	[Signal] public delegate void HpUpdatedEventHandler(float value);
	[Signal] public delegate void HpDownToZeroEventHandler();

	private float _hp;

	public float Hp
	{
		get => _hp;
		set
		{
			if (_hp == value) return;
			_hp = Math.Max(0, value);
			EmitSignal(SignalName.HpUpdated, _hp);
			if (_hp == 0) EmitSignal(SignalName.HpDownToZero);
		}
	}

	private float _maxHp;
	[Export]
	public float MaxHp
	{
		get => _maxHp;
		set
		{
			_maxHp = Math.Max(0, value);
			Hp = Math.Min(_maxHp, _hp);
		}
	}

	public override void _Ready()
	{
		Hp = MaxHp;
	}

	public void DealDamage(float damage)
    {
        Hp -= damage;
	}
}
