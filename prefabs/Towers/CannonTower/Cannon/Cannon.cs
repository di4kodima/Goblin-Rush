using Godot;
using System;

public partial class Cannon : Sprite2D, ITowerWeapon
{
	[Export] Tower _actor;
	[Export(PropertyHint.Range, "0,1,")] float ROTATION_DURATION = 0.2f;
	private GpuParticles2D _shotParticles;
	private AudioStreamPlayer2D _audioPlayer;
	public Marker2D ShotPoint { get; private set; }
	[Export] public PackedScene ProjectileScene { get; set; }

	private const float SpriteAngleOffset = (float)Math.PI / 4;

	public override void _Ready()
	{
		_shotParticles = GetNode<GpuParticles2D>("%ShotParticles");
		_audioPlayer = GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D");
		ShotPoint = GetNode<Marker2D>("%ShotPoint");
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
		_audioPlayer.Play();
		Vector2 spawnPos = ShotPoint.GlobalPosition;
		float angle = (target.GlobalPosition - spawnPos).Angle();

		_shotParticles.Emitting = true;
		SpawnProjectile(spawnPos, angle, target);
	}

	private void SpawnProjectile(Vector2 spawnPos, float angle, Enemy target)
	{
		if (ProjectileScene == null)
			return;

		Node instance = ProjectileScene.Instantiate();
		Node container = GetTree().CurrentScene ?? GetParent();
		container?.AddChild(instance);

		if (instance is Cannonball projectile)
		{
			projectile.setup(spawnPos, angle, target, target.GlobalPosition, _actor.Damage);
		}
	}
}
