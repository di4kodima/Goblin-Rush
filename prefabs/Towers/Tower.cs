using Godot;

public abstract partial class Tower : Area2D
{
  [Export] public float Damage { get; set; } = 25f;
  protected TowerItemState _towerItemState = TowerItemState.PREVIEW;
  protected Timer _reloadTimer;
  protected FireZone _fireZone;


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