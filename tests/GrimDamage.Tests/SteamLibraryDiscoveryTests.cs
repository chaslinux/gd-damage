
using System;
using System.IO;
using GrimDamage.Platform;
using Xunit;

namespace GrimDamage.Tests;

public class SteamLibraryDiscoveryTests
{
    [Fact]
    public void FindLibraries_FindsSteamRoot()
    {
        var root = CreateTemporaryDirectory();

        try
        {
            Directory.CreateDirectory(
                Path.Combine(root, "steamapps"));

            var discovery = new SteamLibraryDiscovery(
                new[] { root });

            var result = discovery.FindLibraries();

            Assert.Contains(Path.GetFullPath(root), result);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void FindLibraries_FindsModernLibraryEntries()
    {
        var root = CreateTemporaryDirectory();
        var library = CreateTemporaryDirectory();

        try
        {
            var steamApps = Path.Combine(root, "steamapps");
            Directory.CreateDirectory(steamApps);

            File.WriteAllText(
                Path.Combine(steamApps, "libraryfolders.vdf"),
                $$"""
                "libraryfolders"
                {
                    "0"
                    {
                        "path" "{{root}}"
                    }
                    "1"
                    {
                        "path" "{{library}}"
                        "label" ""
                        "apps"
                        {
                        }
                    }
                }
                """);

            var discovery = new SteamLibraryDiscovery(
                new[] { root });

            var result = discovery.FindLibraries();

            Assert.Contains(Path.GetFullPath(root), result);
            Assert.Contains(Path.GetFullPath(library), result);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
            Directory.Delete(library, recursive: true);
        }
    }

    [Fact]
    public void FindLibraries_FindsLegacyLibraryEntries()
    {
        var root = CreateTemporaryDirectory();
        var library = CreateTemporaryDirectory();

        try
        {
            var steamApps = Path.Combine(root, "steamapps");
            Directory.CreateDirectory(steamApps);

            File.WriteAllText(
                Path.Combine(steamApps, "libraryfolders.vdf"),
                $$"""
                "libraryfolders"
                {
                    "0" "{{root}}"
                    "1" "{{library}}"
                }
                """);

            var discovery = new SteamLibraryDiscovery(
                new[] { root });

            var result = discovery.FindLibraries();

            Assert.Contains(Path.GetFullPath(library), result);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
            Directory.Delete(library, recursive: true);
        }
    }

    [Fact]
    public void FindLibraries_IgnoresMalformedFiles()
    {
        var root = CreateTemporaryDirectory();

        try
        {
            var steamApps = Path.Combine(root, "steamapps");
            Directory.CreateDirectory(steamApps);

            File.WriteAllText(
                Path.Combine(steamApps, "libraryfolders.vdf"),
                "this is not valid VDF");

            var discovery = new SteamLibraryDiscovery(
                new[] { root });

            var result = discovery.FindLibraries();

            Assert.Single(result);
            Assert.Equal(Path.GetFullPath(root), result[0]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            "grim-damage-test-" + Guid.NewGuid());

        Directory.CreateDirectory(path);

        return path;
    }
}

