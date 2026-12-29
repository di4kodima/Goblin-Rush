using Godot;

public partial class EnemyHpBar : Node
{
	private HpBar _hpBar;
	private HealthComponent _healthComponent;

	public override void _Ready()
	{
		_hpBar = GetNode<HpBar>("HpBar");
		_healthComponent = GetParent().GetNode<HealthComponent>("HealthComponent");
		_healthComponent.HpUpdated += OnHpUpdated;
		
		_hpBar.MaxValue = _healthComponent.MaxHp;
	
	}

	public override void _ExitTree()
	{
		_healthComponent.HpUpdated -= OnHpUpdated;
	}

	private void OnHpUpdated(float value)
    {
        _hpBar.Value = value;
	}
}
