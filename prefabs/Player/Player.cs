using Godot;
using System;

public partial class Player : Node
{
	public static Player Instance { get; private set; }
	public Wallet Wallet { get; private set; }
	private int _hp;

	[Export]
	public int Hp
	{
		get => _hp;
		set
		{
			_hp = value;
			Globals.Instance.SyncPlayerHp();
		}
	}

	private PlayerCamera _playerCamera;

	[Export]
	private TileMapLayer TileMapLayer = null;

	[Signal] delegate void HpEndedEventHandler();

	public override void _Ready()
	{
		Instance = this;
		Wallet = GetNode<Wallet>("Wallet");
		Globals.Instance.SyncPlayerStats();
		HotBar.Instance?.UpdateTowerButtons();

		_playerCamera = GetNode<PlayerCamera>("PlayerCamera");
		_playerCamera?.Setup(TileMapLayer);
	}

	public override void _ExitTree()
	{
		if (Instance == this) Instance = null;
	}

	public void TakeDamage(int amount)
	{
		Hp = Math.Max(0, Hp - amount);
		if (Hp == 0) EmitSignal(SignalName.HpEnded);
	}
}
