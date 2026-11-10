using System;
using System.Collections.Generic;
using GamePrototype.Scripts.Resources;
using Godot;

namespace GamePrototype.Scripts.BattleLogic.Enteties;

public partial class Player : Node2D
{
    public event Action<IReadOnlyList<ItemResource>> ItemListSent;

    [Export] public int DamageValue;

    private List<ItemResource> _items = new List<ItemResource>()
    {
        new Onion(),
        new Banana(),
        new Ball(),
        new Cat(),
        new EternalBanana()
    };

    public void SendItemList()
    {
        ItemListSent?.Invoke(_items);
    }
}