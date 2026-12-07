using Godot;

public partial class Button : Godot.Button
{

	private PackedScene _PlayScene = ResourceLoader.Load<PackedScene>("res://Scenes/game_level.tscn");

	public override void _Pressed()
	{
		Error err = GetTree().ChangeSceneToPacked(_PlayScene);
	}
}


