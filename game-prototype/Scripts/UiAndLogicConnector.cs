using Godot;

namespace GamePrototype.Scripts;

public partial class UiAndLogicConnector : Node
{
    [Export] private BattleLogic.BattleRuler _battleRuler;
    [Export] private UI.Ui _ui;

    public override void _Ready()
    {
        _ui.Buttons.Attack.Pressed += _battleRuler.OnPlayerAttack;
        _ui.Buttons.Items.Pressed += _battleRuler.OnItemsOpened;
        _ui.Buttons.Flee.Pressed += _battleRuler.Flee;

        _ui.Inventory.ItemSelected += _battleRuler.OnItemSelected;

        _battleRuler.AttackHandler.PlayerAttackStarted += _ui.OnPlayerAttackStarted;
        _battleRuler.AttackHandler.PlayerAttackFinished += _ui.OnPlayerAttackFinished;
        _battleRuler.Player.ItemListSent += _ui.OnItemListReceived;

        _battleRuler.Enemies.EnemySelectionCanceled += _ui.OnPlayerAttackCanceled;
    }
}