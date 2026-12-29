using BepInEx;
using KotoPeek.Unity;
using UnityEngine;

namespace KotoPeek.DaveTheDiver;

[BepInPlugin(Id, "KotoPeek for Dave the Diver", "1.0.0")]
public sealed class Plugin : UnityPlugin
{
    public const string Id = "rai.kotopeek.davethediver";

    protected override UnityAdapter CreateAdapter(GameObject parent, Action<string> log) => new DaveAdapter(parent, log);
}
