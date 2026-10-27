using Godot;

namespace GamePrototype.Scripts;

public partial class AttackPointer : CharacterBody2D
{
	public const float Speed = 300.0f;

	private bool _isInsideAttackMark = false;
	public bool IsInsideAttackMark
	{
		get
		{
			return _isInsideAttackMark;
		}
		set
		{
			SetIsInsideAttackMark(value);
		}
	}

	private bool _isInsidePerfectStrikeArea = false;
	public bool IsInsidePerfectStrikeArea
	{
		get
		{
			return _isInsidePerfectStrikeArea;
		}
		set
		{
			SetIsInsidePerfectStrikeArea(value);
		}
	}

	public override void _Ready()
	{
		
	}
	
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

	public void SetIsInsideAttackMark(bool value)
	{
		_isInsideAttackMark = value;
	}

	public void SetIsInsidePerfectStrikeArea(bool value)
	{
		_isInsidePerfectStrikeArea = value;
	}
}
