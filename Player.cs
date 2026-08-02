using Godot;

public partial class Player : CharacterBody2D
{
    [Export] private float _speed = 400f;
    [Export] private GameManager _gamemanager;
    [Export] private Timer _growTimer;
    public int _life = 3;
    private Vector2 _originalScale;
    private float direction;
    private float PaddleHalfWidth()
    {
        var shape = GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect();
        return shape.Size.X * Scale.X / 2f;
    }

    public override void _Ready()
    {
        _originalScale = Scale;
        _growTimer.Timeout += OnGrowTimeout;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_gamemanager._game)
        {
            direction = Input.GetAxis("move_left", "move_right");
            float targetX = GlobalPosition.X + direction * _speed;

            GlobalPosition = new Vector2(Mathf.MoveToward(GlobalPosition.X, targetX,
            _speed * (float)delta), GlobalPosition.Y);
        }

        float halfWidth = PaddleHalfWidth();
        GlobalPosition = new Vector2(Mathf.Clamp(GlobalPosition.X, halfWidth, 640f - halfWidth), GlobalPosition.Y);
    }

    public void Grow()
    {
        Scale = new Vector2(2f, 1f);
        _growTimer.Start();
    }

    private void OnGrowTimeout()
    {
        Scale = _originalScale;
    }
}
