using Godot;
using System;

public partial class Cave : Node2D
{
    [Export] private Area2D _area2D;

	public override void _Ready()
    {
        _area2D.BodyEnterred += OnBodyEnterred;
        _area2D.BodyExited += OnBodyExited;
	}


    public override void _Process(double delta)
    {
    }

    // PRIVATE METHODS˝˝
    private void OnBodyEnterred(Node2D body)
	{
		if (body is CharacterBody2D)
		{
			_playerInRange = true;
			_prompt.Visible = true;
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body is CharacterBody2D)
		{
			_playerInRange = false;
			_prompt.Visible = false;
			CloseShop();
		}
	}
}
