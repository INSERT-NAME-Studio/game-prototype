using Godot;

namespace GamePrototype;

public partial class Ui : Control
{
	[Export] public DialogWindow DialogWindow;
	[Export] private GridContainer Buttons;
	
	[Export] public Button AttackButton;
	[Export] public Button InteractButton;
	[Export] public Button ItemsButton;
	[Export] public Button FleeButton;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		DialogWindow.DialogFinished += OnDialogFinished;

		AttackButton.GrabFocus();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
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
}
