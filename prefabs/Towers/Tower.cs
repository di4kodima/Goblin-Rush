using Godot;
using System;

public abstract partial class Tower : Area2D
{
  [Export] public float Damage { get; set; } = 25f;
  protected TowerItemState _towerItemState = TowerItemState.PREVIEW;
  protected FireZone _fireZone;
    public event Action Placed;

  public void SetTowerItemState(TowerItemState state)
  {
    _towerItemState = state;
    ApplyStateToChildren(this, state);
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