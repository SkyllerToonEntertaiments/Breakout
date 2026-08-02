using Godot;

public partial class GameManager : Node
{
    [Export] private Node BrickContainer;
    [Export] private Ball _ball;
    [Export] private Player _player;
    [Export] private Label _scoreLabel, _timelabel, _winlabel;
    [Export] private Timer _serveTimer, _ranktimer;
    [Export] Button _start, _pause, _continue, _exit;
    public bool _game = false;
    private int _score = 0, _bricksRemaining, _time2;
    private double _time = 0;
    private SaveData _save;

    public override void _Ready()
    {
        _save = SaveData.Load();
        _scoreLabel.Text = _save.BestScore.ToString();
        _timelabel.Text = $"{_save.BestMinutes:00}:{_save.BestSeconds:00}";
        _serveTimer.Timeout += OnServeTimerTimeout;
        _bricksRemaining = BrickContainer.GetChildCount();
    }

    public override void _Process(double delta)
    {
        if(_game && _ranktimer.IsStopped())
        {
            _ranktimer.Start();
        }
    } 
    
    public void OnStartPressed()
    {
        _score = 0; 
        _time2 = 0;
        _time = 0;
        _scoreLabel.Text = _score.ToString();
        _timelabel.Text = $"{_time2:00}:{_time:00}";
        _start.Visible = false;
        _pause.Visible = true;
        _game = true;
        _ball.ResetBall();
        _serveTimer.Start();
    }

    public void OnPausePressed()
    {
        _pause.Visible = false;
        _continue.Visible = true;
        _exit.Visible = true;
        GetTree().Paused = true;
    }

    public void OnContinuePressed()
    {
        _continue.Visible = false;
        _pause.Visible = true;
        _exit.Visible = false;
        GetTree().Paused = false;
    }
    
    public void OnExitPressed()
    {
        GetTree().Paused = false;
        _game = false;
        GetTree().ChangeSceneToFile("res://Scenes/main.tscn");
    }

    private void OnServeTimerTimeout()
    {
        if (_player._life < 1 || _winlabel.Visible)
        {
            GetTree().ChangeSceneToFile("res://Scenes/main.tscn");
            return;
        }
            
        _ball.Serve();
    }

    public void BrickDestroyed()
    {
        _bricksRemaining--;

        GD.Print($"Restam {_bricksRemaining} tijolos");

        if (_bricksRemaining <= 0)
            Win();
    }

    public void AddScore(int points)
    {
        _score += points;
        _scoreLabel.Text = _score.ToString();
    }

    private void Win()
    {
        _game = false;
        _ranktimer.Stop();
        _save.TrySetBestScore(_score);
        _save.TrySetBestTime(_time2, (int)_time);
        _winlabel.Visible = true;
        _serveTimer.Start();
    }

    public void OutBall()
    {
        if(_player._life > 1)
        {
            _player._life -= 1;
            _ball.ResetBall();
            _serveTimer.Start();
        }
        else
        {
            _player._life -= 1;
            _ball.ResetBall();
            Win();
        }
    }

    private void OnRankTimerTimeout()
    {
        _time++;
        if (_time >= 60)
        {
            _time2++;
            _time = 0;
        }
        _timelabel.Text = $"{_time2:00}:{_time:00}";
    }
}