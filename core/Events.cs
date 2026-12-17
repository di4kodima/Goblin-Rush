using Godot;

public partial class Events : Node
{
	public static Events Instance { get; private set; }

	public override void _Ready()
	{
		Instance = this;
	}

	public override void _ExitTree()
	{
		Instance = null;
	}


	[Signal]
	public delegate void EnemyReachedBaseEventHandler(Enemy enemy);
}