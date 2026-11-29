using System.Text;
using ComputerInterface.Enumerations;
using ComputerInterface.Extensions;
using ComputerInterface.Models;

namespace ComputerInterface.Views.Warnings;

internal class SafetyWarningView : ComputerView {
    protected override string GetViewText() {
        StringBuilder stringBuilder = new();

        stringBuilder.BeginColor("ffffff50").Append("== ").EndColor();
        stringBuilder.Append("Safety Warning").BeginColor("ffffff50").Append(" ==").EndColor().AppendLines(2);

        if (!Constants.UsingTianjo) {
            stringBuilder.Append("There have been recent CI fixes that have things like Console in them.").AppendLines(2);
            stringBuilder.AppendLine("The only safe place to get CI is at github.com/DecalFree/ComputerInterface, monkeforge.org/view/computerinterface, or through trusted Mod Managers recommended by the GTMG.");
        } else {
            stringBuilder.Append("It seems that you're using a version of Computer Interface from tianjo.cc/goldentrophy/ComputerInterface").AppendLines(2);
            stringBuilder.Append("The current maintainer of the mod, DecalFree, has given Goldentrophy Software permission to release updates to Tianjo through Goldentrophy Services.");
        }

        stringBuilder.AppendLines(2).AppendClr("* Press Enter to acknowledge that you understand these safety concerns.", "ffffff50").AppendLine();

        return stringBuilder.ToString();
    }

    public override void OnButtonPressed(EKeyboardButton pressedButton) {
        switch (pressedButton) {
            case EKeyboardButton.Enter:
                PluginCore.CIConfig.AcknowledgedSafetyWarning.Value = true;
                ReturnToMainMenu();
                break;
        }
    }
}
