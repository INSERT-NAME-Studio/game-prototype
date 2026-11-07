using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class Cat : ItemResource
{
    private static readonly Texture2D DefaultIcon = GD.Load<Texture2D>("res://Assets/AttackMark.png");
    
    public Cat()
    {
        ItemIcon = DefaultIcon;
        ItemName = "Cat";
        ItemDescription = "Where did you even get it from?\nAnd no you can't eat it";

        Consumable = false;
    }
    
    public override void Use()
    {
        Console.WriteLine("You pet the cat. You have recovered :3 hp");
    }   
}