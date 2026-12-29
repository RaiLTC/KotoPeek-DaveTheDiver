# KotoPeek - Dave the Diver

Play Dave the Diver in Japanese and look up words right in the game. Hold a key over a word to see its reading, pitch accent, frequency, meaning and the explanations of your own dictionaries.

- Works with [言ノ果テ](https://github.com/friedrich-de/kotonohate) and other dictionaries for [Yomitan](https://yomitan.wiki/dictionaries/)
- Colors words by how well you know them, and lets you rate them, with [Jiten](https://jiten.moe) or [JPDB](https://jpdb.io)
- Reads words and whole lines aloud with [VOICEVOX](https://voicevox.hiroshiba.jp), with a voice for each character if you like. **This only works while VOICEVOX is installed and open**
- Looks like the game, with the themes Blue Hole, Jungle and Normal
- Can hide the game's furigana

All of these are optional, and it works without an account.

## Install

You need the Steam version of the game on Windows.

1. Download [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) for Windows x64 (`BepInEx_win_x64_5…zip`) and extract it into the game's folder, next to `DaveTheDiver.exe`. In Steam: right-click the game → Manage → Browse local files. The BepInEx 6 pack for IL2CPP on Nexus Mods does not work with the current version of the game.
2. Start the game once and close it again.
3. Download KotoPeek from [Releases](https://github.com/RaiLTC/KotoPeek-DaveTheDiver/releases) and extract it into `BepInEx/plugins`. There is now a folder `BepInEx/plugins/KotoPeek`.
4. Put the zips of your dictionaries into `BepInEx/plugins/KotoPeek/dictionaries`, without extracting them. Any dictionary for Yomitan works. Without one, pick Jiten or JPDB in the settings (F8) instead. The first start with a new dictionary takes a little longer.
5. Start the game and set its language to Japanese.
6. To hear words and lines, install [VOICEVOX](https://voicevox.hiroshiba.jp), a free program, and keep it open while you play.

To update, extract the new version over the old one. Your settings and dictionaries stay. To remove KotoPeek, delete its folder.

## Use

| Do this | To |
| --- | --- |
| Hold Left Alt over a word | Look it up |
| Click or right-click outside the window, or press Escape | Close it |
| Hold Left Alt, click and drag over text | Hear it, if VOICEVOX is installed and open |
| Click ♂ / ♀ | Switch between a male and a female voice |
| Press F8 | Open the settings |

The game stands still while a window is open. The key can be changed in the settings to any key you like. The F8 button in the pop-up opens the settings too.

For word colors and ratings, pick Jiten or JPDB in the settings, copy your API key from their website and press "Paste key".

To use your own word colors, pick "Custom" under Word colours in the settings, click a field and type a color like #4b8dff. Mature and mastered words keep the game's own color unless you give them one. To remove it again, click the field and press Enter. You can also copy a Jiten Reader theme code (`jtr:1…`), the CSS of your Jiten or JPDB reader, or three colors for new, learning and due words (`#6cb6ff #7fe08f #ff7ba8`), and press "Import colours" there.

## Good to know

- `#2572` in the window means the word is the 2572nd most common one on the website you picked.
- A rating is a real review on your account. With Jiten, you can undo it.
- **What is sent:** without a website, nothing you read leaves your computer. With Jiten or JPDB, Japanese text on the screen is sent there to find its words. VOICEVOX runs on your own computer. Dictionaries only look for updates when you press the button.
- Your API key is encrypted by Windows in `config.json`. Only your Windows account can read it, but other programs you run can too. The mod only sends it to the website it belongs to. Other mods built on KotoPeek may be changed, so only give your key to ones you trust.
- If you share videos with these voices, VOICEVOX asks you to name them, such as "VOICEVOX:四国めたん".
- Text that is part of a picture can't be looked up.

## Build

You need the [.NET SDK](https://dotnet.microsoft.com/download) 9.0.200 or newer, and the game with BepInEx.

```
git clone --recurse-submodules https://github.com/RaiLTC/KotoPeek-DaveTheDiver
cd KotoPeek-DaveTheDiver
dotnet build -c Release
```

If your game is in another folder, make a file `Local.props` next to this readme:

```xml
<Project>
  <PropertyGroup>
    <GameFolder>D:\SteamLibrary\steamapps\common\Dave the Diver</GameFolder>
  </PropertyGroup>
</Project>
```

Everything that isn't about Dave the Diver is in [KotoPeek](https://github.com/RaiLTC/KotoPeek). To use it for another game, see [Add your own game](https://github.com/RaiLTC/KotoPeek/blob/main/docs/adding-a-game.md).

## Licence and credits

[Apache 2.0](LICENSE): use it, change it and share it. Keep the [notice](NOTICE), and credit RaiLTC where people can see it, preferably on a credits page. Link to where you got it: this page or the mod's page.

- 言ノ果テ by friedrich-de, CC BY-NC-SA 4.0. It is not included, get it from [its page](https://github.com/friedrich-de/kotonohate).
- [VOICEVOX](https://voicevox.hiroshiba.jp) and its characters
- [Noto Sans JP, SkiaSharp, Concentus and System.Text.Json](https://github.com/RaiLTC/KotoPeek/blob/main/THIRD-PARTY-LICENSES.md)

This is a fan project. It has nothing to do with MINTROCKET or NEXON.
