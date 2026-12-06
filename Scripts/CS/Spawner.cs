using Godot;
using Godot.Collections;

[GlobalClass]
public partial class Spawner : Node2D
{
    [Export]
    public Array<Wave> Waves { get; set; } = [];
    [Export]
    Godot.Timer timer;

    public void SpawnWave(int WaveIndex)
    {
        var wave = Waves[WaveIndex];
        int enemyCount = 0;

        foreach (var enemyData in wave.EnemyList) {
            enemyCount += enemyData.count;
        }

        timer.WaitTime = wave.SpawnTime / enemyCount;
        timer.Start();
        timer.Timeout += () =>
        {
            return;
        };
    }
}