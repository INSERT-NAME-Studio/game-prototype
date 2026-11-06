using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class EternalBanana : ItemResource
{
    public EternalBanana()
    {
        ItemName = "Eternal Banana";
        ItemDescription = "And so it stands. Heal 5 hp. Has unlimited uses";
        
        Consumable = false;
    }
    
    public override void Use()
    {
        Console.WriteLine("You recovered 5 hp");
    }
}