using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;

namespace CrestOptimizer.Helpers.Getters_Gameplay
{
    [HarmonyPatch(typeof(Gameplay), "WarriorDamageMultiplier", MethodType.Getter)]
    public static class Gameplay_WarriorDamageMultiplier
    {
        [HarmonyPostfix]
        public static void Postfix(Gameplay __instance, ref float __result)
        {
            __result = ConfigSettings.furyDamage.Value;
        }
    }
}