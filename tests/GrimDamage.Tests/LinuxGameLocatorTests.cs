using System;
using System.IO;
using GrimDamage.Platform;
using Xunit;

namespace GrimDamage.Tests;

public class LinuxGameLocatorTests
{
    [Fact]
    public void FindGame_FindsValidInstallationFromManualPath()
    {
        var root = CreateFakeGameInstallation();

        try
        {
            var locator = new LinuxGameLocator();

            var result = locator.FindGame(root);

            Assert.NotNull(result);
            Assert.Equal(
                Path.GetFullPath(root),
                result.InstallPath);

            Assert.True(File.Exists(result.DatabasePath));
            Assert.Equal("Manual selection", result.Source);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void FindGame_RejectsDirectoryWithoutDatabase()
    {
        var root = Path.Combine(
            Path.GetTempPath(),
            "grim-damage-test-" + Guid.NewGuid());

        Directory.CreateDirectory(root);

        try
        {
            var locator = new LinuxGameLocator();

            var result = locator.FindGame(root);

            Assert.Null(result);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public void FindGame_ReturnsNullForMissingPath()
    {
        var root = Path.Combine(
            Path.GetTempPath(),
            "grim-damage-missing-" + Guid.NewGuid());

        var locator = new LinuxGameLocator();

        var result = locator.FindGame(root);

        Assert.Null(result);
    }

    private static string CreateFakeGameInstallation()
    {
        var root = Path.Combine(
            Path.GetTempPath(),
            "grim-damage-test-" + Guid.NewGuid());

        var database = Path.Combine(
            root,
            "database");

        Directory.CreateDirectory(database);

        File.WriteAllText(
            Path.Combine(database, "database.arz"),
            "test database");

        return root;
    }
}
