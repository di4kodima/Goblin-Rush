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
        if (waveIndex < 0 || waveIndex >= Waves.Count)
        {
            GD.PushWarning($"SpawnWave: неверный waveIndex={waveIndex}, Waves.Count={Waves.Count}");
            return;
        }

        Wave wave = Waves[waveIndex];
        WaveEnemies.Clear();

        foreach (var enemyData in wave.EnemyList)
        {
            if (enemyData?.enemy == null)
            {
                GD.PushWarning("SpawnWave: не задан enemy PackedScene.");
                continue;
            }

            Path2D path = GetNodeOrNull<Path2D>(enemyData.Path2D);
            if (path == null)
            {
                GD.PushWarning($"SpawnWave: не найден Path2D по пути '{enemyData.Path2D}' от узла '{Name}'.");
                continue;
            }

            for (int i = 0; i < enemyData.count; i++)
            {
                Enemy enemy = enemyData.enemy.Instantiate<Enemy>();
                enemy.Visible = false;
                enemy.Position = path.Curve.GetPointPosition(0);

                path.AddChild(enemy);
                if (enemy.MoveComponent != null)
                    enemy.MoveComponent.IsStatic = true;

                WaveEnemies.Add(enemy);
            }
        }

        GD.Print($"SpawnWave: подготовлено врагов={WaveEnemies.Count}, SpawnTime={wave.SpawnTime}");

        if (WaveEnemies.Count > 0 && timer != null)
        {
            timer.OneShot = false;
            timer.WaitTime = Mathf.Max(0.01f, wave.SpawnTime);
            timer.Start();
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
        WaveEnemies.RemoveAt(0);

        if (IsInstanceValid(enemy))
        {
            enemy.Visible = true;
            enemy.MoveComponent.IsStatic = false;
        }

        if (WaveEnemies.Count == 0)
        {
            timer.Stop();
        }
    }

}