using Godot;

namespace GamePrototype.Scripts.BattleLogic.AttackLogic;

public partial class AttackPointer : CharacterBody2D
{
    public const float Speed = 300.0f;

    private bool _isInsideAttackMark = false;
    public bool IsInsideAttackMark { get; set; }

    private bool _isInsidePerfectStrikeArea = false;
    public bool IsInsidePerfectStrikeArea { get; set; }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Get the input direction and handle the movement/deceleration.
        // As good practice, you should replace UI actions with custom gameplay actions.
        Vector2 direction = Input.GetVector("ControlLeft", "ControlRight", "ControlUp", "ControlDown");
        if (direction != Vector2.Zero)
        {
            velocity.X = direction.X * Speed;
            velocity.Y = direction.Y * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
            velocity.Y = Mathf.MoveToward(Velocity.Y, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
    }
}