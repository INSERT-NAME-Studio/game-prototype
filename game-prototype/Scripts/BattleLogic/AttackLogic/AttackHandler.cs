using GamePrototype.Scripts.BattleLogic.Enteties;
using Godot;

namespace GamePrototype.Scripts.BattleLogic.AttackLogic;

public partial class AttackHandler : Node2D
{
    [Signal]
    public delegate void PlayerAttackStartedEventHandler(double timerDuration);

    [Signal]
    public delegate void PlayerAttackFinishedEventHandler(int damageDealt);

    [Export] public AttackArea AttackArea;
    [Export] private Timer _playerAttackTimer;

<<<<<<< HEAD
    public int PlayerDamageValue { get; set; }
=======
	private void FinishAttack()
	{
		AttackArea.SetVisible(false);
		_attacking = false;
		
		int damageDealt = CalculatePlayerDamageDealt();
		
		EmitSignal(SignalName.PlayerAttackFinished, damageDealt);
		
		_enemy.TakeDamage(damageDealt);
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
>>>>>>> 31e93f9e7c77dea663d87e25b825203b3312a14c

    private MagishnShishn _enemy;
    private bool _attacking;

    public override void _Ready()
    {
        _playerAttackTimer.Timeout += FinishAttack;
    }

    public void Attack(MagishnShishn enemy)
    {
        _enemy = enemy;

        AttackArea.PositionAttackMarkAndPointer();
        AttackArea.Visible = true;

        EmitSignal(SignalName.PlayerAttackStarted, _playerAttackTimer.WaitTime);

        _playerAttackTimer.Start();
        _attacking = true;
    }
    
    private void FinishAttack()
    {
        AttackArea.SetVisible(false);
        _attacking = false;

        int damageDealt = CalculatePlayerDamageDealt();

        EmitSignal(SignalName.PlayerAttackFinished, damageDealt);

        _enemy.TakeDamage(damageDealt);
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