using Godot;
using System;

[GlobalClass]
public partial class WaveEnemyData : Resource
{
    [Export]
    public PackedScene enemy;
    [Export]
    public Godot.NodePath Path2D;
    [Export]
    public int count;
}
