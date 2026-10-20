using Godot;

namespace GamePrototype;

public partial class Battle : Node
{
	[Export] private Player _player;
	[Export] private MagishnShishn _magishnShishn;
	[Export] private Ui _ui;
	
	public override void _Ready()
	{
		_ui.AttackButton.Pressed += OnAttackButtonPressed;
		_magishnShishn.EnemyDefeated += OnEnemyDefeated;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnAttackButtonPressed()
	{
		_magishnShishn.TakeDamage(_player.AttackValue);
		_ui.ShowDialogWithText($"You deal {_player.AttackValue} damage to MagishnShishn");
	}

	public async void OnEnemyDefeated()
	{
		await ToSignal(_ui.DialogWindow, DialogWindow.SignalName.DialogFinished);
		
		_ui.ShowDialogWithText($"You have defeated MagishnShishn.\n\nYou gained nothing ;)");
	}
}
