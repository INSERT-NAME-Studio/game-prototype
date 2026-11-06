using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class Banana : ItemResource
{
    public Banana()
    {
        ItemName = "Banana";
        ItemDescription = "Michael is that you? Heal 4 hp";
    }
    
    public override void Use()
    {
        Console.WriteLine("You recovered 4 hp");
    }
}