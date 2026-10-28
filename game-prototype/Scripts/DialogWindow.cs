using Godot;

namespace GamePrototype;

public partial class DialogWindow : MarginContainer
{
	[Signal]
	public delegate void DialogFinishedEventHandler();
	
	private Label _textLabel;
	private Tween _typewriterTween;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_textLabel = GetNode<Label>("PanelContainer/Label");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	
	public void ShowText(string text, float secondsPerCharacter = 0.04f)
	{
		_textLabel.Text = text;
		_textLabel.VisibleCharacters = 0;
		
		_typewriterTween?.Kill();
		
		float duration = text.Length * secondsPerCharacter;
		_typewriterTween = CreateTween();
		_typewriterTween.TweenProperty(_textLabel, "visible_characters", text.Length, duration);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!Visible)
		{
			return;
		}

		bool buttonPressed = @event.IsActionPressed("ui_accept") || @event.IsActionPressed("ui_cancel");

		if (buttonPressed)
		{
			GetViewport().SetInputAsHandled();
			
			if (_typewriterTween != null && _typewriterTween.IsRunning())
			{
				_typewriterTween.Kill();
				_textLabel.VisibleCharacters = _textLabel.Text.Length;
			}
			else
			{
				EmitSignal(SignalName.DialogFinished);
			}
		}
	}
}
