using ComputerInterface.Behaviors;

namespace ComputerInterface.Models.Command;

public class CommandToken {
    private readonly CommandHandler _commandHandler;
    private readonly string _commandName;
    private readonly bool _success;

    private bool _isUnregistered;

    internal CommandToken(CommandHandler commandHandler, string commandName, bool success) {
        _commandHandler = commandHandler;
        _commandName = commandName;
        _success = success;
    }

    public void UnregisterCommand() {
        if (!_success || _isUnregistered)
            return;

        _isUnregistered = true;
        _commandHandler.UnregisterCommand(_commandName);
    }
}