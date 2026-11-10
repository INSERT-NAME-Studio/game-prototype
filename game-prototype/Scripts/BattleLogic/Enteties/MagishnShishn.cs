using Godot;

namespace GamePrototype.Scripts.BattleLogic.Enteties;

public partial class MagishnShishn : Node2D
{
    [Signal]
    public delegate void EnemyDefeatedEventHandler(MagishnShishn enemy);

    [Export] private int _maxHealth;
    [Export] private int _currentHealth;

    [Export] public AnimationPlayer GenericAnimations;
    [Export] public AnimationPlayer SpecificAnimations;

    [Export] public ProgressBar HpProgressBar { get; set; }
    private Tween _hpProgressBarTween;

    public int CurrentHealth
    {
        get { return _currentHealth; }
        set { SetCurrentHealth(value); }
    }

    public void OnPlayerAttack()
    {
        GenericAnimations.Play("PlayerAttackStarted");
    }

    public void OnPlayerAttackFinished(int damageDealt)
    {
        if (_currentHealth <= 0)
        {
            return;
        }

        GenericAnimations.Play("RESET");
        GenericAnimations.Advance(0);

        SpecificAnimations.Queue("Idle");
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        CurrentHealth -= damage;

        if (_currentHealth <= 0)
        {
            return;
        }

        GenericAnimations.Play("GetHit");
        SpecificAnimations.Play("GetHit");

        SpecificAnimations.Queue("Idle");
    }

    public async void GetDefeated()
    {
        HpProgressBar.SetVisible(false);

        GenericAnimations.Play("Defeated");
        SpecificAnimations.Play("Defeated");

        EmitSignal(SignalName.EnemyDefeated, this);

        await ToSignal(SpecificAnimations, AnimationMixer.SignalName.AnimationFinished);

        QueueFree();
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