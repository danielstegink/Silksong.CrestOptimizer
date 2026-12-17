using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;

namespace CrestOptimizer.Helpers.HeroController_Other
{
    [HarmonyPatch(typeof(HeroController), "SilkGain", new System.Type[] { typeof(HitInstance) })]
    public static class HeroController_SilkGain
    {
        [HarmonyPrefix]
        public static void Prefix(HeroController __instance, ref HitInstance hitInstance)
        {
            if (Gameplay.SpellCrest.IsEquipped)
            {
                PlayerData.instance.silk += System.Math.Max(0, ConfigSettings.shamanSilkOnHit.Value - 1);
            }
        }
    }
}