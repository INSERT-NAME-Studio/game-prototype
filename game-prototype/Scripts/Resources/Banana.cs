using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class Banana : ItemResource
{
    private static readonly Texture2D DefaultIcon = GD.Load<Texture2D>("res://Assets/AttackMark.png");

    public Banana()
    {
        ItemIcon = DefaultIcon;
        ItemName = "Banana";
        ItemDescription = "Michael is that you? Heal 4 hp";
    }

    public override void Use()
    {
        Console.WriteLine("You recovered 4 hp");
    }
}