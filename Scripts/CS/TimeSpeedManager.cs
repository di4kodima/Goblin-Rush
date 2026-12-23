using Godot;
using System;

public partial class TimeSpeedManager : Node
{
    public double TimeScale
    {
        get => Engine.TimeScale;
        set
        {
            Engine.TimeScale = Math.Max(0,value);
        }
    }
}
