using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

[GlobalClass]
public partial class EnemyStack : WaveItem
{
    [Export]
    EnemyRow[] enemyRows;
    [Export]
    int count;
    [Export]
    float delay;

    public override List<Tuple<PackedScene, float, NodePath>> GetEnemies()
    {
        List<Tuple<PackedScene, float, NodePath>> enemies = new();
        for (int i = 0; i < count; i++)
        {
            enemies.Concat(enemyRows[0].GetEnemies());
            for (int j = 1; j < enemyRows.Length; j++)
            {
                var e = enemyRows[j].GetEnemies();
                e[0] = Tuple.Create(e[0].Item1, e[0].Item2 + delay, e[0].Item3);
                enemies.AddRange(e);
            }
        }
        return enemies;
    }
}
