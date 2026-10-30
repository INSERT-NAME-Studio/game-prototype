using GamePrototype.Scripts.BattleRuller.AttackHendler;
using Godot;

namespace GamePrototype.Scripts.BattleRuller;

public partial class BattleRuler : Node2D
{
	[Export] public Player Player;
	[Export] public MagishnShishn MagishnShishn;

	[Export] public AttackHandler AttackHandler;
	
	public override void _Ready()
	{
		AttackHandler.PlayerDamageValue = Player.DamageValue;
		AttackHandler.PlayerAttackFinished += MagishnShishn.TakeDamage;
	}

	public void OnPlayerAttack()
	{
		AttackHandler.Attack();
	}
}