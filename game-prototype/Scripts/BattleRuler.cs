using System;
using System.Collections.Generic;
using Godot;

namespace GamePrototype.Scripts;

public partial class BattleRuler : Node2D
{
	[Signal]
	public delegate void PlayerAttackFinishedEventHandler(int damageDealt);

	public enum BattleState
	{
		PlayerMenu,
		SelectingTarget,
		AttackMinigame,
		EnemyTurn
	}
	
	[Export] public Player Player;
	[Export] public MagishnShishn MagishnShishn;
	[Export] public AttackArea AttackArea;
	
	public List<MagishnShishn> Enemies;
	private int _targetIndex;
	
	public BattleState State;
	private Timer _playerAttackTimer;
	
	public override void _Ready()
	{
		Enemies = GetNode<EnemiesRepo>("Enemies").GetEnemiesList();
		
		State = BattleState.PlayerMenu;
		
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
	
	public void OnAttackButtonPressed()
	{
		if (Enemies.Count == 0) return;
		
		if (Enemies.Count == 1)
		{
			_targetIndex = 0;
			
			//TODO Initiate attack minigame
			
			return;
		}

		State = BattleState.SelectingTarget;
		_targetIndex = 0;
	}

	public void OnPlayerAttack()
	{
		AttackArea.PositionAttackMarkAndPointer();
		AttackArea.Visible = true;
		
		_playerAttackTimer.Start();
		State = BattleState.AttackMinigame;
	}

	private void OnAttackTimerTimeout()
	{
		State = BattleState.PlayerMenu;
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
		if (State == BattleState.AttackMinigame)
		{
			if (@event.IsActionPressed("ConfirmAttack"))
			{
				GetViewport().SetInputAsHandled();
			
				_playerAttackTimer.Stop();
				OnAttackTimerTimeout();
			}
		}
		
		else if (State == BattleState.SelectingTarget)
		{
			if (@event.IsActionPressed("ui_left"))
			{
				_targetIndex = (_targetIndex + 1) % Enemies.Count;
			}

			if (@event.IsActionPressed("ui_right"))
			{
				_targetIndex = (_targetIndex - 1 + Enemies.Count) % Enemies.Count;
			}

			if (@event.IsActionPressed("ui_accept"))
			{
				//TODO initiate attack minigame
			}

			if (@event.IsActionPressed("ui_cancel"))
			{
				State = BattleState.PlayerMenu;
			}
		}
	}
}