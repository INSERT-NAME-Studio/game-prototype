using System;
using System.Collections.Generic;
using GamePrototype.Scripts.BattleLogic.Enteties;
using Godot;

namespace GamePrototype.Scripts.BattleLogic.EnemySelectionLogic;

public partial class Enemies : Node2D
{
    [Signal]
    public delegate void EnemySelectedEventHandler(MagishnShishn enemy);

    [Signal]
    public delegate void EnemySelectionCanceledEventHandler();
    
    [Export] private SpawnPoint _spawnPointOne;
    [Export] private SpawnPoint _spawnPointTwo;
    [Export] private SpawnPoint _spawnPointThree;
    
    private List<MagishnShishn> _enemies;
    
    private MagishnShishn _selectedEnemy;
    private int _currentIndex;

    private bool _selecting = false;

    public override void _Ready()
    {
        _enemies = new List<MagishnShishn>()
        {
            _spawnPointOne.Enemy,
            _spawnPointTwo.Enemy,
            _spawnPointThree.Enemy
        };

        foreach (var enemy in _enemies)
        {
            enemy.EnemyDefeated += OnEnemyDefeated;
        }
    }
    
    private void OnEnemyDefeated(MagishnShishn enemy)
    {
        enemy.EnemyDefeated -= OnEnemyDefeated;
        _enemies.Remove(enemy);
    }

    public void StartEnemySelection()
    {
        _currentIndex = 0;
        _selectedEnemy = _enemies[_currentIndex];
        
        _selecting = true;
        
        _selectedEnemy.GenericAnimations.Play("Focused");
    }

    private void FinishEnemySelection()
    {
        _selecting = false;
        
        _selectedEnemy.GenericAnimations.Play("RESET");
        _selectedEnemy.GenericAnimations.Advance(0);
        
        HideAllEnemies();
        EmitSignal(SignalName.EnemySelected, _selectedEnemy);
    }
    
    private void HideAllEnemies()
    {
        foreach (var enemy in _enemies)
        {
            enemy.OnPlayerAttack();
        }
    }

    public void OnPlayerAttackFinished(int damageDealt)
    {
        foreach (var enemy in _enemies)
        {
            enemy.OnPlayerAttackFinished(damageDealt);
        }
    }

    private void FocusChanged()
    {
        _selectedEnemy.GenericAnimations.Play("RESET");
        
        _selectedEnemy = _enemies[_currentIndex];
        
        _selectedEnemy.GenericAnimations.Play("Focused");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!_selecting)
        {
            return;
        }

        if (@event.IsActionPressed("ui_right"))
        {
            _currentIndex = (_currentIndex - 1 + _enemies.Count) % _enemies.Count;
            
            FocusChanged();
        }
        
        else if (@event.IsActionPressed("ui_left"))
        {
            _currentIndex = (_currentIndex + 1 + _enemies.Count) % _enemies.Count;
            
            FocusChanged();
        }
        
        else if (@event.IsActionPressed("ui_accept"))
        {
            FinishEnemySelection();
        }
        
        else if (@event.IsActionPressed("ui_cancel"))
        {
            _selecting = false;
            _selectedEnemy.GenericAnimations.Play("RESET");
            
            EmitSignal(SignalName.EnemySelectionCanceled);
        }
        
        GetViewport().SetInputAsHandled();
    }
}