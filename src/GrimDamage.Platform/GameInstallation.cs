namespace GrimDamage.Platform;

public sealed record GameInstallation(
    string InstallPath,
    string DatabasePath,
    string Source);
