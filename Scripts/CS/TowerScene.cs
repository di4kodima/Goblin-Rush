using Godot;
using System;

public partial class TowerScene : Node2D
{
    [Export]
    public Area2D area;
    Enemy target;

    public override void _Ready()
    {
        area.BodyEntered += OnBodyEntered;
        area.BodyExited += OnBodyExit;
        base._Ready();
    }

    private void OnBodyExit(Node2D body)
    {
        if (body == null) return;
        if (body == target)
        {
            target = null;
        }
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body == null) return;
        if (body is Enemy)
        {
            target = (Enemy)body;
        }
    }
}
