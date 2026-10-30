using Godot;

namespace GamePrototype.Scripts.BattleRuller.AttackHendler;

public partial class AttackHandler : Node2D
{
	[Signal]
	public delegate void PlayerAttackFinishedEventHandler(int damageDealt);
	
	[Export] public AttackArea AttackArea;
	[Export] private Timer _playerAttackTimer;

	public int PlayerDamageValue { get; set; }
	private bool _attacking;
	
	public override void _Ready()
	{
		_playerAttackTimer.Timeout += FinishAttack;
	}

	public void Attack()
	{
		AttackArea.PositionAttackMarkAndPointer();
		AttackArea.Visible = true;
		
		_playerAttackTimer.Start();
		_attacking = true;
	}

	private void FinishAttack()
	{
		AttackArea.SetVisible(false);
		_attacking = false;
		
		int damageDealt = CalculatePlayerDamageDealt();
		EmitSignal(SignalName.PlayerAttackFinished, damageDealt);
	}
	
	private int CalculatePlayerDamageDealt()
	{
		int damageDealt = 0;
		
		if (AttackArea.AttackPointer.IsInsidePerfectStrikeArea)
		{
			damageDealt = PlayerDamageValue;
				
		}
		else if (AttackArea.AttackPointer.IsInsideAttackMark && !AttackArea.AttackPointer.IsInsidePerfectStrikeArea)
		{
			damageDealt = (int)(PlayerDamageValue * 0.75);
		}

		return damageDealt;
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!_attacking)
		{
			return;
		}
		
		if (@event.IsActionPressed("ConfirmAttack"))
		{
			GetViewport().SetInputAsHandled();

			_playerAttackTimer.Stop();
			FinishAttack();
		}
	}
}
