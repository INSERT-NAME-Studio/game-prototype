using Godot;

namespace GamePrototype.Scripts;

public partial class AttackArea : Area2D
{
	[Export] public AttackMark AttackMark;
	[Export] public AttackPointer AttackPointer;
	[Export] public CollisionShape2D CollisionShape;

	public void PositionAttackMarkAndPointer()
	{
		Vector2 attackAreaStartingPosition = new Vector2((float)(GetViewport().GetVisibleRect().Size.X * 0.5),
			(float)(GetViewport().GetVisibleRect().Size.Y * 0.21));
		
		Vector2 attackMarkStartingPosition = Vector2.Zero;

		Vector2 attackPointerStartingPosition = new Vector2(0, -87);
		
		SetPosition(attackAreaStartingPosition);
		AttackMark.SetPosition(attackMarkStartingPosition);
		AttackPointer.SetPosition(attackPointerStartingPosition);
	}
}