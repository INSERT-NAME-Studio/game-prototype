using System;
using System.Collections.Generic;
using GamePrototype.Scripts.Resources;
using Godot;

namespace GamePrototype.Scripts.UI;

public partial class Ui : Control
{
	[Export] public DialogWindow DialogWindow { get; set; }
	[Export] public Buttons Buttons{ get; set; }
	
	[Export] public TimeLeftBar TimeLeftBar { get; set; }
	
	public override void _Ready()
	{
		DialogWindow.DialogFinished += OnDialogFinished;
		Buttons.Attack.Pressed += OnAttackButtonPressed;

		Buttons.Attack.GrabFocus();
	}

	public void OnAttackButtonPressed()
	{
		Buttons.SetUiButtonsDisabled(true);
	}

	public void OnPlayerAttackStarted(double timerDuration)
	{
		TimeLeftBar.OnPlayerAttack(timerDuration);
	}

	public void OnPlayerAttackFinished(int damageDealt)
	{
		TimeLeftBar.SetVisible(false);
		
		switch (damageDealt)
		{
			case <= 0:
				ShowDialogWithText($"You have missed MagishnShishn");
				break;
			default:
				ShowDialogWithText($"You deal {damageDealt} damage to MagishnShishn");
				break;
		}
		
		Buttons.SetUiButtonsDisabled(false);
	}

	public void OnPlayerAttackCanceled()
	{
		Buttons.SetUiButtonsDisabled(false);
		Buttons.Attack.GrabFocus();
	}

	public void OnItemListReceived(IReadOnlyList<ItemResource> items)
	{
		string itemsToShow = "You have:\n";
		
		foreach (var item in items)
		{
			itemsToShow += $"\n{item.ItemName}";
		}
		
		ShowDialogWithText(itemsToShow);
	}
	
	public void ShowDialogWithText(string text)
	{
		Buttons.Visible = false;
		DialogWindow.Visible = true;
		
		DialogWindow.ShowText(text);
	}
	
	private void OnDialogFinished()
	{
		DialogWindow.Visible = false;
		Buttons.Visible = true;
		
		Buttons.Attack.GrabFocus();
	}

	//Not used for now. Might get in handy for after battle screen.
	public async void OnEnemyDefeated()
	{
		await ToSignal(DialogWindow, DialogWindow.SignalName.DialogFinished);
		
		ShowDialogWithText($"You have defeated MagishnShishn.\n\nYou gained nothing ;)");
	}
}
