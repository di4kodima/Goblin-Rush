using System.Collections.Generic;
using Godot;

public partial class TowerPlacer : Node2D
{
	[Export] public Color ValidColor { get; set; } = new(0.3f, 1.0f, 0.3f, 0.6f);
	[Export] public Color InvalidColor { get; set; } = new(1.0f, 0.3f, 0.3f, 0.6f);
	[Export] public TileMapLayer GroundLayer { get; set; }
	[Export] public Node2D TowersContainer { get; set; }
	[Export] public HotBar HotBar { get; set; }

	[Export(PropertyHint.Range, "0,32,1")]
	public float MaxDistanceFromCenter { get; set; } = 20f;

	public static TowerPlacer Instance { get; private set; }

	private readonly HashSet<Vector2I> _occupiedCells = new();
	private TowerItem _selectedTowerItem;
	private Tower _activePreview;
	private Vector2 _lastPreviewPos = new(float.MinValue, float.MinValue);

	public override void _Ready()
	{
		if (HotBar == null)
			return;

		Instance = this;
		HotBar.SelectedTowerChanged += OnSelectedTowerChanged;
		OnSelectedTowerChanged(HotBar.SelectedItem);
	}

	public override void _ExitTree()
	{
		Instance = null;
		if (HotBar != null)
		{
			HotBar.SelectedTowerChanged -= OnSelectedTowerChanged;
		}
	}

	private void OnSelectedTowerChanged(TowerItem item)
	{
		_selectedTowerItem = item;

		DestroyPreview();
		if (item == null || TowersContainer == null)
			return;

		if (item.TowerScene == null)
		{
			GD.PushError($"У ресурса '{item.ResourcePath}' не задана сцена башни.");
			return;
		}

		CreatePreview(_selectedTowerItem);
	}

	private void CreatePreview(TowerItem towerItem)
	{
		DestroyPreview();
		PackedScene previewScene = towerItem.TowerScene;

		if (previewScene == null || TowersContainer == null)
			return;

		Node instance = previewScene.Instantiate();
		if (instance is not Tower preview)
		{
			GD.PushError($"Корневой узел сцены '{previewScene.ResourcePath}' должен наследоваться от Tower.");
			instance.QueueFree();
			return;
		}

		preview.Setup(towerItem.Cost, towerItem.UpgradeNext);
		_activePreview = preview;
		_activePreview.SetTowerItemState(TowerItemState.PREVIEW);
		_activePreview.Visible = false;
		_activePreview.GlobalPosition = new Vector2(-10000f, -10000f);
		_lastPreviewPos = new Vector2(float.MinValue, float.MinValue);

		TowersContainer.AddChild(_activePreview);
	}

	private void DestroyPreview()
	{
		if (_activePreview != null && IsInstanceValid(_activePreview))
		{
			_activePreview.QueueFree();
		}

		_activePreview = null;
		_lastPreviewPos = new Vector2(float.MinValue, float.MinValue);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent1
			&& mouseEvent1.Pressed && mouseEvent1.ButtonIndex == MouseButton.Right)
		{
			DestroyPreview();
			HotBar.Instance?.ResetActiveButton();
			GetViewport().SetInputAsHandled();
		}

		TowerItem selectedItem = HotBar?.SelectedItem;
		if (selectedItem?.TowerScene == null || GroundLayer == null || TowersContainer == null)
			return;

		if (_activePreview == null || !IsInstanceValid(_activePreview))
			return;

		Vector2 globalMouse = GetGlobalMousePosition();
		Vector2I cell = GroundLayer.LocalToMap(GroundLayer.ToLocal(globalMouse)); // Пиксели внутри GroundLayer => Индекс клетки, например (3, 1)
		bool hasTile = GroundLayer.GetCellSourceId(cell) != -1;
		Vector2 cellCenterGlobal = GroundLayer.ToGlobal(GroundLayer.MapToLocal(cell)); // Центр клетки (3, 1) в пикселях => глобальные коорды

		float distanceFromCenter = (globalMouse - cellCenterGlobal).Length();
		bool isNearCenter = distanceFromCenter <= MaxDistanceFromCenter;
		bool canPlace = hasTile && isNearCenter && CanPlaceAt(cell) && Player.Instance.Wallet.IsPurchaseAffordable(selectedItem.Cost);

		if (@event is InputEventMouseMotion)
		{

			if (!hasTile)
			{
				HidePreview();
				return;
			}

			// Если можем строить, то перемещаем в центр тайлов, иначе - перемещаем вместе с координатами мыши
			Vector2 previewPos = canPlace ? cellCenterGlobal : globalMouse;
			UpdatePreview(previewPos, canPlace);
		}
		else if (@event is InputEventMouseButton mouseEvent
			&& mouseEvent.Pressed)
		{
			if (mouseEvent.ButtonIndex == MouseButton.Left)
			{
				if (!canPlace)
					return;

				var tower = _activePreview;
				tower.SetTowerItemState(TowerItemState.PLACED);
				tower.GlobalPosition = cellCenterGlobal;
				_activePreview.Modulate = Colors.White;
				_activePreview = null;

				_occupiedCells.Add(cell);

				CreatePreview(_selectedTowerItem);
				// Передаём центр клетки и актуальный canPlace (теперь false, так как клетка занята)
				UpdatePreview(cellCenterGlobal, hasTile && CanPlaceAt(cell));
				Player.Instance.Wallet.Spend(selectedItem.Cost);
			}
		}
	}

	private void UpdatePreview(Vector2 globalPos, bool canPlace)
	{
		if (_activePreview == null || !IsInstanceValid(_activePreview))
			return;

		_activePreview.Visible = true;
		_activePreview.Modulate = canPlace ? ValidColor : InvalidColor;

		if (_lastPreviewPos.IsEqualApprox(globalPos))
			return;

		_lastPreviewPos = globalPos;
		_activePreview.GlobalPosition = globalPos;

		if (_activePreview is ArchTower archTower)
		{
			if (canPlace) archTower.Bow?.ResetAndPull();
			else archTower.Bow?.ResetPull();
		}
	}

	private void HidePreview()
	{
		if (_activePreview == null || !IsInstanceValid(_activePreview))
			return;

		_activePreview.Visible = false;
		_lastPreviewPos = new Vector2(float.MinValue, float.MinValue);
	}

	private bool CanPlaceAt(Vector2I cell)
	{
		if (_occupiedCells.Contains(cell))
			return false;

		TileData data = GroundLayer.GetCellTileData(cell);
		if (data == null)
			return false;

		Variant buildable = data.GetCustomData("canBuild");
		return buildable.VariantType == Variant.Type.Bool && buildable.AsBool();
	}

	public bool ReleasePosition(Tower tower)
	{
		Vector2I cell = GroundLayer.LocalToMap(GroundLayer.ToLocal(tower.GlobalPosition));
		if (_occupiedCells.Remove(cell))
		{
			tower.QueueFree();
			return true;
		}
		return false;
	}

	public Tower UpgradeTower(Tower tower, TowerItem upgradeNext)
	{
		if (upgradeNext == null) return null;

		PackedScene upgradeTowerScene = upgradeNext.TowerScene;

		if (upgradeTowerScene == null || TowersContainer == null)
			return null;

		Node instance = upgradeTowerScene.Instantiate();
		if (instance is not Tower upgradeTower)
		{
			GD.PushError($"Корневой узел сцены '{upgradeTowerScene.ResourcePath}' должен наследоваться от Tower.");
			instance.QueueFree();
			return null;
		}

		upgradeTower.Setup(upgradeNext.Cost, upgradeNext.UpgradeNext);
		upgradeTower.GlobalPosition = tower.GlobalPosition;
		upgradeTower.Visible = true;
		upgradeTower.FireZone.RangeIndicator.Visible = false;
		TowersContainer.AddChild(upgradeTower);
		upgradeTower.SetTowerItemState(TowerItemState.PLACED);
		tower.QueueFree();
		return upgradeTower;
	}
}