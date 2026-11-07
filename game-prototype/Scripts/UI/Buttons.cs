using Godot;

namespace GamePrototype.Scripts.UI;

public partial class Buttons : GridContainer
{
	[Export] public Button Attack{ get; set; }
	[Export] public Button Interact{ get; set; }
	[Export] public Button Items{ get; set; }
	[Export] public Button Flee{ get; set; }
	
	public void SetUiButtonsDisabled(bool isDisabled)
	{
		foreach (Node node in GetTree().GetNodesInGroup("UiButtons"))
		{
			if (node is not Button button)
			{
				continue;
			}
			
			button.SetDisabled(isDisabled);
			button.FocusMode = isDisabled ? FocusModeEnum.None : FocusModeEnum.All;
			if (button.HasFocus())
			{
				button.ReleaseFocus();
			}
		}
	}
}
