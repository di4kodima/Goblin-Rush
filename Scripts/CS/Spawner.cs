using Godot;
using Godot.Collections;
using System.Collections.Generic;

[GlobalClass]
public partial class Spawner : Node2D
{
    [Export]
    public Array<Wave> Waves { get; set; } = [];

    [Export]
    Godot.Timer timer;

    enum State { NoActive, SpawningWave }

    bool timerIsTimeout;
    State state = State.NoActive;

    List<Enemy> WaveEnemies = new List<Enemy>();

    public override void _Ready()
    {
        base._Ready();

        timer.Timeout += OnTimerTimeout;
        SpawnWave(0);
    }

    public void SpawnWave(int waveIndex)
    {
        Wave wave = Waves[waveIndex];
        foreach (var enemyData in wave.EnemyList)
        {
            for (int i = 0; i < enemyData.count; i++)
            {
                Enemy enemy = enemyData.enemy.Instantiate()  as Enemy;
                Path2D path = GetNode(enemyData.Path2D) as Path2D;

                WaveEnemies.Add(enemy);

                enemy.Visible = false;

                enemy.Position = path.Curve.GetPointPosition(0);


                path.AddChild(enemy);
                enemy.MoveComponent.IsStatic = true;

                timer.WaitTime = wave.SpawnTime / WaveEnemies.Count;
                timer.Start();
            }
        }
    }

    private void OnTimerTimeout()
    {
        if (WaveEnemies.Count == 0)
        {
            timer.Stop();
            return;
        }

        Enemy enemy = WaveEnemies[0];

        enemy.Visible = true;
        enemy.MoveComponent.IsStatic = false;

        WaveEnemies.Remove(enemy);

        timerIsTimeout = true;
    }
}