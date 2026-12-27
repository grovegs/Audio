# GroveGames.Audio

Music and sound effects in C# for Unity and .NET, with playlists and fades. Use it when game code should play a clip with one call and leave fading, shuffling and volume to the player.

[![Build Status](https://github.com/grovegs/Audio/actions/workflows/release.yml/badge.svg)](https://github.com/grovegs/Audio/actions/workflows/release.yml)
[![Checks](https://github.com/grovegs/Audio/actions/workflows/checks.yml/badge.svg)](https://github.com/grovegs/Audio/actions/workflows/checks.yml)
[![NuGet](https://img.shields.io/nuget/v/GroveGames.Audio)](https://www.nuget.org/packages/GroveGames.Audio)
[![Latest Release](https://img.shields.io/github/v/release/grovegs/Audio)](https://github.com/grovegs/Audio/releases/latest)

## Features

- One music track at a time, with a fade between tracks
- Playlists that play in random order and never repeat the current clip
- One-shot sound effects, each with its own volume
- Separate music and sound effect volumes; a volume of 0 mutes
- Playlist and settings assets in Unity
- A fake player for your own tests
- Works with any engine: you implement one interface for its clip type

## Requirements

| Platform | Needs                                                                               |
| -------- | ----------------------------------------------------------------------------------- |
| Unity    | Unity 6.7 or newer and [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) |
| .NET     | .NET 10, or a runtime that supports .NET Standard 2.1                               |

Audio uses [GroveGames.Tween](https://github.com/grovegs/Tween) for fades and [GroveGames.Scheduling](https://github.com/grovegs/Scheduling) to move through a playlist. Both are required. NuGet installs the libraries for you; in Unity you also add their Unity packages, as shown below.

[GroveGames.Mathematics](https://github.com/grovegs/Mathematics) is optional. In Unity, when its package is installed, playlists take their random order from your `IRandomNumberGenerator`; without it, Audio uses its own.

## Installation

### .NET

```bash
dotnet add package GroveGames.Audio
```

### Unity

1. In Window > NuGet > Manage NuGet Packages, search for `GroveGames.Audio` and install it.

2. Add these lines to `dependencies` in `Packages/manifest.json`. Unity does not fetch the first two from Git by itself.

    ```json
    "com.grovegames.scheduling": "https://github.com/grovegs/Scheduling.git?path=src/GroveGames.Scheduling.Unity/Packages/com.grovegames.scheduling",
    "com.grovegames.tween": "https://github.com/grovegs/Tween.git?path=src/GroveGames.Tween.Unity/Packages/com.grovegames.tween",
    "com.grovegames.audio": "https://github.com/grovegs/Audio.git?path=src/GroveGames.Audio.Unity/Packages/com.grovegames.audio"
    ```

3. Create a `csc.rsp` file in your `Assets/` directory with the following content to enable C# 10 features:

    ```text
    -langversion:10
    -nullable:enable
    ```

## Quick Start

This example is for Unity with [GroveGames.DependencyInjection](https://github.com/grovegs/DependencyInjection) installed. Register the player and what it needs in your root installer:

```csharp
using GroveGames.Audio.Unity;
using GroveGames.DependencyInjection;
using GroveGames.DependencyInjection.Unity;
using GroveGames.Scheduling.Unity;
using GroveGames.Tween.Unity;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Root Installer")]
public sealed class GameRootInstaller : RootInstaller
{
    public override void Install(IContainerBuilder builder)
    {
        builder.AddScheduler();
        builder.AddTweener();
        builder.AddAudio();
    }
}
```

Then take `IAudioPlayer<AudioClip>` in the constructor and play a clip:

```csharp
using GroveGames.Audio;
using UnityEngine;

public sealed class ShopController
{
    private readonly IAudioPlayer<AudioClip> _audio;

    public ShopController(IAudioPlayer<AudioClip> audio)
    {
        _audio = audio;
    }

    public void Buy(AudioClip purchaseSound)
    {
        _audio.PlaySfx(purchaseSound);
    }
}
```

## Usage

### Playing Music and Sound Effects

```csharp
player.PlayMusic(track);
player.PlayMusic(new Playlist<AudioClip>(first, second, third));
player.PlaySfx(click);
player.PlaySfx(hit, 0.6f);
player.SetMusicVolume(0.8f);
player.SetSfxVolume(0f);
```

- `PlayMusic(clip)` loops one clip. `PlayMusic(playlist)` plays the playlist's clips in random order and moves on shortly before each one ends. Playing the clip or playlist that is already playing does nothing. If a playlist reaches a missing clip, or has no clips left, the music stops.
- A change of track fades the old one out and the new one in over `MusicFadeDuration`, in unscaled time.
- The next playlist clip is timed on the scheduler's unscaled clock, so long frame hitches can start it a little late and leave a short silence, while a paused app never skips a clip.
- Muting the music stops it. Unmuting restarts the current clip from the beginning.
- Volumes are clamped to 0 to 1. A music volume of 0 stops the music and remembers it; raising the volume starts it again. A sound effect volume of 0 stops playing effects and ignores new ones.
- `PlayMusic(null)` stops the music. `PlaySfx(null)` does nothing.

### Unity

- `AddAudio()` registers `UnityAudioPlayer` as `IAudioPlayer<AudioClip>`, `UnityAudioOutput` as `IAudioOutput<AudioClip>` and the settings, and creates the audio listener. Do not add another `AudioListener` to a scene.
- With GroveGames.Mathematics 0.9.0 or newer installed, also call `AddRandomNumberGenerator()`, or register your own `IRandomNumberGenerator`. The playlist order then follows its seed. Each playlist clip takes a number from it, so give gameplay that must repeat for a seed a generator of its own.
- Create a playlist with Assets > Create > GroveGames > Audio > Playlist and pass the `UnityPlaylist` to `PlayMusic`.
- The music fade duration is in Project Settings > GroveGames > Audio. It is stored in `Assets/Settings/GroveGames/AudioSettings.asset`, a `UnityAudioSettings` that ships as a preloaded asset. A negative duration counts as zero. When the asset is missing, defaults are used with a warning.
- `UnityAudioOutput` is a prefab with one audio source for music and one for sound effects. The settings asset points at it and at the listener prefab. When a prefab is missing, the output or listener logs an error when it is first resolved and is created without the prefab, so the game still starts.
- `FakeAudioPlayer`, for your own tests, is in the editor-only `GroveGames.Audio.Unity.Testing` assembly.

### Without Dependency Injection

Create the player yourself. In Unity use `UnityAudioPlayer` and `UnityAudioOutput`; for another engine, implement `IAudioOutput<TClip>` for its clip type:

```csharp
using GroveGames.Audio;

IAudioPlayer<MyClip> player = new AudioPlayer<MyClip>(output, new AudioSettings(0.5f), scheduler, tweener, new AudioRandom());
```

`output` is your `IAudioOutput<MyClip>`, and `0.5f` is the music fade duration in seconds. `scheduler` and `tweener` are the `IScheduler` and `ITweener` from the packages under Requirements. `AudioRandom` picks the playlist order; pass it a seed to get the same order every time, or implement `IAudioRandom` to use your own generator.

> [!IMPORTANT]
> Without `AddTweener()` and `AddScheduler()`, call `Update` on the tweener and the scheduler every frame yourself. Nothing reports an error when you do not: music stays silent because its fade never moves, and a playlist never reaches its next clip. Sound effects still play.

## Agent Skills

The package ships an agent skill, `grovegames-audio`, with the rules for game code that uses it.

- **Unity:** the package's `Skills~` folder.
- **.NET:** `skills/grovegames-audio/SKILL.md` in the NuGet package.

## Development

Building needs the .NET 10 SDK.

```bash
dotnet build                        # Build all projects
dotnet format                       # Format code
dotnet test                         # Run tests
dotnet pack -c Release              # Create NuGet packages
```

- `src/GroveGames.Audio/` - Core .NET library (`net10.0`, `netstandard2.1`)
- `src/GroveGames.Audio.Unity/` - Unity package
- `tests/` - xUnit tests
- `sandbox/` - Sample applications for testing

## Contributing

Contributions are welcome. Please read the [contribution guide](https://github.com/grovegs/.github/blob/main/CONTRIBUTING.md) first.

## License

Copyright © Grove Games. GroveGames.Audio is open source under the [MIT license](LICENSE).

[![Grove Games](https://raw.githubusercontent.com/grovegs/.github/main/images/grove-games.svg)](https://grove.gs)
