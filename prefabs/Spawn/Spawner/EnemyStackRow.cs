using Godot;

[GlobalClass]
public partial class EnemyStackRow : Resource
{
  [Export] public EnemyRow enemyRow { get; private set; }
  [Export] public float delay { get; private set; }
}
