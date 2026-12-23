using Godot;
using System;

public partial class Bow : AnimatedSprite2D, ITowerWeapon, ITowerStateListener
{
	[Export(PropertyHint.Range, "0,1,")] float ROTATION_DURATION = 0.2f;
	private AudioStreamPlayer2D _audioPlayer;
	private AnimationPlayer _animationPlayer;
	private AudioStreamPlayer2D _GetAudioPlayer
	{
		get
		{
			if (_audioPlayer is null)
			{
				_audioPlayer = GetNode<AudioStreamPlayer2D>("%AudioPlayer");
			}
			return _audioPlayer;
		}
	}
    public Marker2D ShotPoint { get; private set; }
	[Export] public PackedScene ProjectileScene { get; set; }

	private const float SpriteAngleOffset = (float)Math.PI / 2;
	private bool _IsStretched = false;


    private Enemy _pendingTarget;

	public override void _Ready()
	{
        _animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
        _audioPlayer = GetNode<AudioStreamPlayer2D>("%AudioPlayer");
        ShotPoint = GetNode<Marker2D>("%ShotPoint");
        _animationPlayer.AnimationFinished += OnAnimationFinished;
		Pull();
    }

	public override void _ExitTree()
	{
        _animationPlayer.AnimationFinished -= OnAnimationFinished;
    }

	private void Pull()
	{
		if (_IsStretched)
			return;
        if (_animationPlayer.IsPlaying() && _animationPlayer.CurrentAnimation == "pull")
        {
            return;
        }
        _animationPlayer.Play("pull");
    }

	public void AimTowards(Vector2 targetGlobalPos, double delta, float turnSpeedRadPerSec = 8f)
	{
		float desiredRotation = GetDesiredRotation(targetGlobalPos);
		float diff = Mathf.Wrap(desiredRotation - Rotation, -Mathf.Pi, Mathf.Pi);
		float maxStep = turnSpeedRadPerSec * (float)delta;

		Rotation += Mathf.Clamp(diff, -maxStep, maxStep);
	}

	public bool IsAimedAt(Vector2 targetGlobalPos, float maxAngleErrorRad = 0.25f)
	{
		float desiredRotation = GetDesiredRotation(targetGlobalPos);
		float diff = Mathf.Abs(Mathf.Wrap(desiredRotation - Rotation, -Mathf.Pi, Mathf.Pi));
		return diff <= maxAngleErrorRad;
	}

	private float GetDesiredRotation(Vector2 targetGlobalPos)
	{
		float angleToTarget = (targetGlobalPos - GlobalPosition).Angle();
		return angleToTarget + SpriteAngleOffset;
	}

    public void Shot(Enemy target)
    {
        _pendingTarget = target;

        if (!_IsStretched)
        {
            return;
        }

        if (_animationPlayer.IsPlaying() && _animationPlayer.CurrentAnimation == "shot")
        {
            return;
        }

        _animationPlayer.Play("shot");
        SpawnProjectile();
    }

    private void OnAnimationFinished(StringName animName)
	{
		if (animName == "pull")
		{
			_IsStretched = true;
			return;
		}

		if (animName == "shot")
		{
			_IsStretched = false;
            Pull();
        }
    }

	private void SpawnProjectile()
    {
        Enemy target = _pendingTarget;
        _pendingTarget = null;

        if (target == null || !IsInstanceValid(target) || !target.IsInsideTree())
            return;

        Vector2 spawnPos = ShotPoint.GlobalPosition;
        if (ProjectileScene == null)
			return;

		var instance = ProjectileScene.Instantiate<Arch>();
		
		Node container = GetTree().CurrentScene ?? GetParent();
		container?.AddChild(instance);
		instance.GlobalPosition = spawnPos;

		if (instance is Arch projectile)
		{
			projectile.setup(target);
		}
	}

    public void OnTowerStateChanged(TowerItemState state)
    {
		if (state == TowerItemState.PREVIEW)
		{
            _GetAudioPlayer.VolumeDb = -80;
		}
		else
            _GetAudioPlayer.VolumeDb = 0;
    }
}
