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

    public override List<EnemyData> GetEnemies()
    {
        List<EnemyData> enemies = new();
        for (int i = 0; i < count; i++)
        {
            enemies.Add(new EnemyData(enemy, delay, path));
        }
        return enemies;
    }
}
