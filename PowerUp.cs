using Godot;

public partial class PowerUp : Area2D
{
    private float _speed = 120f;

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += Vector2.Down * _speed * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is not Player player)
            return;

        player.Grow();
        QueueFree();
    }
}
