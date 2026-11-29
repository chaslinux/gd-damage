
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
            Assert.Equal(Path.GetFullPath(root), result.InstallPath);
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
        var root = CreateTemporaryDirectory();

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

    [Fact]
    public void FindGame_ManualSelectionTakesPriority()
    {
        var invalid = CreateTemporaryDirectory();

        try
        {
            var locator = new LinuxGameLocator();
            var result = locator.FindGame(invalid);

            Assert.Null(result);
        }
        finally
        {
            Directory.Delete(invalid, recursive: true);
        }
    }

    [Fact]
    public void FindGame_RejectsInstallationWithWrongDatabaseLocation()
    {
        var root = CreateTemporaryDirectory();

        try
        {
            File.WriteAllText(
                Path.Combine(root, "database.arz"),
                "test");

            var locator = new LinuxGameLocator();

            Assert.Null(locator.FindGame(root));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string CreateFakeGameInstallation()
    {
        var root = CreateTemporaryDirectory();

        var database = Path.Combine(root, "database");

        Directory.CreateDirectory(database);

        File.WriteAllText(
            Path.Combine(database, "database.arz"),
            "test database");

        return root;
    }

    private static string CreateTemporaryDirectory()
    {
        var root = Path.Combine(
            Path.GetTempPath(),
            "grim-damage-test-" + Guid.NewGuid());

        Directory.CreateDirectory(root);

        return root;
    }
}

