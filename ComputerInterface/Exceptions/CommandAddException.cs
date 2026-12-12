using System;

namespace ComputerInterface.Exceptions;

public class CommandAddException(string commandName, string errorMessage) : Exception($"Error adding Command: {commandName}\n{errorMessage}");