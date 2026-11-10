using System;
using Godot;

namespace GamePrototype.Scripts.Resources;

[GlobalClass]
public partial class ItemResource : Resource
{
    [Export] public Texture2D ItemIcon { get; set; }
    [Export] public string ItemName { get; set; }
    [Export] public string ItemDescription { get; set; }
    [Export] public bool Consumable { get; set; } = true;

    public virtual void Use()
    {
        Console.WriteLine("Item used");
    }
}