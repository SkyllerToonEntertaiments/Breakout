using Godot;

public partial class Brick : StaticBody2D
{
    public enum BrickType{Blue, Red, Yellow, Green, Gray}
    [Export] private BrickType _type;
    [Export] private Sprite2D _sprite;
    private GameManager _gameManager;
    private PackedScene _powerUpScene = ResourceLoader.Load<PackedScene>("res://Scenes/power_up.tscn");
    private RandomNumberGenerator _random = new();
    private int _life;
    
    public override void _Ready()
    {
        _random.Randomize();
        _gameManager = GetTree().Root.GetNode<GameManager>("Main/GameManager");
        GenerateBrick();
        SetupBrick();
    }

    private void GenerateBrick()
    {
        float chance = _random.Randf();

        if (chance < 0.30f)
            _type = BrickType.Blue;
        else if (chance < 0.55f)
            _type = BrickType.Red;
        else if (chance < 0.75f)
            _type = BrickType.Green;
        else if (chance < 0.95f)
            _type = BrickType.Yellow;
        else
            _type = BrickType.Gray;
    }

    private void SetupBrick()
    {
        switch (_type)
        {
            case BrickType.Blue:
                _life = 1;
                _sprite.Modulate = Colors.Blue;
                break;

            case BrickType.Red:
                _life = 1;
                _sprite.Modulate = Colors.Red;
                break;

            case BrickType.Green:
                _life = 1;
                _sprite.Modulate = Colors.Green;
                break;

            case BrickType.Yellow:
                _life = 1;
                _sprite.Modulate = Colors.Yellow;
                break;

            case BrickType.Gray:
                _life = _random.RandiRange(2, 3);

                if (_life == 3)
                    _sprite.Modulate = new Color(0.25f, 0.25f, 0.25f);
                else
                    _sprite.Modulate = new Color(0.5f, 0.5f, 0.5f);

                break;
        }
    }

    public void Hit()
    {
        _life--;

        if (_life <= 0)
        {
            DestroyBrick();
            return;
        }

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (_type != BrickType.Gray)
            return;

        switch (_life)
        {
            case 2:
                _sprite.Modulate = new Color(0.5f, 0.5f, 0.5f);
                _gameManager.AddScore(100);
                return;

            case 1:
                _sprite.Modulate = new Color(0.75f, 0.75f, 0.75f);
                _gameManager.AddScore(100);
                return;
        }
    }

    public void DestroyBrick()
    {
        if (_random.Randf() < 0.1f)
        {
            var powerUp = _powerUpScene.Instantiate<PowerUp>();
            GetParent().AddChild(powerUp);
            powerUp.GlobalPosition = GlobalPosition;
        }
        
        _gameManager.AddScore(100);
        _gameManager.BrickDestroyed();
        QueueFree();
    }
}
