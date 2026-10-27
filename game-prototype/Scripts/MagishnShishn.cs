using System;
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
	
	[Export] public ProgressBar HpProgressBar { get; set; }
	private Tween _hpProgressBarTween;

	public int CurrentHealth
	{
		get
		{
			return _currentHealth;
		}
		set
		{
			SetCurrentHealth(value);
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

	public void SetCurrentHealth(int health)
	{
		if (health <= 0)
		{
			GetDefeated();
			
			_currentHealth = 0;
			UpdateHealthBar(0);
			
			return;
		}
			
		_currentHealth = health;
		UpdateHealthBar(_currentHealth);
	}

	private void UpdateHealthBar(int health)
	{
		_hpProgressBarTween = CreateTween();
		_hpProgressBarTween.TweenProperty(HpProgressBar, "value", health, 0.5);
	}
}
