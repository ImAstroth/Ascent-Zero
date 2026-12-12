using Godot;
using System;

public partial class Cave : Node2D
{
	[Export] private Area2D _area2D;

	private bool _playerInRange = false;

	public override void _Ready()
	{
		_area2D.BodyEntered += OnBodyEnterred;
		_area2D.BodyExited += OnBodyExited;
	}

	// PRIVATE METHODS
	private void OnBodyEnterred(Node2D body)
	{
		if (body is CharacterBody2D)
		{
      GD.Print("PLAYER ENTERRED");
			_playerInRange = true
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body is CharacterBody2D)
		{
      GD.Print("PLAYER Entered");
			_playerInRange = false;
		}
	}
}
