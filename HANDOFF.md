
# GD Damage — Development Handoff

**Date:** November 27, 2026  
**Branch:** main  
**Latest commit:** 5d098b1 — Establish Linux Avalonia application foundation

## 1. Project Overview

GD Damage is a character save editor and DPS calculator for Grim Dawn.

The original application is a Windows Forms application targeting .NET 6.

The goal is to create a cross-platform replacement using:

- .NET 10
- C#
- Avalonia UI
- MVVM architecture
- Linux support, with Windows compatibility where practical

Original project:
https://github.com/andreyz5z/gd-damage

## 2. Development Environment

Development machine:

- Linux Mint 22.3
- .NET SDK 10.0.404
- MSBuild 18.9.15
- .NET Runtime 10.0.15
- Avalonia templates installed

The application currently builds successfully on Linux.

## 3. Repository Structure

    grim-damage/
    ├── GrimDamage.slnx
    ├── dev-install.sh
    ├── src/
    │   ├── GrimDamage.Core/
    │   │   ├── GrimDamage.Core.csproj
    │   │   └── Class1.cs
    │   ├── GrimDamage.Platform/
    │   │   ├── GrimDamage.Platform.csproj
    │   │   ├── GameInstallation.cs
    │   │   └── LinuxGameLocator.cs
    │   └── GrimDamage.Desktop/
    │       ├── GrimDamage.Desktop.csproj
    │       ├── App.axaml
    │       ├── App.axaml.cs
    │       ├── Program.cs
    │       ├── ViewLocator.cs
    │       ├── Assets/
    │       ├── Models/
    │       ├── ViewModels/
    │       └── Views/
    └── tests/
        └── GrimDamage.Tests/
            ├── GrimDamage.Tests.csproj
            └── LinuxGameLocatorTests.cs

Note: The Core and Desktop projects are still skeletal. Original application functionality has not yet been ported.

## 4. Architecture

### GrimDamage.Core

Platform-independent application logic.

Planned responsibilities:

- Character save parsing
- Character save models
- Item models
- Damage calculations
- Skill calculations
- DPS simulation
- Game data parsing
- Character editing operations

Core must not depend on Avalonia or operating-system-specific APIs.

### GrimDamage.Platform

Operating-system-specific functionality.

Currently includes:

- GameInstallation.cs
- LinuxGameLocator.cs

Future responsibilities:

- Grim Dawn installation discovery
- Linux game directory detection
- Steam library discovery
- Proton compatibility
- Windows game installation discovery
- Filesystem access
- Platform-specific save locations

### GrimDamage.Desktop

Avalonia desktop application.

Planned functionality:

- Main application window
- Character editor
- Item editor
- Damage calculator
- Skill editor
- Inventory management
- Application settings

MVVM is the intended architecture.

## 5. Game Installation Discovery

LinuxGameLocator.cs currently implements initial game installation discovery.

The original application identifies a valid installation using:

    database/database.arz

We need to validate the locator against a real Grim Dawn installation.

Potential locations include:

- Steam libraries
- Steam Proton prefixes
- Common Steam installation directories
- User-selected directories

## 6. Build and Test Status

Build command:

    dotnet build GrimDamage.slnx

Result: Successful.

Test command:

    dotnet test GrimDamage.slnx

Last verified results:

- 3 tests passed
- 0 failures
- 0 skipped

The working tree was clean after the last verification.

## 7. Important: No Grim Dawn on Development PC

The current development PC does not have Grim Dawn installed.

Testing against a real installation is therefore not currently possible.

Development will continue on another PC where Grim Dawn is installed.

This is the next major milestone.

## 8. Next Steps at Home

### Priority 1: Validate Game Detection

Run the game locator against the actual Grim Dawn installation.

Determine:

- Installation directory
- Location of database/database.arz
- Game archive locations
- Expansion and DLC data locations
- Character save directories

Determine whether the game is installed through Steam or another distribution.

Record the actual paths discovered.

### Priority 2: Inspect Game Files

Inspect the actual installation.

Areas of interest:

- database files
- ARZ database archives
- ARC resource archives
- Character save format
- Item definitions
- Skill definitions
- Damage types
- Masteries
- Devotion data

The original application already contains substantial C# functionality for parsing these formats.

Reuse and port existing parsing logic wherever practical instead of reinventing the formats.

### Priority 3: Character Save Discovery

Locate the actual character save directory.

Steam and Proton installations may store saves in different locations depending on:

- Steam Cloud configuration
- Proton prefix
- User configuration
- Installation type

Do not assume every Linux installation uses the same save path.

### Priority 4: Begin Porting Existing Functionality

Suggested implementation order:

1. Game installation discovery
2. Game database loading
3. Character save discovery
4. Character save parsing
5. Character models
6. Item database and item models
7. Character editor
8. Skill and devotion editing
9. Damage calculations
10. DPS calculator

Keep Core independent of the GUI.

## 9. Git Status and Push

Before pushing, inspect:

    git status
    git log --oneline -5

The previous commit initially included build artifacts. Those artifacts were subsequently removed from Git tracking.

The latest verification confirmed:

- No tracked build artifacts
- Clean working tree
- Successful build
- All three tests passing

The repository is two commits ahead of origin/main.

After reviewing the handoff, push using:

    git push origin main

## 10. Development Principles

- Preserve existing functionality wherever possible.
- Keep game-data parsing independent of Avalonia.
- Isolate platform-specific code.
- Write unit tests for parsing and calculation logic.
- Do not assume a particular Steam installation path.
- Support manually selecting the Grim Dawn installation directory.
- Never modify original character saves without creating appropriate backups.
- Test against real game files before declaring compatibility.
- Keep Linux a first-class development and testing platform.

## 11. Immediate Goal

Get the new Linux application communicating with a real Grim Dawn installation.

First establish that we can:

1. Find the game installation.
2. Read its database files.
3. Discover character saves.
4. Parse at least one real character.
5. Extract basic character and item information.

Once these pieces work, we will have a solid foundation for building the new cross-platform editor.

---

End of handoff.

