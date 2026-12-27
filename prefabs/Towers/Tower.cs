using Godot;

public abstract partial class Tower : Area2D
{
  [Export] public float Damage { get; private set; } = 25f;
  [Export] public FireZone FireZone { get; private set; }
  private int _cost;
  private TowerItem _upgradeNext;
  public TowerItem UpgradeNext => _upgradeNext;

  protected TowerItemState _towerItemState = TowerItemState.PREVIEW;
  protected Timer _reloadTimer;
  protected FireZone _fireZone;

  public void Setup(int Cost, TowerItem UpgradeNext)
  {
    _cost = Cost;
    _upgradeNext = UpgradeNext;
  }

  public void SetTowerItemState(TowerItemState state)
  {
    _towerItemState = state;
    ApplyStateToChildren(this, state);

    if (state == TowerItemState.PLACED)
    {
      _reloadTimer?.Start();
    }
    else
    {
      _reloadTimer?.Stop();
    }
  }

  private static void ApplyStateToChildren(Node root, TowerItemState state)
  {
    foreach (Node child in root.GetChildren())
    {
      if (child is ITowerStateListener listener)
      {
        listener.OnTowerStateChanged(state);
      }
      ApplyStateToChildren(child, state);
    }
  }

  abstract protected void OnReloadTimerTimeout();

  public void Sell()
  {
    if (TowerPlacer.Instance.ReleasePosition(this))
    {
      Player.Instance.Wallet.Value += _cost;
    }
  }

  public void Upgrade()
  {
    if (_upgradeNext == null) return;
    if (TowerPlacer.Instance.UpgradeTower(this, _upgradeNext) != null)
    {
      Player.Instance.Wallet.Value -= _upgradeNext.Cost;
    }
  }
}

public interface ITowerStateListener
{
  void OnTowerStateChanged(TowerItemState state);
}

public enum TowerItemState
{
  PREVIEW,
  PLACED
}