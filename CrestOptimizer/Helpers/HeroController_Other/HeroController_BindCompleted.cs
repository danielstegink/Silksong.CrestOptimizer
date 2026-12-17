using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;

namespace CrestOptimizer.Helpers.HeroController_Other
{
    [HarmonyPatch(typeof(HeroController), "BindCompleted")]
    public static class HeroController_BindCompleted
    {
        [HarmonyPostfix]
        public static void Postfix(HeroController __instance)
        {
            if (Gameplay.SeafarerV2Crest.IsEquipped)
            {
                HeroController.SeafarerV2CrestStateInfo seafarerV2State = __instance.SeafarerV2State;
                seafarerV2State.PipsLeft = System.Math.Max(0, ConfigSettings.seaCharges.Value);
                __instance.SeafarerV2State = seafarerV2State;
            }
        }
    }
}