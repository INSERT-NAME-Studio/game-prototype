using GamePrototype.Scripts.BattleLogic.AttackLogic;
using GamePrototype.Scripts.BattleLogic.EnemySelectionLogic;
using GamePrototype.Scripts.BattleLogic.Enteties;
using GamePrototype.Scripts.Resources;
using Godot;

namespace GamePrototype.Scripts.BattleLogic;

public partial class BattleRuler : Node2D
{
    [Export] public Player Player;
    [Export] public Enemies Enemies;

    [Export] public AttackHandler AttackHandler;

    public override void _Ready()
    {
        AttackHandler.PlayerDamageValue = Player.DamageValue;

        Enemies.EnemySelected += AttackHandler.Attack;
        AttackHandler.PlayerAttackFinished += Enemies.OnPlayerAttackFinished;
    }

    public void OnPlayerAttack()
    {
        Enemies.StartEnemySelection();
    }

    public void OnItemsOpened()
    {
        Player.SendItemList();
    }

    public void OnItemSelected(ItemResource item)
    {
        item.Use();
    }

    public void Flee()
    {
        GetTree().Quit();
    }
}