using Godot;

public partial class LifeBox : HBoxContainer
{
    [Export] private Player _player;
    [Export] private TextureRect _ball, _ball2, _ball3;

    public override void _Process(double delta)
    {
        _ball.Visible = _player._life >= 1;
        _ball2.Visible = _player._life >= 2;
        _ball3.Visible = _player._life >= 3;
    }
}
