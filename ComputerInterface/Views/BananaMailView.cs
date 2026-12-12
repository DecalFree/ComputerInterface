using System;
using System.Text;
using ComputerInterface.Behaviors;
using ComputerInterface.Enumerations;
using ComputerInterface.Extensions;
using ComputerInterface.Interfaces;
using ComputerInterface.Models;

namespace ComputerInterface.Views;

internal class BananaMailEntry : IComputerViewEntry {
    public string EntryName => "Banana Mail";

    public Type EntryComputerView => typeof(BananaMailView);
}

internal class BananaMailView : ComputerView {
    protected override string GetViewText() {
        StringBuilder stringBuilder = new();

        stringBuilder.BeginCenter().AppendClr("== ", "ffffff50").Append("Banana Mail").AppendClr(" ==", "ffffff50").EndAlign().AppendLines(2);

        if (!GameInterfaceService.IsPeerSubscribedToGTFC) {
            stringBuilder.Append("You don't have an active Gorilla Tag Fan Club subscription, you can sign up at any GTFC Kiosk.");
        } else {
            // TODO: Show all messages.
        }

        return stringBuilder.ToString();
    }

    public override void OnButtonPressed(EKeyboardButton pressedButton) {
        switch (pressedButton) {
            case EKeyboardButton.Back:
                ReturnToMainMenu();
                break;
        }
    }
}