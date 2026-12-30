using Godot;

public class EnemyData
{
	public PackedScene enemyScene;
	public NodePath path;
	public float delay;

	public EnemyData(PackedScene enemyScene, float delay, NodePath path)
	{
		this.enemyScene = enemyScene;
		this.delay = delay;
		this.path = path;
	}
}
