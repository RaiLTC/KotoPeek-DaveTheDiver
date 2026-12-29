using System.Reflection;
using HarmonyLib;

namespace KotoPeek.DaveTheDiver.Patches;

/// <summary>Listens to methods of the game. If an update of the game changes one, only that feature stops.</summary>
internal sealed class GamePatcher : IDisposable
{
    private readonly Harmony _harmony = new(Plugin.Id);
    private readonly Action<string> _log;

    public GamePatcher(Action<string> log) => _log = log;

    /// <summary>Runs a method before one of the game.</summary>
    /// <param name="feature">What doesn't work without it, for the log.</param>
    public void Before(string feature, string type, string method, Type patches, string patch) =>
        Patch(feature, FindMethods(type, method), type, method, new HarmonyMethod(AccessTools.Method(patches, patch)), null);

    /// <summary>Runs a method after one of the game.</summary>
    /// <param name="feature">What doesn't work without it, for the log.</param>
    /// <param name="parameters">How many parameters the game's method has, when there are others with the same name.</param>
    public void After(string feature, string type, string method, Type patches, string patch, int? parameters = null) =>
        Patch(feature, FindMethods(type, method, parameters), type, method, null, new HarmonyMethod(AccessTools.Method(patches, patch)));

    public void Dispose() => _harmony.UnpatchSelf();

    private static MethodInfo[] FindMethods(string typeName, string method, int? parameters = null)
    {
        if (AccessTools.TypeByName(typeName) is not { } type) return Array.Empty<MethodInfo>();
        return type.GetMethods(AccessTools.all)
            .Where(found => found.Name == method && found.DeclaringType == type)
            .Where(found => parameters == null || found.GetParameters().Length == parameters)
            .ToArray();
    }

    private void Patch(string feature, MethodInfo[] methods, string type, string method, HarmonyMethod? before, HarmonyMethod? after)
    {
        if (methods.Length == 0) _log($"{feature} doesn't work with this version of the game, {type}.{method} is missing");
        foreach (MethodInfo original in methods)
        {
            try
            {
                _harmony.Patch(original, before, after);
            }
            catch (Exception error)
            {
                _log($"{feature} doesn't work, {type}.{method}: {error.GetBaseException().Message}");
            }
        }
    }
}
