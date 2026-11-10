using System.Collections.Generic;
using System.Linq;
using GamePrototype.Scripts.Resources;
using Godot;

namespace GamePrototype.Scripts.UI.DialogWindowLogic;

public partial class Inventory : GridContainer
{
	[Signal]
	public delegate void ItemSelectedEventHandler(ItemResource item);
	[Signal]
	public delegate void ItemSelectionCanceledEventHandler();
	
	private Dictionary<Button, ItemResource> _itemButtons;
	private bool _selectingItem;

	public override void _Ready()
	{
		_itemButtons = new Dictionary<Button, ItemResource>();
	}

	public void DisplayItems(IReadOnlyList<ItemResource> items)
	{
		_selectingItem = true;
		
		ClearExistingItemButtons();
		
		foreach (var item in items)
		{
			Button itemButton = CreatedItemButton(item);
			_itemButtons.Add(itemButton, item);
		}
		
		_itemButtons.Keys.FirstOrDefault()?.GrabFocus();
	}

	private Button CreatedItemButton(ItemResource item)
	{
		Button itemButton = new Button()
		{
			
			Text = item.ItemName,
			Alignment = HorizontalAlignment.Left,
			
			Icon = item.ItemIcon,
			ExpandIcon = true,
			
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ExpandFill
		};

		itemButton.AddThemeConstantOverride("h_separation", 20);
		itemButton.AddThemeFontSizeOverride("font_size", 32);
		
		AddChild(itemButton);

		return itemButton;
	}

	private void ClearExistingItemButtons()
	{
		foreach (Button button in _itemButtons.Keys)
		{
			button.QueueFree();
		}
		
		_itemButtons.Clear();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!_selectingItem)
		{
			return;
		}

		Viewport viewport = GetViewport();
		viewport.SetInputAsHandled();
		
		if (@event.IsActionPressed("ui_accept"))
		{
			if (viewport.GuiGetFocusOwner() is not Button button)
			{
				return;
			}

			_selectingItem = false;
			EmitSignal(SignalName.ItemSelected, _itemButtons.GetValueOrDefault(button));
		}
		else if (@event.IsActionPressed("ui_cancel"))
		{
			_selectingItem = false;
			EmitSignal(SignalName.ItemSelectionCanceled);
		}
	}
}
