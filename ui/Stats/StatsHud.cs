using Godot;

public partial class StatsHud : MarginContainer
{
	private Label _hpLabel;
	private Label _coinsLabel;

	public override void _Ready()
	{
		_hpLabel = GetNode<Label>("%HpLabel");
		_coinsLabel = GetNode<Label>("%CoinsLabel");
		Globals.Instance.RegisterStatsHud(this);
	}

	public override void _ExitTree()
	{
		Globals.Instance.UnregisterStatsHud(this);
	}

	public void SetHp(int amount)
	{
		_hpLabel.Text = amount.ToString();
	}

	public void SetCoins(int amount)
	{
		_coinsLabel.Text = amount.ToString();
	}
}
