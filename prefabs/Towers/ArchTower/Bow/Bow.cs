using Godot;
using System;

public partial class Bow : AnimatedSprite2D, ITowerWeapon, ITowerStateListener
{
	[Export] Tower _actor;
	[Export(PropertyHint.Range, "0,1,")] float ROTATION_DURATION = 0.2f;
	private AudioStreamPlayer2D _audioPlayer;
	private AnimationPlayer _animationPlayer;
	private bool _canShoot;
	[Export]
	private FireZone _fireZone;
	private AnimationPlayer _getAnimationPlayer
	{
		get
		{
			_animationPlayer ??= GetNode<AnimationPlayer>("AnimationPlayer");
			return _animationPlayer;
		}
	}
	private AudioStreamPlayer2D _getAudioPlayer
	{
		get
		{
			_audioPlayer ??= GetNode<AudioStreamPlayer2D>("%AudioPlayer");
			return _audioPlayer;
		}
	}
	public Marker2D ShotPoint { get; private set; }
	[Export] public PackedScene ProjectileScene { get; set; }

	private const float SpriteAngleOffset = (float)Math.PI / 2;
	private bool _IsStretched = false;

	private float _reloadScale;
	[Export]
    public float ReloadScale {
		get => _reloadScale;
        set
		{
			_reloadScale = value;
		}
	}

    private Enemy _pendingTarget;

	public override void _Ready()
	{
		_animationPlayer = GetNode<AnimationPlayer>("%AnimationPlayer");
		_audioPlayer = GetNode<AudioStreamPlayer2D>("%AudioPlayer");
		ShotPoint = GetNode<Marker2D>("%ShotPoint");
		_animationPlayer.AnimationFinished += OnAnimationFinished;
		Pull();
	}

    public override void _Process(double delta)
    {
		if (!_canShoot)
			return;

		var _targetEnemy = _fireZone.GetNextValidTarget();
		if (_targetEnemy == null)
			return;
        AimTowards(_targetEnemy.GlobalPosition, delta, turnSpeedRadPerSec: 8f);
        if (IsAimedAt(_targetEnemy.GlobalPosition, maxAngleErrorRad: 0.30f))
            Shot(_targetEnemy);
        base._Process(delta);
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
		_animationPlayer.SpeedScale = _reloadScale;
		_animationPlayer.Play("pull");
	}

	public void ResetPull()
	{
		_animationPlayer.Stop();
		_IsStretched = false;
	}

	public void ResetAndPull()
	{
		ResetPull();
		Pull();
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
		_animationPlayer.SpeedScale = _reloadScale;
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

		var instance = ProjectileScene.Instantiate<Arrow>();

		Node container = GetTree().CurrentScene ?? GetParent();
		container?.AddChild(instance);
		instance.GlobalPosition = spawnPos;

		if (instance is Arrow projectile)
		{
			projectile.setup(target, _actor.Damage);
		}
	}

	public void OnTowerStateChanged(TowerItemState state)
	{
		if (state == TowerItemState.PLACED)
			_canShoot = true;
		else _canShoot = false;
	}
}
