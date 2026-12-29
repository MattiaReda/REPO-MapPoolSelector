using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using HarmonyLib;
using MenuLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using UnityEngine;

namespace MapPoolSelector;

[BepInPlugin(Id, "Map Pool Selector", "0.1.4")]
[BepInDependency("nickklmao.menulib", "2.7.0")]
public sealed class Plugin : BaseUnityPlugin
{
    const string Id = "mattiareda.repo.mappoolselector";
    internal static Plugin Instance;
    internal static Pool Selection;
    static ConfigEntry<string> stored;
    static bool matched;

    void Awake()
    {
        Instance = this;
        stored = Config.Bind("Pool", "Excluded", "", "Excluded level IDs, individually encoded as UTF-8 Base64.");
        Selection = new Pool(stored.Value);
        var harmony = new Harmony(Id);
        harmony.Patch(AccessTools.Method(typeof(RunManager), "SetRunLevel"),
            transpiler: new HarmonyMethod(typeof(Plugin), nameof(Inject)));
        if (!matched) { Logger.LogError("Unknown SetRunLevel layout. Selector disabled."); return; }
        harmony.Patch(AccessTools.Method(typeof(MenuPageSaves), "Start"),
            postfix: new HarmonyMethod(typeof(Plugin), nameof(SavesButton)));
        MenuAPI.AddElementToLobbyMenu(parent => Panel.Attach(parent, 165, 60, lobby: true));
        MenuAPI.AddElementToEscapeMenu(parent => Panel.Attach(parent, 234, 65));
        Logger.LogInfo("Map pool filter and menus ready.");
    }

    void Start()
    {
        if (Chainloader.PluginInfos.ContainsKey("MapSelector"))
            Logger.LogWarning("Almo Map Selector can override this pool. Set it to Random or disable it.");
    }

    static void SavesButton(MenuPageSaves __instance) => Panel.Attach(__instance.transform, 528, 318, true);

    // Keep the original catalogue intact. Only intercept the first temporary FindAll result.
    static IEnumerable<CodeInstruction> Inject(IEnumerable<CodeInstruction> instructions)
    {
        var code = instructions.ToList();
        var find = AccessTools.Method(typeof(List<Level>), "FindAll");
        var first = code.FindIndex(i => i.Calls(find));
        matched = first > 0 && first + 1 < code.Count && code[first+1].opcode == OpCodes.Stloc_0
            && code.Take(first).Any(i => i.LoadsField(AccessTools.Field(typeof(RunManager), "levels")))
            && code.Skip(first+1).Any(i => i.Calls(find))
            && code.Skip(first+1).Any(i => i.LoadsField(AccessTools.Field(typeof(RunManager), "previousRunLevel")));
        if (matched) code.Insert(first+1, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(Plugin), nameof(Filter))));
        return code;
    }

    internal static void Save()
    {
        try { stored.Value = Selection.Encode(); }
        catch (Exception ex) { Instance.Logger.LogError(ex); }
    }

    internal static void Reconcile(List<string> ids)
    {
        if (!Selection.RestoreIfEmpty(ids)) return;
        Save();
        Instance.Logger.LogWarning("No selected map available. Restored all available maps.");
    }

    static List<Level> Filter(List<Level> candidates)
    {
        try
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer() || candidates.Count == 0) return candidates;
            var ids = candidates.Select(l => l.name).Where(n => !string.IsNullOrEmpty(n)).ToList();
            Reconcile(ids);
            if (ids.All(Selection.Includes)) return candidates;
            var allowed = candidates.FindAll(l => Selection.Includes(l.name));
            return allowed.Count > 0 ? allowed : candidates;
        }
        catch (Exception ex) { Instance.Logger.LogError(ex); return candidates; }
    }
}
