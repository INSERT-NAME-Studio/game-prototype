using GamePrototype.Scripts.BattleLogic.Enteties;
using Godot;

namespace GamePrototype.Scripts;

public partial class UiAndLogicConnector : Node
{
	[Export] private BattleLogic.BattleRuler _battleRuler;
	[Export] private Ui _ui;
	
	public override void _Ready()
	{
		_ui.AttackButton.Pressed += _battleRuler.OnPlayerAttack;
		_ui.FleeButton.Pressed += _battleRuler.Flee;

		_battleRuler.AttackHandler.PlayerAttackStarted += _ui.OnPlayerAttackStarted;
		_battleRuler.AttackHandler.PlayerAttackFinished += _ui.OnPlayerAttackFinished;

		_battleRuler.Enemies.EnemySelectionCanceled += _ui.OnPlayerAttackCanceled;
	}
}
