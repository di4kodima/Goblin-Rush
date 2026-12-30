using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class EnemyRow : WaveItem
{
    [Export]
    public PackedScene enemy;
    [Export]
    public int count;
    [Export]
    public float delay;
    [Export]
    public NodePath path;

    public override List<Tuple<PackedScene, float, NodePath>> GetEnemies()
    {
        List<Tuple<PackedScene, float, NodePath>> enemies = new();
        for (int i = 0; i < count; i++)
        {
            enemies.Add(new Tuple<PackedScene, float, NodePath>(enemy, delay, path));
        }
        return enemies;
    }
}
