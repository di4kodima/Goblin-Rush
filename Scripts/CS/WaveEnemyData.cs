using Godot;
using System;

[GlobalClass]
public partial class WaveEnemyData : Resource
{
    [Export]
    public NodePath enemy;
    [Export]
    public Godot.NodePath Path2D;
    [Export]
    public int count;
}
