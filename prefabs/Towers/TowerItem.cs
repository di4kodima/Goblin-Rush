using Godot;

[GlobalClass]
public partial class TowerItem : Resource
{
  [Export] public string Name { get; private set; }
  [Export] public int Cost { get; private set; }
  [Export] public Texture2D Icon { get; private set; }
  [Export] public PackedScene TowerScene { get; private set; }
  [Export] public TowerItem UpgradeNext { get; private set; }
}