using Godot;

public partial class RadialMenu : Control
{
	public static RadialMenu Instance { get; private set; }

	private UiController _uiController;
	private Tower _targetTower;
	private float _outerRadius;

	private Button _sellButton;
	private Button _upgradeButton;

	public UiController UiController
	{
		get => _uiController;
		set
		{
			_uiController = value;
		}
	}

	public override void _Ready()
	{
		_outerRadius = Size.X / 2;
		_sellButton = GetNode<Button>("%SellButton");
		if (_sellButton != null) _sellButton.Pressed += OnSellButtonPressed;
		_upgradeButton = GetNode<Button>("%UpgradeButton");
		if (_upgradeButton != null) _upgradeButton.Pressed += OnUpgradeButtonPressed;
	}


	public override void _EnterTree()
	{
		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}
		Visible = false;
		Instance = this;
	}

	public override void _ExitTree()
	{
		if (Instance == this)
			Instance = null;
	}

	public override void _Process(double delta)
	{
		if (!Visible || _targetTower == null || !IsInstanceValid(_targetTower))
		{
			SetProcess(false);
			return;
		}

		SyncPosition();
	}

	public void AttachToTower(Tower tower)
	{
		_targetTower = tower;
		bool valid = _targetTower != null && IsInstanceValid(_targetTower);
		Visible = valid;
		SetProcess(valid);
		SyncPosition();
		UpdateUpgradeButton();
	}

	public void UpdateUpgradeButton()
	{
		if (_targetTower == null || !IsInstanceValid(_targetTower)) return;
		if (_targetTower.UpgradeNext == null)
		{
			_upgradeButton.Disabled = true;
			return;
		}
		bool isUpgradeAffordable = Player.Instance.Wallet.IsPurchaseAffordable(_targetTower.UpgradeNext.Cost);
		_upgradeButton.Disabled = !isUpgradeAffordable;
	}

	private void SyncPosition()
	{
		if (!IsInsideTree() || _targetTower == null || !IsInstanceValid(_targetTower))
			return;

		Scale = Vector2.One;
		_outerRadius = Size.X * 0.5f * Scale.X;

		Vector2 screenPos = GetViewport().GetCanvasTransform() * _targetTower.GlobalPosition;
		GlobalPosition = screenPos - Size * 0.5f;
	}

	public bool IsCursorInsideRing()
	{
		if (!Visible || !IsInsideTree())
			return false;

		Vector2 center = GlobalPosition + Size * 0.5f;
		float dist = GetGlobalMousePosition().DistanceTo(center);
		return dist <= _outerRadius;
	}

	private void OnSellButtonPressed()
	{
		if (_targetTower == null) return;
		_targetTower.Sell();
	}

	private void OnUpgradeButtonPressed()
	{
		if (_targetTower == null) return;
		_targetTower.Upgrade();
	}
}
