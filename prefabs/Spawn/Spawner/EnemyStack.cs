using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

[GlobalClass]
public partial class EnemyStack : WaveItem
{
    [Export]
    EnemyStackRow[] enemyStackRows;
    [Export]
    int count;
    [Export]
    float delay;

    public override List<EnemyData> GetEnemies()
    {
        List<EnemyData> enemies = new();
        for (int i = 0; i < count; i++)
        {
            var enemiesInFirstRow = enemyStackRows[0].enemyRow.GetEnemies();
            if (i > 0) enemiesInFirstRow[0].delay += delay;

            enemies.AddRange(enemiesInFirstRow);
            for (int j = 1; j < enemyStackRows.Length; j++)
            {
                var enemyStackRow = enemyStackRows[j];
                var enemiesInRow = enemyStackRow.enemyRow.GetEnemies();
                enemiesInRow[0].delay += enemyStackRow.delay;
                enemies.AddRange(enemiesInRow);
            }
        }
        return enemies;
    }
}
