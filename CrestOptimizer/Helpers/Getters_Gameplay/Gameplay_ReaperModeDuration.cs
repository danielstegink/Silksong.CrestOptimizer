using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;

namespace CrestOptimizer.Helpers.Getters_Gameplay
{
    [HarmonyPatch(typeof(Gameplay), "ReaperModeDuration", MethodType.Getter)]
    public static class Gameplay_ReaperModeDuration
    {
        [HarmonyPostfix]
        public static void Postfix(Gameplay __instance, ref float __result)
        {
            __result *= ConfigSettings.multibinderMultiplier.Value;
        }
    }
}