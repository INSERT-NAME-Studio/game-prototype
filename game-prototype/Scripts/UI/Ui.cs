using System.Collections.Generic;
using GamePrototype.Scripts.Resources;
using GamePrototype.Scripts.UI.DialogWindowLogic;
using Godot;

namespace GamePrototype.Scripts.UI;

public partial class Ui : Control
{
    [Export] public TimeLeftBar TimeLeftBar { get; set; }
    [Export] public Inventory Inventory { get; set; }

    [Export] public DialogWindow DialogWindow { get; set; }
    [Export] public Buttons Buttons { get; set; }

    public override void _Ready()
    {
        Inventory.ItemSelected += OnItemSelected;
        Inventory.ItemSelectionCanceled += OnItemsSelectionCanceled;

        DialogWindow.DialogText.DialogFinished += OnDialogFinished;

        Buttons.Attack.Pressed += OnAttackButtonPressed;

        Buttons.Attack.GrabFocus();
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
                ShowDialogWithText("You have missed MagishnShishn");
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
        Buttons.Visible = false;
        DialogWindow.Visible = true;

        DialogWindow.DisplayItems(items);
    }

    private void OnAttackButtonPressed()
    {
        Buttons.SetUiButtonsDisabled(true);
    }

    private void OnItemSelected(ItemResource item)
    {
        DialogWindow.ShowText($"You have used {item.ItemName}");

        Buttons.Attack.GrabFocus();
    }

    private void OnItemsSelectionCanceled()
    {
        DialogWindow.Visible = false;
        Buttons.Visible = true;

        Buttons.Attack.GrabFocus();
    }

    private void ShowDialogWithText(string text)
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

    // Not used for now. Might get in handy for after battle screen.
    // private async void OnEnemyDefeated()
    // {
    //     await ToSignal(DialogWindow, DialogText.SignalName.DialogFinished);
    //
    //     ShowDialogWithText($"You have defeated MagishnShishn.\n\nYou gained nothing ;)");
    // }
}