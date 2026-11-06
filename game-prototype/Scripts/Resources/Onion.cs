using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class Onion : ItemResource
{
    public Onion()
    {
        ItemName = "Onion";
        ItemDescription = "Onion lol. Restores 3 hp";
    }
    
    public override void Use()
    {
        Console.WriteLine("You recovered 2 hp");
    }
}