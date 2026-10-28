using Godot;

namespace GamePrototype.Scripts;

public partial class EnemySpawnPoint : Marker2D
{
	[Export] public MagishnShishn Enemy { get; set; }
}
