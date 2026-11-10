using Godot;

namespace GamePrototype.Scripts.BattleLogic.AttackLogic;

public partial class AttackMark : Area2D
{
    [Export] public Area2D PerfectStrikeArea;

    public Vector2 GetRandomPointInSpawnArea(CollisionShape2D spawnArea)
    {
        CircleShape2D circle = spawnArea.Shape as CircleShape2D;
        if (circle == null)
        {
            return Vector2.Zero;
        }

        float radius = circle.Radius;

        float angle = (float)GD.RandRange(0, Mathf.Tau);
        float distance = Mathf.Sqrt(GD.Randf()) * radius;

        Vector2 randomOffset = new Vector2(distance * Mathf.Cos(angle), distance * Mathf.Sin(angle));

        return spawnArea.Position + randomOffset;
    }
}