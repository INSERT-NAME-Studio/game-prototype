using Godot;

namespace GamePrototype.Scripts;

public partial class Ui : Control
{
	[Export] public DialogWindow DialogWindow { get; set; }
	[Export] public GridContainer Buttons{ get; set; }
	
	[Export] public TimeLeftBar TimeLeftBar { get; set; }
	
	[Export] public Button AttackButton{ get; set; }
	[Export] public Button InteractButton{ get; set; }
	[Export] public Button ItemsButton{ get; set; }
	[Export] public Button FleeButton{ get; set; }
	
	public override void _Ready()
	{
		DialogWindow.DialogFinished += OnDialogFinished;
		AttackButton.Pressed += OnPlayerAttack;

		AttackButton.GrabFocus();
	}

	public void OnPlayerAttack()
	{
		SetUiButtonsDisabled(true);
		TimeLeftBar.OnPlayerAttack();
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
		
		SetUiButtonsDisabled(false);
	}
	
	public void SetUiButtonsDisabled(bool isDisabled)
	{
		foreach (Node node in GetTree().GetNodesInGroup("UiButtons"))
		{
			if (node is not Button button)
			{
				continue;
			}
			
			button.SetDisabled(isDisabled);
			if (button.HasFocus())
			{
				button.ReleaseFocus();
			}
		}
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
		
		AttackButton.GrabFocus();
	}

	public async void OnEnemyDefeated()
	{
		await ToSignal(DialogWindow, DialogWindow.SignalName.DialogFinished);
		
		ShowDialogWithText($"You have defeated MagishnShishn.\n\nYou gained nothing ;)");
	}
}
