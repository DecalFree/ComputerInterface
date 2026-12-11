namespace ComputerInterface;

internal class Constants {
    public const string Guid = "tonimacaroni.computerinterface";

    public const string Name = "Computer Interface";
    public const string Version = "2.1.6";
    public const string Author = "ToniMacaroni";

    public const int MaxSessionNameLength = 10;
    public const int MaxPeerNameLength = 12;
    public const int MaxTroopNameLength = 12;
    public const int MaxRedemptionCodeLength = 8;

    public const int KeyboardButtonPressCooldown = 80;
    public const float KeyboardButtonBumpAmount = 0.2f;

    public const string NullViewText = "CurrentComputerView is null.\n\nPlease refer to the Troubleshooting section in the README at: github.com/DecalFree/ComputerInterface";

    public const string APIEndpoint = "https://api.decalfree.com";

    // https://tianjo.cc/goldentrophy/ComputerInterface
    public const bool UsingTianjo = false;
}
