using HarmonyLib;

namespace KotoPeek.DaveTheDiver.Patches;

/// <summary>Remembers who is talking.</summary>
internal static class DialoguePatches
{
    /// <summary>The game's name for who said the last line.</summary>
    public static string Speaker { get; private set; } = "";

    public static void Apply(GamePatcher patcher) =>
        patcher.After(
            "Voices for each character",
            "DialogueManager",
            "UpdateCurrentDialogue",
            typeof(DialoguePatches),
            nameof(AfterNewLine));

    private static void AfterNewLine(object __0) =>
        Speaker = __0 == null ? "" : AccessTools.Field(__0.GetType(), "talkerType")?.GetValue(__0)?.ToString() ?? "";
}
