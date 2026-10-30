using Godot;

namespace GamePrototype.Scripts;

public partial class UiAndLogicConnector : Node
{
	[Export] private BattleRuller.BattleRuler _battleRuler;
	[Export] private Ui _ui;
	
	public override void _Ready()
	{
		_ui.AttackButton.Pressed += _battleRuler.OnPlayerAttack;
		_ui.AttackButton.Pressed += _battleRuler.MagishnShishn.OnPlayerAttack;

		_battleRuler.AttackHandler.PlayerAttackFinished += _ui.OnPlayerAttackFinished;
		_battleRuler.MagishnShishn.EnemyDefeated += _ui.OnEnemyDefeated;
	}
}
