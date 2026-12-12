using System;
using System.Text;
using ComputerInterface.Enumerations;
using ComputerInterface.Interfaces;
using ComputerInterface.Models;

namespace ComputerInterface.Views;

internal class BananaWarsEntry : IComputerViewEntry {
    public string EntryName => "Banana Wars";

    public Type EntryComputerView => typeof(BananaWarsView);
}

internal class BananaWarsView : ComputerView {
    protected override string GetViewText() {
        StringBuilder stringBuilder = new();

        stringBuilder.Append("Hello, Banana Wars!");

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