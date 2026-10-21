using Godot;
using System;
using GamePrototype.Scripts;

public partial class AttackArea : Area2D
{
	[Export] public AttackMark AttackMark;
	[Export] public AttackPointer AttackPointer;
	[Export] public CollisionShape2D CollisionShape;
}
