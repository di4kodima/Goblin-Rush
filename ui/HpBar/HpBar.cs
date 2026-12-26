using Godot;
using System;
[Tool]
public partial class HpBar : PanelContainer
{
	[Export(PropertyHint.Range, "0,1,")] float ANIMATION_DURATION = 0.3f;
	[Export] float min_value = 0.0f;
	[Export] float max_value = 100.0f;

	public float MaxValue { get => max_value;
		set
		{
			if (value <= min_value)
				return;
            Value = Math.Min(_value, value);
			max_value = value;
		}
	}

	[Export] bool isAnim = true;
	private float _value = 0.0f;

	ShaderMaterial progress_shader;

	[Export]
	public float Value
	{
		get => _value;
		set
		{
			float diff = value - _value;
			_value = Math.Clamp(value, min_value, max_value);
			if (progress_shader != null) UpdateTexture(diff);
		}
	}



	private Tween _tween;

	public override void _Ready()
	{
        progress_shader = (ShaderMaterial)Material.Duplicate();
		Material = progress_shader;
        UpdateTexture(0);
	}

	private void UpdateTexture(float direction)
	{
		float progress = _value / (max_value - min_value);

		if (direction < 0 && isAnim)
		{
			GetTween().TweenProperty(progress_shader, "shader_parameter/progress_tail", progress, ANIMATION_DURATION);
			progress_shader.SetShaderParameter("progress", progress);
		}
		else if (direction > 0 && isAnim)
		{
			GetTween().TweenProperty(progress_shader, "shader_parameter/progress", progress, ANIMATION_DURATION);
			progress_shader.SetShaderParameter("progress_tail", progress);
		}
		else
		{
			progress_shader.SetShaderParameter("progress_tail", progress);
			progress_shader.SetShaderParameter("progress", progress);
		}
	}

	private Tween GetTween()
	{
		if (_tween != null) _tween.Kill();
		_tween = CreateTween();
		_tween.SetEase(Tween.EaseType.OutIn);
		return _tween;
	}
}
