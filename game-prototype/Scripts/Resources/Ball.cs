using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class Ball : ItemResource
{
    public Ball()
    {
        ItemName = "Ball";
        ItemDescription = "It's round and 4 dimensional.";
    }
    
    public override void Use()
    {
        Console.WriteLine("You almost died trying to eat a ball. You lost 15 hp");
    }
}