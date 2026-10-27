using Godot;

namespace GamePrototype.Scripts;

public partial class UiAndLogicConnector : Node
{
	[Export] private BattleRuler _battleRuler;
	[Export] private Ui _ui;
	
	public override void _Ready()
	{
		_ui.AttackButton.Pressed += OnAttackButtonPressed;
		_ui.AttackButton.Pressed += _battleRuler.MagishnShishn.OnPlayerAttack;

		_battleRuler.PlayerAttackFinished += OnPlayerAttackFinished;
		_battleRuler.MagishnShishn.EnemyDefeated += OnEnemyDefeated;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void OnAttackButtonPressed()
	{
		_ui.OnPlayerAttack();
		_battleRuler.OnPlayerAttack();
	}

	public void OnPlayerAttackFinished(int damageDealt)
	{
		_ui.TimeLeftBar.SetVisible(false);
		_battleRuler.AttackArea.SetVisible(false);

		switch (damageDealt)
		{
			case <= 0:
				_ui.ShowDialogWithText($"You have missed MagishnShishn");
				break;
			default:
				_ui.ShowDialogWithText($"You deal {damageDealt} damage to MagishnShishn");
				break;
		}
		
		_ui.SetUiButtonsDisabled(false);
	}

	public async void OnEnemyDefeated()
	{
		await ToSignal(_ui.DialogWindow, DialogWindow.SignalName.DialogFinished);
		
		_ui.ShowDialogWithText($"You have defeated MagishnShishn.\n\nYou gained nothing ;)");
	}
}
