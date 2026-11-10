using Godot;

namespace GamePrototype.Scripts.UI.DialogWindowLogic;

public partial class DialogText : Label
{
    [Signal]
    public delegate void DialogFinishedEventHandler();
    
    private Tween _typewriterTween;

    public void ShowText(string text, float secondsPerCharacter)
    {
        Text = text;
        VisibleCharacters = 0;
		
        _typewriterTween?.Kill();
		
        float duration = text.Length * secondsPerCharacter;
        _typewriterTween = CreateTween();
        _typewriterTween.TweenProperty(this, "visible_characters", text.Length, duration);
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
                VisibleCharacters = Text.Length;
            }
            else
            {
                EmitSignal(SignalName.DialogFinished);
            }
        }
    }
}