using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GrimDamage.Platform;

public sealed class LinuxGameLocator
{
    private const string GameFolderName = "Grim Dawn";

    private const string DatabaseRelativePath =
        "database/database.arz";

    public GameInstallation? FindGame(string? hint = null)
    {
        // If the user explicitly selected a directory,
        // validate only that directory.
        if (!string.IsNullOrWhiteSpace(hint))
        {
            var manualPath = Path.GetFullPath(hint);

            var database = Path.Combine(
                manualPath,
                DatabaseRelativePath);

            if (!File.Exists(database))
                return null;

            return new GameInstallation(
                manualPath,
                database,
                "Manual selection");
        }

        // No manual path supplied: search automatically.
        foreach (var candidate in GetCandidates(null))
        {
            var database = Path.Combine(
                candidate.Path,
                DatabaseRelativePath);

            if (File.Exists(database))
            {
                return new GameInstallation(
                    candidate.Path,
                    database,
                    candidate.Source);
            }
        }

        return null;
    }

    private IEnumerable<(string Path, string Source)> GetCandidates(
        string? hint)
    {
        var seen = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(hint))
        {
            foreach (var candidate in Add(
                         hint,
                         "Manual selection",
                         seen))
                yield return candidate;
        }

        var home = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        var steamRoots = new[]
        {
            Path.Combine(home, ".local/share/Steam"),
            Path.Combine(home, ".steam/steam"),
            Path.Combine(home, ".var/app/com.valvesoftware.Steam/.local/share/Steam")
        };

        foreach (var root in steamRoots)
        {
            if (!Directory.Exists(root))
                continue;

            foreach (var candidate in Add(
                         Path.Combine(
                             root,
                             "steamapps/common",
                             GameFolderName),
                         "Steam",
                         seen))
                yield return candidate;

            var libraryFile = Path.Combine(
                root,
                "steamapps/libraryfolders.vdf");

            if (!File.Exists(libraryFile))
                continue;

            foreach (var library in ReadLibraryFolders(libraryFile))
            {
                foreach (var candidate in Add(
                             Path.Combine(
                                 library,
                                 "steamapps/common",
                                 GameFolderName),
                             "Steam library",
                             seen))
                    yield return candidate;
            }
        }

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

    private static IEnumerable<string> ReadLibraryFolders(
        string filename)
    {
        // Steam libraryfolders.vdf is Valve KeyValues text.
        // This initial implementation extracts quoted path entries.
        foreach (var line in File.ReadLines(filename))
        {
            var trimmed = line.Trim();

            if (!trimmed.StartsWith("\"path\"", StringComparison.OrdinalIgnoreCase))
                continue;

            var parts = trimmed.Split('"');

            if (parts.Length < 4)
                continue;

            var path = parts[3].Replace("\\\\", "/");

            if (Directory.Exists(path))
                yield return path;
        }
    }
}

