using Godot;

namespace GamePrototype.Scripts.BattleLogic.AttackLogic;

public partial class AttackArea : Area2D
{
    [Export] public AttackMark AttackMark;
    [Export] public CollisionShape2D AttackMarkSpawnArea;

    [Export] public AttackPointer AttackPointer;

    public override void _Ready()
    {
        AttackMark.BodyEntered += (body) =>
        {
            if (body == AttackPointer)
                AttackPointer.IsInsideAttackMark = true;
        };

        AttackMark.BodyExited += (body) =>
        {
            if (body == AttackPointer)
                AttackPointer.IsInsideAttackMark = false;
        };

        AttackMark.PerfectStrikeArea.BodyEntered += (body) =>
        {
            if (body == AttackPointer)
                AttackPointer.IsInsidePerfectStrikeArea = true;
        };

        AttackMark.PerfectStrikeArea.BodyExited += (body) =>
        {
            if (body == AttackPointer)
                AttackPointer.IsInsidePerfectStrikeArea = false;
        };
    }

    public void PositionAttackMarkAndPointer()
    {
        Vector2 viewportSize = GetViewport().GetVisibleRect().Size;
        Vector2 attackAreaStartingPosition = new Vector2(
            (float)(viewportSize.X * 0.5),
            (float)(viewportSize.Y * 0.3)
        );

        Vector2 attackMarkStartingPosition = AttackMark.GetRandomPointInSpawnArea(AttackMarkSpawnArea);
        Vector2 attackPointerStartingPosition = Vector2.Zero;

        SetPosition(attackAreaStartingPosition);
        AttackMark.SetPosition(attackMarkStartingPosition);
        AttackPointer.SetPosition(attackPointerStartingPosition);
    }
}