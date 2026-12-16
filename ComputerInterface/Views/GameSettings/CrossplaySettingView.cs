using System.Text;
using ComputerInterface.Behaviors;
using ComputerInterface.Behaviors.UI;
using ComputerInterface.Enumerations;
using ComputerInterface.Extensions;
using ComputerInterface.Models;

namespace ComputerInterface.Views.GameSettings;

internal class CrossplaySettingView : ComputerView {
    private readonly UISelectionHandler _selectionHandler = new(EKeyboardButton.Up, EKeyboardButton.Down) {
        MaximumIndex = 1
    };

    public CrossplaySettingView() => _selectionHandler.ConfigureSelectionIndicator($"<color=#{PrimaryColor}> ></color> ", "", "   ", "");

    protected override string GetViewText() {
        StringBuilder stringBuilder = new();

        stringBuilder.BeginCenter().Repeat("=", ScreenWidth).AppendLine();
        stringBuilder.Append("Crossplay Tab").AppendLine();
        stringBuilder.Repeat("=", ScreenWidth).EndAlign().AppendLines(2);

        stringBuilder.Append("Crossplay:").AppendLine();
        stringBuilder.Append(_selectionHandler.GetIndicatedText(0, "Enabled")).AppendLine();
        stringBuilder.Append(_selectionHandler.GetIndicatedText(1, "Disabled")).AppendLine();

        stringBuilder.AppendLines(3).AppendClr("* Crossplay lets you play with players on other platforms when in public rooms.", "ffffff50").AppendLine();

        return stringBuilder.ToString();
    }

    public override void OnButtonPressed(EKeyboardButton pressedButton) {
        switch (pressedButton) {
            case EKeyboardButton.Back:
                ShowView<GameSettingsView>();
                break;
            default:
                if (_selectionHandler.HandleButtonPress(pressedButton)) {
                    GameInterfaceService.Crossplay = _selectionHandler.CurrentSelectionIndex == 0;
                    UpdateViewScreen();
                }

                break;
        }
    }
}