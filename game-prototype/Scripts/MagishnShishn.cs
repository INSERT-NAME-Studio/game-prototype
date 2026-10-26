using Godot;

namespace GamePrototype;

public partial class MagishnShishn : Node2D
{
	[Signal]
	public delegate void EnemyDefeatedEventHandler();
	
	[Export] private int _maxHealth;
	[Export] private int _currentHealth;
	
	[Export] private AnimationPlayer _genericAnimations;
	[Export] private AnimationPlayer _specificAnimations;

	public int CurrentHealth
	{
		get
		{
			return _currentHealth;
		}
		set
		{
			if (value <= 0)
			{
				GetDefeated();
				_currentHealth = 0;
				return;
			}
			
			_currentHealth = value;
		}
	}

	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnPlayerAttack()
	{
		_genericAnimations.Play("PlayerAttackStarted");
	}
	
	public void TakeDamage(int damage)
	{
		_genericAnimations.Play("RESET");
		_genericAnimations.Advance(0);

		if (damage <= 0)
		{
			return;
		}
		
		CurrentHealth -= damage;

		GD.Print(_currentHealth);

		if (_currentHealth <= 0)
		{
			return;
		}
		
		_genericAnimations.Play("GetHit");
		_specificAnimations.Play("GetHit");
		
		_specificAnimations.Queue("Idle");
	}

	public void GetDefeated()
	{
		_genericAnimations.Play("Defeated");
		_specificAnimations.Play("Defeated");

		EmitSignal(SignalName.EnemyDefeated);
	}
}
