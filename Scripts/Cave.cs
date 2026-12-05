using Godot;
using System;

public partial class Cave : Node2D
{
    [Export] private Area2D _area2D;

    private bool _playerInRange = false;

	public override void _Ready()
	{
		_area2D.BodyEnterred += OnBodyEnterred;
		_area2D.BodyExited += OnBodyExited;
	}

	// PRIVATE METHODS
	private void OnBodyEnterred(Node2D body)
	{
		if (body is CharacterBody2D)
		{
			_playerInRange = true;
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body is CharacterBody2D)
		{
			_playerInRange = false;
		}
	}
}
