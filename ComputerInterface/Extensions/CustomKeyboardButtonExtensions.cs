using ComputerInterface.Enumerations;

namespace ComputerInterface.Extensions;

public static class CustomKeyboardButtonExtensions {
    extension(EKeyboardButton keyboardButton) {
        public bool IsFunctionKey() {
            uint index = (uint)keyboardButton;
            return index is > 37 and < 49;
        }

        public bool IsNumberKey() {
            uint index = (uint)keyboardButton;
            return index <= 9;
        }

        public bool TryParseNumber(out int number) {
            if (keyboardButton.IsNumberKey()) {
                number = (int)keyboardButton;
                return true;
            }

            number = 0;
            return false;
        }

        public bool InRange(char from, char to) {
            char chr = keyboardButton.ToString().ToLowerInvariant()[0];
            return chr >= from && chr <= to;
        }
    }
}