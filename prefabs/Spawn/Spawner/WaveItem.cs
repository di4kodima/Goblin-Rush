using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public abstract partial class WaveItem : Resource
{
    public abstract List<Tuple<PackedScene, float, NodePath>> GetEnemies();
}    
