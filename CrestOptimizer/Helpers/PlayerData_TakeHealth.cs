using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;

namespace CrestOptimizer.Helpers
{
    [HarmonyPatch(typeof(PlayerData), "TakeHealth")]
    public static class PlayerData_TakeHealth
    {
        [HarmonyPostfix]
        public static void Postfix(PlayerData __instance, int amount)
        {
            if (ConfigSettings.damageSilkOrbs.Value > 0 &&
                Gameplay.ReaperCrest.IsEquipped &&
                amount > 0)
            {
                FlingUtils.Config config = default(FlingUtils.Config);
                config.Prefab = Gameplay.ReaperBundlePrefab;
                config.AmountMin = ConfigSettings.damageSilkOrbs.Value;
                config.AmountMax = ConfigSettings.damageSilkOrbs.Value;
                config.SpeedMin = 25f;
                config.SpeedMax = 50f;
                config.AngleMin = 0f;
                config.AngleMax = 360f;
                FlingUtils.SpawnAndFling(config, HeroController.instance.transform, new Vector3(0, 0));
                CrestOptimizer.Instance.Log($"Damage taken. Spawning {ConfigSettings.damageSilkOrbs.Value} silk orbs");
            }
        }
    }
}