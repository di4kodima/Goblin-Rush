using Godot;

[GlobalClass]
public partial class TowerItem : Resource
{
  [Export] public string Name { get; set; }
  [Export] public int Cost { get; set; }
  [Export] public Texture2D Icon { get; set; }
  [Export] public PackedScene TowerScene { get; set; }
  [Export] public PackedScene PreviewScene { get; set; } // Необязательно: если пусто, возьмётся TowerScene
}