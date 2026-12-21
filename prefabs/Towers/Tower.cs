using Godot;

public abstract partial class Tower : Area2D
{
  protected TowerItemState _towerItemState = TowerItemState.PREVIEW;
  public abstract void SetTowerItemState(TowerItemState state);
}

public enum TowerItemState
{
  PREVIEW,
  PLACED
}