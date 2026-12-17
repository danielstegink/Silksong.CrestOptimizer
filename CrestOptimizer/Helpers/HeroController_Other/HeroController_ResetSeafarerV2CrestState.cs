using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;

namespace CrestOptimizer.Helpers.HeroController_Other
{
    [HarmonyPatch(typeof(HeroController), "ResetSeafarerV2CrestState")]
    public static class HeroController_ResetSeafarerV2CrestState
    {
        [HarmonyPrefix]
        public static void Prefix(HeroController __instance, out int __state)
        {
            __state = __instance.SeafarerV2State.PipsLeft;
        }

        [HarmonyPostfix]
        public static void Postfix(HeroController __instance, int __state)
        {
            // This gets called at game start, so need to perform a null check
            bool? keepSeaChargesCheck = ConfigSettings.keepSeaCharges?.Value;
            if (keepSeaChargesCheck ?? false &&
                Gameplay.SeafarerV2Crest.IsEquipped)
            {
                HeroController.SeafarerV2CrestStateInfo stateInfo = __instance.SeafarerV2State;
                stateInfo.PipsLeft = __state;
                __instance.SeafarerV2State = stateInfo;
            }
        }
    }
}