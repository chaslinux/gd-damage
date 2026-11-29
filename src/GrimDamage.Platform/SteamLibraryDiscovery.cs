
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GrimDamage.Platform;

public sealed class SteamLibraryDiscovery
{
    private readonly IEnumerable<string> _steamRoots;

    private static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;

    public SteamLibraryDiscovery(IEnumerable<string>? steamRoots = null)
    {
        _steamRoots = steamRoots ?? GetDefaultSteamRoots();
    }

    public IReadOnlyList<string> FindLibraries()
    {
        var libraries = new HashSet<string>(PathComparer);

        foreach (var root in _steamRoots)
        {
            if (!Directory.Exists(root))
                continue;

            var fullRoot = Path.GetFullPath(root);

            // The Steam installation directory is itself
            // normally a library.
            var steamApps = Path.Combine(fullRoot, "steamapps");

            if (Directory.Exists(steamApps))
                libraries.Add(fullRoot);

            var vdf = Path.Combine(
                steamApps,
                "libraryfolders.vdf");

            if (!File.Exists(vdf))
                continue;

            try
            {
                var content = File.ReadAllText(vdf);
                var entries = Parse(content);

                var libraryFolders = FindEntry(
                    entries, "libraryfolders");

                if (libraryFolders?.Value is not List<Entry> folders)
                    continue;

                foreach (var folder in folders)
                {
                    // Steam library indexes are numeric.
                    if (!int.TryParse(folder.Key, out _))
                        continue;

                    string? path = folder.Value switch
                    {
                        string legacyPath => legacyPath,

                        List<Entry> modernEntry =>
                            FindEntry(modernEntry, "path")?.Value as string,

                        _ => null
                    };

                    if (string.IsNullOrWhiteSpace(path))
                        continue;

                    if (!Directory.Exists(path))
                        continue;

                    libraries.Add(Path.GetFullPath(path));
                }
            }
            catch (IOException)
            {
                // Ignore unreadable Steam configuration files.
            }
            catch (UnauthorizedAccessException)
            {
                // Ignore inaccessible Steam configuration files.
            }
        }

        return libraries.ToArray();
    }

    private static IEnumerable<string> GetDefaultSteamRoots()
    {
        var home = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        return new[]
        {
            Path.Combine(home, ".local/share/Steam"),
            Path.Combine(home, ".steam/steam"),
            Path.Combine(home,
                ".var/app/com.valvesoftware.Steam/.local/share/Steam")
        };
    }

    private static Entry? FindEntry(
        List<Entry> entries,
        string key)
    {
        return entries.FirstOrDefault(
            entry => string.Equals(
                entry.Key,
                key,
                StringComparison.OrdinalIgnoreCase));
    }

    private sealed record Entry(string Key, object Value);

    // Minimal Valve KeyValues parser.
    // Supports quoted strings, escaped characters,
    // nested objects and // comments.

    private static List<Entry> Parse(string content)
    {
        var tokens = Tokenize(content);
        var position = 0;

        return ParseEntries(tokens, ref position);
    }

    private static List<Entry> ParseEntries(
        List<string> tokens,
        ref int position)
    {
        var entries = new List<Entry>();

        while (position < tokens.Count)
        {
            var key = tokens[position++];

            if (key == "}")
                break;

            if (key == "{")
                continue;

            if (position >= tokens.Count)
                break;

            if (tokens[position] == "{")
            {
                position++;

                var children = ParseEntries(tokens, ref position);

                entries.Add(new Entry(key, children));
            }
            else if (tokens[position] != "}")
            {
                var value = tokens[position++];

                entries.Add(new Entry(key, value));
            }
        }

        return entries;
    }

    private static List<string> Tokenize(string content)
    {
        var tokens = new List<string>();
        var position = 0;

        while (position < content.Length)
        {
            var current = content[position];

            if (char.IsWhiteSpace(current))
            {
                position++;
                continue;
            }

            if (current == '/' &&
                position + 1 < content.Length &&
                content[position + 1] == '/')
            {
                while (position < content.Length &&
                       content[position] != '\n')
                    position++;

                continue;
            }

            if (current == '{' || current == '}')
            {
                tokens.Add(current.ToString());
                position++;
                continue;
            }

            if (current == '"')
            {
                position++;

                var value = new System.Text.StringBuilder();

                while (position < content.Length)
                {
                    current = content[position++];

                    if (current == '"')
                        break;

                    if (current == '\\' &&
                        position < content.Length)
                    {
                        var next = content[position];

                        if (next == '\\' || next == '"')
                        {
                            current = content[position++];
                        }
                        else
                        {
                            value.Append(current);
                            continue;
                        }
                    }

                    value.Append(current);
                }

                tokens.Add(value.ToString());
                continue;
            }

            var start = position;

            while (position < content.Length &&
                   !char.IsWhiteSpace(content[position]) &&
                   content[position] != '{' &&
                   content[position] != '}')
            {
                position++;
            }

            tokens.Add(content[start..position]);
        }

        return tokens;
    }
}

