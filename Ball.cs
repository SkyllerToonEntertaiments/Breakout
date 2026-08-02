using Godot;

public partial class Ball : CharacterBody2D
{
    const float MinimumAngle = 0.10f, InitialSpeed = 250;
    [Export] private GameManager _gameManager;
    [Export] private AudioStreamPlayer2D _pongsfx, _goalsfx;
    [Export] private Player _player;
    private float _speed = 250f;
    public Vector2 _direction;
    private RandomNumberGenerator _random = new();
    private bool _moving = false;

    public override void _Ready() => _random.Randomize();
    
     public override void _PhysicsProcess(double delta)
    {
        if (!_moving)
            return;
        
        Velocity = _direction * _speed;

        MoveAndSlide();

        if (GetRealVelocity().LengthSquared() < 1f)
            GlobalPosition += _direction * 5f;

        HandleCollisions();
    }

    private void HandleCollisions()
    {
        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            var collision = GetSlideCollision(i);

            if (collision.GetCollider() is not Node2D collider)
                continue;
            
            switch (collider.Name)
            {
                case "BottomWall":

                    HandleGoalCollision();
                    return;

                case "TopWall":
                case "LeftWall":
                case "RightWall":

                    HandleWallCollision(collision);
                    return;

                case "Player":

                    HandlePaddleCollision(1f, CalculateBounceAngle(collider));
                    return;

                case var _ when collider is Brick brick:
                
                    brick.Hit();
                    HandleWallCollision(collision);
                    return;
            }
        }
    }

    private float CalculateBounceAngle(Node2D paddle)
    {
        float paddleWidth = paddle.GetNode<CollisionShape2D>("CollisionShape2D").Shape.GetRect().Size.X;
        float difference = (GlobalPosition.X - paddle.GlobalPosition.X) / (paddleWidth / 2f);
        
        difference = Mathf.Clamp(difference, -1f, 1f);

        if (Mathf.Abs(difference) < MinimumAngle)
            difference = Mathf.Sign(difference == 0 ? 1 : difference) * MinimumAngle;
        
        return difference;
    }

    private void HandleWallCollision(KinematicCollision2D collision)
    {
        Vector2 normal = collision.GetNormal();
        if (_direction.Dot(normal) < 0)
            _direction = _direction.Bounce(collision.GetNormal());
        if (_pongsfx != null)
            _pongsfx.Play();
    }

    private void HandleGoalCollision()
    {
        _gameManager.OutBall();
        
        if (_goalsfx != null)
            _goalsfx.Play();
            
        if (_player._life < 1 && !_goalsfx.Playing)    
            QueueFree();
    }

    private void HandlePaddleCollision(float xDirection, float difference)
    {
        _direction = new Vector2(difference, -1).Normalized();
        if (_pongsfx != null)
            _pongsfx.Play();
    }

    public void Serve()
    {
        float x = _random.RandfRange(-0.8f, 0.8f);

        _direction = new Vector2(x, -1).Normalized();

        if (_random.Randf() < 0.5f)
            _direction.X *= -1;

        _moving = true;
    }

    public void ResetBall()
    {
        GlobalPosition = new Vector2(320, 160);

        _speed = InitialSpeed;

        _moving = false;
    }
}