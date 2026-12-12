using System;
using System.Text;
using ComputerInterface.Behaviors;
using ComputerInterface.Enumerations;
using ComputerInterface.Extensions;
using ComputerInterface.Interfaces;
using ComputerInterface.Models;
using GorillaNetworking;

namespace ComputerInterface.Views;

internal class DetailsEntry : IComputerViewEntry {
    public string EntryName => "Details";

    public Type EntryComputerView => typeof(DetailsView);
}

internal class DetailsView : ComputerView {
    private string _name;
    private int _playerCount;
    private int _playersBanned;
    private string _sessionName;

    public override void OnViewShown(object[] arguments) {
        _name = GameInterfaceService.GetPeerName();
        _playerCount = HowManyMonke.ThisMany == 12549 ? NetworkSystem.Instance.GlobalPlayerCount() : HowManyMonke.ThisMany;
        _playersBanned = GorillaComputer.instance.GetField<int>("usersBanned");
        _sessionName = GameInterfaceService.GetSessionName();
    }

    protected override string GetViewText() {
        StringBuilder stringBuilder = new();

        stringBuilder.BeginColor("ffffff50").Append("== ").EndColor();
        stringBuilder.Append("Details").BeginColor("ffffff50").Append(" ==").EndColor().AppendLines(2);

        stringBuilder.BeginColor("ffffff50").Append("Name: ").EndColor();
        stringBuilder.Append($"<size=50>{_name}</size>").AppendLine();
        stringBuilder.BeginColor("ffffff50").Append("Display Name: ").EndColor();
        stringBuilder.Append($"<size=50>{GorillaTagger.Instance.offlineVRRig.NormalizeName(true, _name).ToUpperInvariant()}</size>").AppendLines(3);

        stringBuilder.BeginColor("ffffff50").Append("Players Online: ").EndColor();
        stringBuilder.Append($"<size=50>{_playerCount}</size>").AppendLine();
        stringBuilder.BeginColor("ffffff50").Append("Users Banned: ").EndColor();
        stringBuilder.Append($"<size=50>{_playersBanned} (Yesterday)</size>").AppendLines(3);

        stringBuilder.BeginColor("ffffff50").Append("Current Room: ").EndColor();
        stringBuilder.Append($"<size=50>{(_sessionName.IsNullOrWhiteSpace() ? "-None-" : _sessionName)}</size>").AppendLine();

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