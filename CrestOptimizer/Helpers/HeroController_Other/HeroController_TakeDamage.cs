using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;

namespace CrestOptimizer.Helpers.HeroController_Other
{
    [HarmonyPatch(typeof(HeroController), "TakeDamage")]
    public static class HeroController_TakeDamage
    {
        [HarmonyPrefix]
        public static void Prefix(HeroController __instance)
        {
            if (ConfigSettings.critShield.Value &&
                Gameplay.WandererCrest.IsEquipped &&
                __instance.IsWandererLucky &&
                !__instance.cState.invulnerable)
            {
                float critChance = Gameplay.WandererCritChance * __instance.GetLuckModifier();
                if (UnityEngine.Random.Range(0f, 1f) <= critChance)
                {
                    //CrestOptimizer.Instance.Log($"Crit Shield triggered");
                    Gameplay.WandererCritEffect.Spawn(__instance.transform.position);

                    float invulTime = __instance.INVUL_TIME;
                    if (Gameplay.WeightedAnkletTool.IsEquipped)
                    {
                        invulTime *= Gameplay.WeightedAnkletDmgInvulnMult;
                    }
                    __instance.StartInvulnerable(invulTime);
                }
            }
        }
    }
}