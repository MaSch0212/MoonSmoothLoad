# MoonSmoothLoad

A small client mod for **Moon Sweepers** that removes most of the big stutter when you move into a new area.

## The problem

Every terrain piece that loads gets one large dust texture: up to about 1,200 layers, or 78 MB. The game fills it with zeros in memory and uploads all of that to the graphics card in a single frame, before any real dust is added. On a world with a lot of cleaned ground, that freezes the game for up to a quarter of a second.

## The fix

The mod creates the same texture directly on the graphics card, so there is no empty data to upload.

Reloading the 14 largest terrain pieces of one world (RTX 3080 Ti, i7-12700K, Direct3D 11, scene not drawn, four runs each):

| | Original | With the mod |
|---|---|---|
| Worst frame | 197–241 ms | 24–48 ms |
| Slowest single piece | 192–233 ms | 6–7 ms |

Your numbers will differ.

- It does not touch saves, dust data or networking.
- If the game code it replaces looks different, for example after an update, it changes nothing and the original code runs.
- It only helps the player who installed it. On a dedicated server without a graphics card it does nothing.

## Install

Made for Moon Sweepers **1.1.2** on Windows. You need [BepInEx 6 for Unity IL2CPP (x64)](https://builds.bepinex.dev/projects/bepinex_be), build 793 or a compatible one, in your game folder.

1. Close the game.
2. Download the zip from the [latest release](../../releases/latest) and extract it into the game folder, the one with `MoonSweepers.exe`. The mod ends up at `BepInEx/plugins/MoonSmoothLoad.dll`.
3. Start the game. `BepInEx/LogOutput.log` should contain `fast dust textures on`.

To uninstall, delete `BepInEx/plugins/MoonSmoothLoad.dll`.

You can switch the mod off with `FastDustTextures = false` in `BepInEx/config/masch0212.moonsmoothload.cfg`.

## Known limits

- Short hitches from garbage collection and from saving are separate problems and remain.
- A graphics driver reset while playing is untested. If dust looks wrong afterwards, reload the world.

## Build

```
dotnet build src/MoonSmoothLoad.csproj -c Release
```

No game files are needed. `stubs/` declares only the few Unity members the mod calls, and it is never shipped.

To release a new version, change `<Version>` in `src/MoonSmoothLoad.csproj`, then push a matching tag such as `v1.0.1`. The workflow builds it and publishes the release.

## License

[MIT](LICENSE)

---

Unofficial fan project, not affiliated with the developers of Moon Sweepers.
