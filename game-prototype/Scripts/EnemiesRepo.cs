using System.Collections.Generic;
using Godot;

namespace GamePrototype.Scripts;

public partial class EnemiesRepo : Node2D
{
	[Export] public EnemySpawnPoint EnemySpawnPointOne;
	[Export] public EnemySpawnPoint EnemySpawnPointTwo;
	[Export] public EnemySpawnPoint EnemySpawnPointThree;
	
	private List<MagishnShishn> _enemies;

	public override void _Ready()
	{
		_enemies = new List<MagishnShishn>()
		{
			EnemySpawnPointOne.Enemy,
			EnemySpawnPointTwo.Enemy,
			EnemySpawnPointThree.Enemy
		};
	}

	public List<MagishnShishn> GetEnemiesList()
	{
		return _enemies;
	}
}