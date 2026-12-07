using System;
using System.Collections.Generic;
using Godot;

public partial class HotBar : Node
{
	public event Action<TowerItem> SelectedTowerChanged;

	[Export] public TowerItem[] Items { get; set; } = [];

	public TowerItem SelectedItem { get; private set; }

	private readonly ButtonGroup _btnGroup = new()
	{
		AllowUnpress = true
	};

	private readonly List<BaseButton> _buttons = new();

	public override void _Ready()
	{
		int index = 0;
		foreach (Node child in GetChildren())
		{
			if (child is BaseButton button)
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
	}

	private void ApplyItemToButton(BaseButton button, TowerItem item)
	{
		TextureRect iconRect = FindFirstTextureRect(button);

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
			// Сохраняем ваши ExpandMode и StretchMode из сцены, обновляем только Texture
			iconRect.Texture = item.Icon;
		}
		else
		{
			GD.PushWarning($"В кнопке '{button.Name}' не найден TextureRect для слота '{item.Name}'.");
		}

		// Название и стоимость в подсказке при наведении
		string title = string.IsNullOrWhiteSpace(item.Name) ? button.Name : item.Name;
		button.TooltipText = $"{title} — {item.Cost}";

		// Если внутри кнопки есть Label (например, для вывода цены или названия), заполняем и его
		Label label = FindFirstLabel(button);
		if (label != null)
		{
			label.Text = $"{item.Cost}";
		}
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

	private static Label FindFirstLabel(Node root)
	{
		foreach (Node child in root.GetChildren())
		{
			if (child is Label label)
				return label;

			Label nested = FindFirstLabel(child);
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
}