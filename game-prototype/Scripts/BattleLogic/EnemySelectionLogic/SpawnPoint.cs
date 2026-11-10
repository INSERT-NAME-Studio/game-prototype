using GamePrototype.Scripts.BattleLogic.Enteties;
using Godot;

namespace GamePrototype.Scripts.BattleLogic.EnemySelectionLogic;

public partial class SpawnPoint : Marker2D
{
    public MagishnShishn Enemy { get; private set; }

    public override void _Ready()
    {
        Enemy = GetNode<MagishnShishn>("MagishnShishn");
    }
}