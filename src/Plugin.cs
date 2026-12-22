using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace GKInstantCremation
{
    /// <summary>Bodies in the Wall Crematorium and on the pyre burn right away instead of taking 20 seconds.</summary>
    [BepInPlugin("gkinstantcremation.burn", "GK Instant Cremation", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource Log;
        public static ConfigEntry<bool> CfgEnabled;

        /// <summary>The game's timed steps: the crematorium's burn, the pyre's burn, and the burnt pyre clearing away.</summary>
        public static readonly HashSet<string> Burns = new HashSet<string>(StringComparer.Ordinal)
        {
            "crematorium_corp_burning", "corp_burning", "pyre_burnt_remove",
        };

        void Awake()
        {
            Log = Logger;
            CfgEnabled = Config.Bind("General", "Enabled", true, "Bodies burn instantly in the crematorium and on the pyre.");
            new Harmony("gkinstantcremation.burn").PatchAll();
            Log.LogInfo("GK Instant Cremation 0.1.0 loaded.");
        }
    }

    /// <summary>
    /// Fills the burn's progress and lets the game's next half-second tick finish it the normal way: same drops, fuel and
    /// body count. The clock itself isn't moved: several ticks at once could finish the same burn twice.
    /// </summary>
    [HarmonyPatch(typeof(CraftComponent), "ReallyUpdateComponent")]
    static class BurnNow
    {
        static void Prefix(CraftComponent __instance, ref float delta_time)
        {
            if (!__instance.is_crafting || !Plugin.CfgEnabled.Value) return;
            var craft = __instance.current_craft;
            if (craft == null || !craft.is_auto || craft.id == null || !Plugin.Burns.Contains(craft.id)) return;
            var wgo = __instance.wgo;
            if (wgo == null) return;
            // after a lag spike the game runs several ticks in a row: keep it to one
            delta_time = Math.Min(delta_time, 0.4f);
            wgo.auto_craft_time_spent = Math.Min(wgo.auto_craft_time_spent, 0.5f);
            if (wgo.progress >= 1f) return;
            wgo.progress = 1f;
            Plugin.Log.LogInfo("Finishing " + craft.id + ".");
        }
    }
}
