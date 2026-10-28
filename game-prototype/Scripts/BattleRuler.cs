using System;
using Godot;

namespace GamePrototype.Scripts;

public partial class BattleRuler : Node2D
{
	[Signal]
	public delegate void PlayerAttackFinishedEventHandler(int damageDealt);
	
	[Export] public Player Player;
	[Export] public MagishnShishn MagishnShishn;

	[Export] public AttackArea AttackArea;
	
	private Timer _playerAttackTimer;
	private bool _attacking;
	
	public override void _Ready()
	{
		_playerAttackTimer = new Timer
		{
			WaitTime = 3.0,
			OneShot = true
		};
		_playerAttackTimer.Timeout += OnAttackTimerTimeout;
		AddChild(_playerAttackTimer);
		
		PlayerAttackFinished += MagishnShishn.TakeDamage;

		AttackArea.AttackMark.BodyEntered += (body) => 
		{
			if (body == AttackArea.AttackPointer)
				AttackArea.AttackPointer.SetIsInsideAttackMark(true);
		};
		
		AttackArea.AttackMark.BodyExited += (body) => 
		{
			if (body == AttackArea.AttackPointer)
				AttackArea.AttackPointer.SetIsInsideAttackMark(false);
		};
		
		AttackArea.AttackMark.PerfectStrikeArea.BodyEntered += (body) => 
		{
			if (body == AttackArea.AttackPointer)
				AttackArea.AttackPointer.SetIsInsidePerfectStrikeArea(true);
		};
		
		AttackArea.AttackMark.PerfectStrikeArea.BodyExited += (body) => 
		{
			if (body == AttackArea.AttackPointer)
				AttackArea.AttackPointer.SetIsInsidePerfectStrikeArea(false);
		};
	}

	public void OnPlayerAttack()
	{
		PositionAttackMarkAndPointer();
		AttackArea.Visible = true;
		
		StartPlayerAttackMinigame();
	}

	private void PositionAttackMarkAndPointer()
	{
		Vector2 attackAreaStartingPosition = new Vector2((float)(GetViewport().GetVisibleRect().Size.X * 0.5),
			(float)(GetViewport().GetVisibleRect().Size.Y * 0.21));
		
		Vector2 attackMarkStartingPosition = Vector2.Zero;

		Vector2 attackPointerStartingPosition = new Vector2(0, -87);
		
		AttackArea.SetPosition(attackAreaStartingPosition);
		AttackArea.AttackMark.SetPosition(attackMarkStartingPosition);
		AttackArea.AttackPointer.SetPosition(attackPointerStartingPosition);
	}

	private void StartPlayerAttackMinigame()
	{
		_playerAttackTimer.Start();
		_attacking = true;
	}

	private void OnAttackTimerTimeout()
	{
		_attacking = false;
		int damageDealt = CalculatePlayerDamageDealt();
		
		EmitSignal(SignalName.PlayerAttackFinished, damageDealt);
	}

	private int CalculatePlayerDamageDealt()
	{
		int damageDealt = 0;
		
		if (AttackArea.AttackPointer.IsInsidePerfectStrikeArea)
		{
			damageDealt = Player.AttackValue;
				
		}
		else if (AttackArea.AttackPointer.IsInsideAttackMark && !AttackArea.AttackPointer.IsInsidePerfectStrikeArea)
		{
			damageDealt = (int)(Player.AttackValue * 0.75);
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
			OnAttackTimerTimeout();
		}
	}
}