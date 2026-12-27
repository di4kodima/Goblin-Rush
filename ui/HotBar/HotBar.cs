using System;
using System.Collections.Generic;
using Godot;

public partial class HotBar : Node
{
	public static HotBar Instance { get; private set; }

	public event Action<TowerItem> SelectedTowerChanged;

	[Export] public TowerItem[] Items { get; set; } = [];

	public TowerItem SelectedItem { get; private set; }

	private readonly ButtonGroup _btnGroup = new()
	{
		AllowUnpress = true
	};

	private readonly List<HotBarButton> _buttons = new();

	public override void _Ready()
	{
		Instance = this;

		int index = 0;
		foreach (Node child in GetChildren())
		{
			if (child is HotBarButton button)
			{
				button.ToggleMode = true;
				button.ButtonGroup = _btnGroup;

				TowerItem item = index < Items.Length ? Items[index] : null;
				ApplyItemToButton(button, item);

				int slotIndex = index;
				_buttons.Add(button);
				button.Pressed += () => OnSlotPressed(slotIndex, button);
				index++;
			}
		}
	}

	public override void _ExitTree()
	{
		SelectedTowerChanged = null;
		if (Instance == this) Instance = null;
	}

	private void ApplyItemToButton(HotBarButton button, TowerItem item)
	{
		TextureRect iconRect = button.TowerIcon;

		if (item == null)
		{
			if (iconRect != null)
				iconRect.Texture = null;

			button.TooltipText = string.Empty;
			// button.Disabled = true;
			return;
		}

		button.Disabled = false;

		if (iconRect != null)
		{
			iconRect.Texture = item.Icon;
		}
		else
		{
			GD.PushWarning($"В кнопке '{button.Name}' не найден TextureRect для слота '{item.Name}'.");
		}

		// Название и стоимость в подсказке при наведении
		string title = string.IsNullOrWhiteSpace(item.Name) ? button.Name : item.Name;
		button.TooltipText = $"{title} — {item.Cost}";

		// Внутри кнопки есть Label для вывода цены или названия, заполняем и его
		button.SetTowerCost(item.Cost);
	}

	private static TextureRect FindFirstTextureRect(Node root)
	{
		foreach (Node child in root.GetChildren())
		{
			if (child is TextureRect texRect)
				return texRect;

			TextureRect nested = FindFirstTextureRect(child);
			if (nested != null)
				return nested;
		}

		return null;
	}

	private void OnSlotPressed(int index, BaseButton button)
	{
		if (!button.ButtonPressed)
		{
			SelectedItem = null;
			SelectedTowerChanged?.Invoke(null);
			return;
		}

		SelectedItem = index >= 0 && index < Items.Length ? Items[index] : null;
		SelectedTowerChanged?.Invoke(SelectedItem);
	}

	public void UpdateTowerButtons()
	{
		if (Player.Instance?.Wallet == null) return;

		int index = 0;
		foreach (HotBarButton button in _buttons)
		{
			TowerItem towerItem = index < Items.Length ? Items[index] : null;
			if (towerItem == null) continue;
			bool isPurchaseAffordable = Player.Instance.Wallet.IsPurchaseAffordable(towerItem.Cost);
			button.SetActive(isPurchaseAffordable);
			index++;
		}
	}

	public void ResetActiveButton()
	{
		foreach (Button button in _buttons)
		{
			GD.Print(button.ButtonPressed);
			if (!button.ButtonPressed) continue;
			button.ButtonPressed = false;
			return;
		}
	}
}