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
	
	public override void _Ready()
	{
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

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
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
		var timer = GetTree().CreateTimer(3.0);

		timer.Timeout += OnAttackTimerTimeout;
	}

	private void OnAttackTimerTimeout()
	{
		int damageDealt = 0;
		
		GD.Print("Timer Finished");
			
		if (AttackArea.AttackPointer.IsInsidePerfectStrikeArea)
		{
			damageDealt = Player.AttackValue;
				
		}
		else if (AttackArea.AttackPointer.IsInsideAttackMark && !AttackArea.AttackPointer.IsInsidePerfectStrikeArea)
		{
			damageDealt = (int)(Player.AttackValue * 0.75);
		}
			
		EmitSignal(SignalName.PlayerAttackFinished, damageDealt);
	}
}