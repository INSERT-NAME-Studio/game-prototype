using Godot;

namespace GamePrototype.Scripts;

public partial class TimeLeftBar : ProgressBar
{
	[Export] public Label BarText {get; set;}
	private Tween _timeLeftBarTween;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnPlayerAttack()
	{
		if (_timeLeftBarTween != null && _timeLeftBarTween.IsRunning())
		{
			_timeLeftBarTween.Kill();
		}
		
		Value = MaxValue;
		BarText.Text = "Time left";
		
		SetVisible(true);
		
		_timeLeftBarTween = CreateTween();
		_timeLeftBarTween.TweenProperty(this, Range.PropertyName.Value.ToString(), 0.0f, 3.0f);
	}
}
