using Godot;
using System;

public partial class playAnimation : Node2D
{
	public override void _Ready()
    {
        // Pega o AnimatedSprite2D e roda a animação
        var sprite = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
        if (sprite != null)
            sprite.Play("default");
        else
            GD.PrintErr("[Begin] AnimatedSprite2D não encontrado!");
    }
}
