# Yu-Gi-Oh! Forbidden Memories Scrambler (fmscrambler)
## **Version 0.1.9 Alpha out now!**

[![alt](https://i.imgur.com/kj0PMYNl.jpg)](https://i.imgur.com/kj0PMYN.png)

## What is this?
This is a simple tool for the Playstation One (PSX) game called "Yu-Gi-Oh! Forbidden Memories" that has some randomization functions to make the game fun, specifically (but not limited to) when racing with other people via SpeedRunsLive.

It is still a **work in progress** and getting new functionalities added. As of right now the following features are useable:
- Automatic game data extraction (from .BIN/.CUE)
- Automatic game image patching
- Randomizing Card Attributes
- Randomizing Card Guardian Stars (also allowing glitched Guardian Stars)
- Randomizing Attack and Defense values of Cards
- Randomizing Card Types
- Randomizing Card Drops
- Randomizing Duelist Decks
- Randomizing Equip Cards
- Randomizing Fusions
- "000" Glitch Fusion Cards

The following features are planned for future releases:
- "Expert" Settings (for people who know what they are doing and are fine with possible game crashes)
- In-Game Dialogue Randomization (+ Weird Google Translation mode)
- Card Name and Description Text Randomization (+ Weird Google Translation mode)
- Remove all In-Game Dialogue
- Displaying "fmscrambler" logo and the used seed on the Title Screen
- UI enhancements
- Starter Deck Randomization
- Audio and Music Randomizer

## How to build from source (Windows)
This solution targets the classic .NET Framework and builds best on Windows.

Prerequisites:
- Visual Studio 2019 or later with workloads:
  - .NET desktop development
  - Optional: ClickOnce Publishing Tools (for publish)
- .NET Framework targeting packs:
  - .NET Framework 4.5.2 (for FMLib and ScramblerUI)
  - .NET Framework 4.6.2 (for FMScrambler_Proto)
- Alternatively, JetBrains Rider on Windows with the required targeting packs installed.

Steps (Visual Studio / Rider):
1. Clone the repo: `git clone https://github.com/duke1102/fmscrambler.git`
2. Open `FM_CardScrambler.sln`.
3. Restore NuGet packages if prompted (projects use packages.config for MahApps.Metro, ControlzEx, DiscUtils, Nito.AsyncEx, etc.).
4. Select the solution configuration:
   - Debug or Release
   - Any CPU (works) or x64 (ScramblerUI also has x64 configs)
5. Build the solution.
6. Run the WPF app project `ScramblerUI` (this produces `FMScrambler.exe`).

Steps (Command line with MSBuild):
1. Open a "Developer Command Prompt for VS".
2. Navigate to the repo root.
3. Restore packages for each packages.config (VS usually handles this; for command line you can use `nuget restore FM_CardScrambler.sln`).
4. Build: `msbuild FM_CardScrambler.sln /p:Configuration=Release`

One-command automated build (Windows):
- Double-click `build.cmd` or run from a terminal: `build.cmd` (defaults to Release|AnyCPU)
- Or use PowerShell directly: `powershell -ExecutionPolicy Bypass -File .\build.ps1 -Configuration Release -Platform AnyCPU -Zip`
- Artifacts will be placed under `dist\\<Configuration>\\`.

Build outputs:
- ScramblerUI (main app): `ScramblerUI\bin\Release\FMScrambler.exe`
- FMLib (library): `FMLib\bin\Release\FMLib.dll`
- Prototype console: `FMScrambler_Proto\bin\Release\FMScrambler_Proto.exe`

Note:
- Because projects target .NET Framework 4.5.2/4.6.2, the `dotnet` CLI alone cannot build them unless you have the appropriate MSBuild and targeting packs installed on Windows.
- For end users who don’t want to build, see the Releases section below for precompiled binaries.

## Enjoying the tool? Like to support me?
I'm always happy to see people enjoying the stuff I made, gives me motivation to work on things like this.
Feel free to recommend the tool to your friends, play it, contribute here, stream it over on Twitch and so on.

If you wish to donate something to me, you can do so using the donation page: [https://ko-fi.com/dukefm](https://ko-fi.com/dukefm)

On rare occasions I also stream random stuff on Twitch. Maybe in the future I'll show some coding for the Scrambler there or other future projects I have in mind!

## Download for precompiled binaries
You can find a precompiled binary under this direct link => [Download](https://github.com/duke1102/fmscrambler/releases/download/0.1.9/fmscrambler-alpha-019.zip)

Or by clicking on the "Releases" menu point.


## Running Tests

This repository’s tests are executed via the FMTests assembly, which is a console-based test harness. It discovers MSTest-style [TestClass]/[TestMethod] tests via reflection and runs them when the FMTests executable is launched.

Run tests via IDE:
- Set the Startup Project to FMTests.
- Run (or Ctrl+F5). The console will print [PASS]/[FAIL] lines and a summary.

Run tests via PowerShell (Release):
- msbuild FM_CardScrambler.sln /p:Configuration=Release
- .\FMTests\bin\Release\FMTests.exe

Run tests via PowerShell (Debug):
- msbuild FM_CardScrambler.sln /p:Configuration=Debug
- .\FMTests\bin\Debug\FMTests.exe

Using the build script (Release):
- powershell -ExecutionPolicy Bypass -File .\build.ps1 -Configuration Release -Platform AnyCPU
- .\FMTests\bin\Release\FMTests.exe

Notes:
- Because FMTests is a self-hosted console runner (not using Visual Studio Test Adapters), generic test runners or IDE test explorers may not automatically detect these tests. Execute FMTests.exe directly to run the suite.
- The output ends with a summary like: [RESULT] Total: 27, Passed: 27, Failed: 0.
