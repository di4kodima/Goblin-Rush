using System;
using Godot;

public partial class Wallet : Node
{
	private int _value = 0;

	[Export(PropertyHint.Range, "0,9999,1")]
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
			HotBar.Instance?.UpdateTowerButtons();
			RadialMenu.Instance?.UpdateUpgradeButton();
		}
	}

	public bool Spend(int value)
	{
		if (_value < value) return false;
		Value -= value;
		return true;
	}

	public bool IsPurchaseAffordable(int cost)
	{
		return _value >= cost;
	}
}
