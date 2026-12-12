using System;
using System.Text;
using ComputerInterface.Enumerations;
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

        stringBuilder.Append("Hello, Banana Mail!");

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