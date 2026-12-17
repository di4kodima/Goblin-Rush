using Godot;

public partial class Globals : Node
{
	public static Globals Instance { get; private set; }

	private int _health = 0;
	private StatsHud _statsHud;

	public override void _Ready()
	{
		Instance = this;
		_statsHud = GetNodeOrNull<StatsHud>("StatsHud");

		if (Events.Instance != null)
		{
			Events.Instance.EnemyReachedBase += OnEnemyReachedBase;
		}

		SyncPlayerCoins();
	}

	public override void _ExitTree()
	{
		if (Events.Instance != null)
		{
			Events.Instance.EnemyReachedBase -= OnEnemyReachedBase;
		}

		if (Instance == this)
		{
			Instance = null;
		}
	}

	public void RegisterStatsHud(StatsHud hud)
	{
		_statsHud = hud;
		SyncPlayerStats();
	}

	public void UnregisterStatsHud(StatsHud hud)
	{
		if (_statsHud == hud)
		{
			_statsHud = null;
		}
	}

	public void SyncPlayerCoins()
	{
		if (_statsHud == null || !IsInstanceValid(_statsHud))
			return;

		int coins = Player.Instance?.Wallet?.Value ?? 0;
		_statsHud.SetCoins(coins);
	}

	public void SyncPlayerHp()
	{
		if (_statsHud == null || !IsInstanceValid(_statsHud))
			return;

		int hp = Player.Instance?.Hp ?? 0;
		_statsHud.SetHp(hp);
	}

	public void SyncPlayerStats()
	{
		SyncPlayerCoins();
		SyncPlayerHp();
	}

	private void OnEnemyReachedBase(Enemy enemy)
	{
		GD.Print("Враг зашел в крепость!", enemy);
		Player.Instance.TakeDamage(1);
	}
}
