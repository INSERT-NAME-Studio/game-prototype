using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class Onion : ItemResource
{
    private static readonly Texture2D DefaultIcon = GD.Load<Texture2D>("res://Assets/AttackMark.png");
    
    public Onion()
    {
        ItemIcon = DefaultIcon;
        ItemName = "Onion";
        ItemDescription = "Onion lol. Restores 3 hp";
    }
    
    public override void Use()
    {
        Console.WriteLine("You recovered 2 hp");
    }
}