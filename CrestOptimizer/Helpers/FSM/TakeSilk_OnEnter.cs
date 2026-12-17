using CrestOptimizer.Helpers.Support;
using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrestOptimizer.Helpers.FSM
{
    [HarmonyPatch(typeof(TakeSilk), "OnEnter")]
    public static class TakeSilk_OnEnter
    {
        [HarmonyPrefix]
        public static void Prefix(TakeSilk __instance, out int __state)
        {
            __state = __instance.amount.Value;

            if (IsBindCheck(__instance))
            {
                // If Focus Bind is enabled, reduce the amount of Silk used using Focus
                if (SupportLibrary.IsHunterCrestEquipped() &&
                    ConfigSettings.focusBind.Value)
                {
                    // First, get the max amount of Silk we can spend
                    int focus = HeroController.instance.HunterUpgState.CurrentMeterHits;
                    int silkValue = SupportLibrary.GetSilkValue(focus, out int remainder);

                    // If the amount is greater than the cost of Silk, calculate the minimum amount of Focus we need to spend
                    int silkCost = __instance.amount.Value;
                    if (silkCost < silkValue)
                    {
                        int focusCost = SupportLibrary.GetFocusValue(silkCost);
                        remainder = focus - focusCost;
                        silkValue = silkCost;
                    }

                    // Reduce the Silk cost and adjust the Focus account
                    __instance.amount.Value -= silkValue;
                    HeroController.instance.hunterUpgState.CurrentMeterHits = remainder;
                }
            }
        }

        /// <summary>
        /// When modifying values in an FSM, always reset after the fact
        /// </summary>
        /// <param name="__instance"></param>
        /// <param name="__state"></param>
        [HarmonyPostfix]
        public static void Postfix(TakeSilk __instance, int __state)
        {
            // Reset Silk cost after we're done
            __instance.amount.Value = __state;
        }

        /// <summary>
        /// Determines if this TakeSilk action is part of the Bind FSM
        /// </summary>
        /// <param name="__instance"></param>
        /// <returns></returns>
        private static bool IsBindCheck(TakeSilk __instance)
        {
            // Quick Craft Start and Bind Start both use TakeSilk as part of the Bind process
            return (__instance.State.Name.Equals("Quick Craft Start") ||
                        __instance.State.Name.Equals("Bind Start")) &&
                    __instance.Fsm.Name.Equals("Bind");
        }
    }
}