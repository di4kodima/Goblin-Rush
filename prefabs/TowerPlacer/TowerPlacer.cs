using System.Collections.Generic;
using Godot;

public partial class TowerPlacer : Node2D
{
	[Export] public TileMapLayer GroundLayer { get; set; }
	[Export] public Node2D TowersContainer { get; set; }
	[Export] public HotBar HotBar { get; set; }

	[Export(PropertyHint.Range, "0,32,1")]
	public float MaxDistanceFromCenter { get; set; } = 20f;

	private readonly HashSet<Vector2I> _occupiedCells = new();
	private TowerPreview _activePreview;

	public override void _Ready()
	{
		if (HotBar == null)
			return;

		HotBar.SelectedTowerChanged += OnSelectedTowerChanged;
		OnSelectedTowerChanged(HotBar.SelectedItem);
	}

	public override void _ExitTree()
	{
		if (HotBar != null)
		{
			HotBar.SelectedTowerChanged -= OnSelectedTowerChanged;
		}
	}

	private void OnSelectedTowerChanged(TowerItem item)
	{
		DestroyPreview();

		if (item == null)
			return;

		PackedScene previewScene = item.PreviewScene ?? item.TowerScene;
		if (previewScene == null)
		{
			GD.PushError($"У ресурса '{item.ResourcePath}' не задана сцена превью или башни.");
			return;
		}

		Node instance = previewScene.Instantiate();
		if (instance is not TowerPreview preview)
		{
			GD.PushError($"Сцена '{previewScene.ResourcePath}' должна иметь корневой узел типа TowerPreview.");
			instance.QueueFree();
			return;
		}

		_activePreview = preview;
		// Заморозка башни, чтобы не стреляла
		_activePreview.ProcessMode = ProcessModeEnum.Disabled;
		_activePreview.GlobalPosition = new Vector2(-10000f, -10000f);
		_activePreview.HidePreview();

		Node parent = TowersContainer ?? throw new System.InvalidOperationException("На сцене отстутствует TowersContainer");
		parent.AddChild(_activePreview);
	}

	private void DestroyPreview()
	{
		if (_activePreview != null && IsInstanceValid(_activePreview))
		{
			_activePreview.QueueFree();
		}

		_activePreview = null;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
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
		bool canPlace = hasTile && isNearCenter && CanPlaceAt(cell);

		if (@event is InputEventMouseMotion)
		{

			if (!hasTile)
			{
				_activePreview.HidePreview();
				return;
			}

			// Если можем строить, то перемещаем в центр тайлов, иначе - перемещаем вместе с координатами мыши
			Vector2 previewPos = canPlace ? cellCenterGlobal : globalMouse;
			_activePreview.Move(previewPos, canPlace);
		}
		else if (@event is InputEventMouseButton mouseEvent
			&& mouseEvent.Pressed
			&& mouseEvent.ButtonIndex == MouseButton.Left)
		{
			if (!canPlace)
				return;

			var tower = selectedItem.TowerScene.Instantiate<Node2D>();
			TowersContainer.AddChild(tower);
			tower.GlobalPosition = cellCenterGlobal;

			_occupiedCells.Add(cell);

			// Передаём центр клетки и актуальный canPlace (теперь false, так как клетка занята)
			_activePreview.Move(cellCenterGlobal, hasTile && CanPlaceAt(cell));
		}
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
}