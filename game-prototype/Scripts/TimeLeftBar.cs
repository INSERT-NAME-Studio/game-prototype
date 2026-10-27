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
		int timerLength = 3;
		var timer = GetTree().CreateTimer(timerLength);
		
		BarText.Text = "Time left";
		this.Value = this.MaxValue;
		
		SetVisible(true);
		
		_timeLeftBarTween = CreateTween();
		_timeLeftBarTween.TweenProperty(this, "value", 0, 3);
	}
}
