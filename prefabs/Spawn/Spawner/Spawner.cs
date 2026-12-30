using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class Spawner : Node2D
{
    [Export]
    public Array<Wave> Waves { get; set; } = [];

    [Export]
    Timer timer;

    enum State { NoActive, SpawningWave }

    bool timerIsTimeout;
    State state = State.NoActive;

    List<EnemyData> WaveEnemies = new();

    public override void _Ready()
    {
        base._Ready();

        timer.Timeout += OnTimerTimeout;
        SpawnWave(0);
    }

    public void SpawnWave(int waveIndex)
    {
        if (waveIndex < 0 || waveIndex >= Waves.Count)
        {
            GD.PushWarning($"SpawnWave: неверный waveIndex={waveIndex}, Waves.Count={Waves.Count}");
            return;
        }

        Wave wave = Waves[waveIndex];
        WaveEnemies.Clear();

        foreach (var item in wave.Items)
        {
            WaveEnemies.AddRange(item.GetEnemies());
        }
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        var item = WaveEnemies[0];
        var enemyScene = item.enemyScene;
        Enemy enemy = enemyScene.Instantiate<Enemy>();
        var path = GetNode<Path2D>(item.path);
        enemy.Position = path.Curve.GetPointPosition(0);

        path.AddChild(enemy);
        if (enemy.MoveComponent != null)
            enemy.MoveComponent.IsStatic = false;

        WaveEnemies.RemoveAt(0);
        if (WaveEnemies.Count <= 1)
            return;
        timer.WaitTime = WaveEnemies[0].delay;
        timer.Start();
    }

    private void OnTimerTimeout()
    {
        if (WaveEnemies.Count == 0)
        {
            timer.Stop();
            return;
        }
        SpawnEnemy();
    }
}