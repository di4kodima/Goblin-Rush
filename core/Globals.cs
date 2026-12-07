using Godot;
public partial class Globals : Node
{
	private int _health = 0;

	public override void _Ready()
	{
		Events.Instance.EnemyReachedBase += (Enemy enemy) => GD.Print("Враг зашел в крепость!", enemy);
	}
}
