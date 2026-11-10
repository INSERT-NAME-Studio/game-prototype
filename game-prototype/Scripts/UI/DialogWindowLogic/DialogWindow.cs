using System.Collections.Generic;
using GamePrototype.Scripts.Resources;
using Godot;

namespace GamePrototype.Scripts.UI.DialogWindowLogic;

public partial class DialogWindow : MarginContainer
{
	[Export] public DialogText DialogText { get; set; } 
	[Export] public Inventory Inventory { get; set; }
	
	public override void _Ready()
	{
		DialogText.DialogFinished += OnDialogFinished;
		Inventory.ItemSelected += OnItemSelected;
	}
	
	public void ShowText(string text, float secondsPerCharacter = 0.04f)
	{
		DialogText.SetVisible(true);
		DialogText.ShowText(text, secondsPerCharacter);
	}

	private void OnDialogFinished()
	{
		DialogText.SetVisible(false);
	}

	public void DisplayItems(IReadOnlyList<ItemResource> items)
	{
		Inventory.SetVisible(true);
		Inventory.DisplayItems(items);
	}

	private void OnItemSelected(ItemResource item)
	{
		Inventory.SetVisible(false);
	}

	private void OnItemSelectionCanceled()
	{
		Inventory.SetVisible(false);
	}
}
