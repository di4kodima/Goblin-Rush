using System;
using Godot;

public partial class Wallet : Node
{
	private int _value = 0;

	[Export]
	private int StartMoney
	{
		get => Value;
		set => Value = value;
	}

	public int Value
	{
		get => _value;
		set
		{
			_value = Math.Max(0, value);
			Globals.Instance.SyncPlayerCoins();
		}
	}

	public bool Spend(int value)
	{
		if (_value < value) return false;
		_value -= value;
		return true;
	}

	public bool IsPurchaseAffordable(int cost)
	{
		return _value >= cost;
	}
}
