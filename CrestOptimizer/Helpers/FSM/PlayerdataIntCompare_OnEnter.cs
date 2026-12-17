using CrestOptimizer.Helpers.Support;
using CrestOptimizer.Settings;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace CrestOptimizer.Helpers.FSM
{
    [HarmonyPatch(typeof(PlayerdataIntCompare), "OnEnter")]
    public static class PlayerdataIntCompare_OnEnter
    {
        [HarmonyPrefix]
        public static void Prefix(PlayerdataIntCompare __instance, out int __state)
        {
            // Store default cost so we can reset it after
            __state = __instance.compareTo.Value;

            // Can Bind? is the only point where we check if we have enough Silk to Bind
            if (__instance.State.Name.Equals("Can Bind?") &&
                __instance.Fsm.Name.Equals("Bind"))
            {
                // If Focus Bind is enabled, check if we have enough Focus to offset cost
                if (SupportLibrary.IsHunterCrestEquipped() &&
                    ConfigSettings.focusBind.Value)
                {
                    int focus = HeroController.instance.HunterUpgState.CurrentMeterHits;
                    int silkValue = SupportLibrary.GetSilkValue(focus, out _);
                    __instance.compareTo.Value -= silkValue;
                    __instance.compareTo.Value = System.Math.Max(0, __instance.compareTo.Value);
                }
            }
        }

        [HarmonyPostfix]
        public static void Postfix(PlayerdataIntCompare __instance, int __state)
        {
            // Reset cost after we're done
            __instance.compareTo.Value = __state;
        }
    }
}