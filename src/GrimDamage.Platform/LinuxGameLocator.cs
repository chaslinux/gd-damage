using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GrimDamage.Platform;

public sealed class LinuxGameLocator
{
    private const string GameFolderName = "Grim Dawn";
    private const string DatabaseRelativePath = "database/database.arz";

    private readonly SteamLibraryDiscovery _steamDiscovery;

    public LinuxGameLocator()
    {
        _steamDiscovery = new SteamLibraryDiscovery();
    }

    private static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;

    public GameInstallation? FindGame(string? hint = null)
    {
        if (!string.IsNullOrWhiteSpace(hint))
        {
            var manualPath = Path.GetFullPath(hint);
            return Validate(manualPath, "Manual selection");
        }

        foreach (var candidate in GetCandidates())
        {
            var result = Validate(candidate.Path, candidate.Source);

            if (result is not null)
                return result;
        }

        return null;
    }

    private static GameInstallation? Validate(
        string path,
        string source)
    {
        var database = Path.Combine(path, DatabaseRelativePath);

        if (!File.Exists(database))
            return null;

        return new GameInstallation(path, database, source);
    }

    private IEnumerable<(string Path, string Source)> GetCandidates()
    {
        var seen = new HashSet<string>(PathComparer);

        foreach (var library in _steamDiscovery.FindLibraries())
        {
            foreach (var candidate in Add(
                Path.Combine(
                    library,
                    "steamapps/common",
                    GameFolderName),
                "Steam library",
                seen))
            {
                yield return candidate;
            }
        }

        var home = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        var commonDirectories = new[]
        {
            Path.Combine(home, "Games", GameFolderName),
            Path.Combine(home, "GOG Games", GameFolderName),
            "/opt/games/Grim Dawn",
            "/usr/local/games/Grim Dawn"
        };

        foreach (var path in commonDirectories)
        {
            foreach (var candidate in Add(
                path,
                "Common installation",
                seen))
                yield return candidate;
        }
    }

    private static IEnumerable<(string Path, string Source)> Add(
        string path,
        string source,
        HashSet<string> seen)
    {
        if (!Directory.Exists(path))
            yield break;

        var fullPath = Path.GetFullPath(path);

        if (seen.Add(fullPath))
            yield return (fullPath, source);
    }
}

