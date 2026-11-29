
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace GrimDamage.Platform;

public sealed class LinuxGameLocator
{
    private const string GameFolderName = "Grim Dawn";
    private const string DatabaseRelativePath = "database/database.arz";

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

    private static IEnumerable<(string Path, string Source)> GetCandidates()
    {
        var seen = new HashSet<string>(PathComparer);

        var home = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        var steamRoots = new[]
        {
            Path.Combine(home, ".local/share/Steam"),
            Path.Combine(home, ".steam/steam"),
            Path.Combine(home,
                ".var/app/com.valvesoftware.Steam/.local/share/Steam")
        };

        foreach (var root in steamRoots)
        {
            if (!Directory.Exists(root))
                continue;

            foreach (var candidate in Add(
                Path.Combine(root, "steamapps/common", GameFolderName),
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
                    Path.Combine(library, "steamapps/common", GameFolderName),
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
        var content = File.ReadAllText(filename);

        // Extract quoted strings while respecting escaped characters.
        var tokens = Regex.Matches(
            content,
            @"""((?:\\.|[^""\\])*)""|\{|\}");

        var stack = new Stack<Dictionary<string, string>>();
        Dictionary<string, string>? current = null;
        string? pendingKey = null;

        foreach (Match token in tokens)
        {
            var value = token.Value;

            if (value == "{")
            {
                stack.Push(current ?? new Dictionary<string, string>());
                current = new Dictionary<string, string>();
                pendingKey = null;
                continue;
            }

            if (value == "}")
            {
                if (stack.Count > 0)
                {
                    var completed = current;
                    current = stack.Pop();

                    if (completed is not null &&
                        completed.TryGetValue("path", out var path) &&
                        Directory.Exists(path))
                    {
                        yield return path;
                    }
                }

                pendingKey = null;
                continue;
            }

            var decoded = Regex.Unescape(
                value.Substring(1, value.Length - 2));

            if (pendingKey is null)
            {
                pendingKey = decoded;
            }
            else
            {
                current ??= new Dictionary<string, string>();
                current[pendingKey] = decoded;
                pendingKey = null;
            }
        }
    }
}

