using Godot;
using System;

public partial class HotBarButton : Button
{
	private Label _towerCostLabel;
	private TextureRect _towerIcon;
	public TextureRect TowerIcon
	{
		get => _towerIcon;
	}
	private Panel _darkPanel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_towerCostLabel = GetNode<Label>("%TowerCost");
		_towerIcon = GetNode<TextureRect>("%TowerIcon");
		_darkPanel = GetNode<Panel>("%DarkPanel");
	}

	public void SetTowerCost(int value)
	{
		_towerCostLabel.Text = value.ToString();
	}

	public void SetActive(bool value)
	{
		float alpha = value ? 0 : 0.5f;
		SetDarkPanelBgColor(new Color(0, 0, 0, alpha));
	}

	public void SetDarkPanelBgColor(Color color)
	{
		// В Godot 4 C# имя темы у Panel — "panel" (в редакторе отображается как Panel)
		if (_darkPanel.GetThemeStylebox("panel") is StyleBoxFlat styleBox)
		{
			// Если стиль используется и в других местах и менять нужно только этот Panel:
			StyleBoxFlat localStyle = (StyleBoxFlat)styleBox.Duplicate();
			localStyle.BgColor = color;
			_darkPanel.AddThemeStyleboxOverride("panel", localStyle);
		}
	}
}
