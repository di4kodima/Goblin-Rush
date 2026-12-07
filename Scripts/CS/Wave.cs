using Godot;
using System;

[GlobalClass]
public partial class Wave : Resource
{
    [Export]
    public Godot.Collections.Array<WaveEnemyData> EnemyList;
    [Export]
    public float SpawnTime;
}
