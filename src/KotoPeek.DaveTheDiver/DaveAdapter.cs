using KotoPeek.DaveTheDiver.Patches;
using KotoPeek.DaveTheDiver.Themes;
using KotoPeek.Hosting;
using KotoPeek.Settings;
using KotoPeek.Unity;
using TMPro;
using UnityEngine;

namespace KotoPeek.DaveTheDiver;

/// <summary>What KotoPeek has to know about Dave the Diver.</summary>
internal sealed class DaveAdapter : UnityAdapter
{
    private const string DialogueCanvas = "DialogueCanvas";
    private const string DialogueBox = "DialogueBackground";

    private readonly LoadedImages _images;
    private readonly GamePatcher _patcher;
    private readonly Characters _characters = Characters.Load();
    private bool _hasToUpdateFurigana;

    public DaveAdapter(GameObject parent, Action<string> log) : base(parent)
    {
        _images = new LoadedImages(log);
        _patcher = new GamePatcher(log);
        DaveThemes.Register(_images);
    }

    public override string DefaultTheme => DaveThemes.BlueHoleName;

    public override bool HasFurigana => true;

    public override string SupportLink => "https://buymeacoffee.com/railjksd";

    public override IReadOnlyDictionary<string, bool> CharacterVoices => _characters.HaveMaleVoice;

    public override void Start(KotoPeekMod mod)
    {
        FuriganaPatches.Apply(_patcher);
        DialoguePatches.Apply(_patcher);
        SavePatches.Apply(_patcher, mod.CharacterVoices);
    }

    public override void ApplySettings(ModSettings settings)
    {
        bool hide = !settings.Furigana;
        if (FuriganaPatches.AreHidden == hide) return;
        FuriganaPatches.AreHidden = hide;
        _hasToUpdateFurigana = true;
    }

    public override void EndFrame()
    {
        UpdateFurigana();
        base.EndFrame();
    }

    public override void Dispose()
    {
        _patcher.Dispose();
        SavePatches.Forget();
        FuriganaPatches.AreHidden = false;
        _images.Dispose();
        base.Dispose();
    }

    protected override string SpeakerOf(TMP_Text text)
    {
        return IsDialogue(text) ? _characters.NameOf(DialoguePatches.Speaker) : "";
    }

    protected override RectTransform? DialogueBoxOf(TMP_Text text)
    {
        Transform? box = text.transform.parent;
        return box && box!.name == DialogueBox && IsDialogue(text) ? (RectTransform)box : null;
    }

    private static bool IsDialogue(TMP_Text text) =>
        text.canvas && text.canvas.rootCanvas.name.StartsWith(DialogueCanvas, StringComparison.Ordinal);

    /// <summary>New texts are changed while the game makes them. This is for those that were already on screen.</summary>
    private void UpdateFurigana()
    {
        if (!_hasToUpdateFurigana || Screen.Texts.Count == 0) return;
        _hasToUpdateFurigana = false;
        foreach (TMP_Text text in ((TmpScreen)Screen).Sources) FuriganaPatches.Update(text);
    }
}
