using KotoPeek.Voice;

namespace KotoPeek.DaveTheDiver.Patches;

/// <summary>Tells which playthrough is played, so its characters keep their voices. The saves themselves are never touched.</summary>
internal static class SavePatches
{
    private const string Feature = "Voices for each save";
    private const string SaveSystem = "DR.Save.SaveSystem";

    private static CharacterVoices? _voices;

    public static void Apply(GamePatcher patcher, CharacterVoices voices)
    {
        _voices = voices;
        patcher.After(Feature, SaveSystem, "LoadGameDataFromSlot", typeof(SavePatches), nameof(AfterLoading));
        // The other method with this name doesn't get the type of the slot
        patcher.After(Feature, SaveSystem, "SaveGameDataInSlot", typeof(SavePatches), nameof(AfterSaving), parameters: 3);
        patcher.After(Feature, SaveSystem, "ResetDataOnNewGame", typeof(SavePatches), nameof(AfterNewGame));
    }

    public static void Forget() => _voices = null;

    private static void AfterLoading(int __0, object __1, bool __result)
    {
        if (__result) _voices?.LoadFrom(SlotName(__1, __0));
    }

    private static void AfterSaving(int __0, object __2, bool __result)
    {
        if (__result) _voices?.SaveTo(SlotName(__2, __0));
    }

    private static void AfterNewGame() => _voices?.StartNewGame();

    private static string SlotName(object type, int number) => $"{type} {number}";
}
