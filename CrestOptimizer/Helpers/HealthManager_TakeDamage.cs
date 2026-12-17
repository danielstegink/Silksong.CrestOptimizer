using CrestOptimizer.Settings;
using GlobalSettings;
using HarmonyLib;
using UnityEngine;
using DanielSteginkUtils.Utilities;

namespace CrestOptimizer.Helpers
{
    [HarmonyPatch(typeof(HealthManager), "TakeDamage")]
    public static class HealthManager_TakeDamage
    {
        [HarmonyPrefix]
        public static void Prefix(HealthManager __instance, ref HitInstance hitInstance)
        {
            if (Gameplay.CursedCrest.IsEquipped &&
                (PlayerData.instance.health + PlayerData.instance.healthBlue) <= 2)
            {
                int bonusDamage = Calculations.GetBonusInt(hitInstance.DamageDealt, ConfigSettings.fotfMultiplier.Value - 1);
                hitInstance.DamageDealt += bonusDamage;
            }

            if (Gameplay.CloaklessCrest.IsEquipped)
            {
                int bonusDamage = Calculations.GetBonusInt(hitInstance.DamageDealt, ConfigSettings.punchBonus.Value - 1);
                hitInstance.DamageDealt += bonusDamage;
            }

            if (hitInstance.Source.name.Equals("enemy damager"))
            {
                Transform transform = hitInstance.Source.transform;
                transform = transform.parent;
                if (transform != null &&
                    transform.gameObject.name.Equals("Slash Tear Heavy"))
                {
                    int bonusDamage = Calculations.GetBonusInt(hitInstance.DamageDealt, ConfigSettings.rendChargeBonus.Value - 1);
                    hitInstance.DamageDealt += bonusDamage;
                }
            }
        }

        [HarmonyPostfix]
        public static void Postfix(HealthManager __instance, ref HitInstance hitInstance)
        {
            if (HeroController.instance.IsArchitectCrestEquipped() &&
                hitInstance.DamageDealt > 0)
            {
                int shards = 0;
                int probability = ConfigSettings.scavengerChance.Value;
                while (probability > 100)
                {
                    shards++;
                    probability -= 100;
                }

                int random = UnityEngine.Random.Range(1, 101);
                if (random <= probability)
                {
                    shards++;
                }

                FlingUtils.Config config = new FlingUtils.Config()
                {
                    Prefab = Gameplay.ShellShardPrefab,
                    AmountMin = shards,
                    AmountMax = shards,
                    SpeedMin = 15,
                    SpeedMax = 30,
                    AngleMin = 80,
                    AngleMax = 100
                };
                FlingUtils.SpawnAndFlingShellShards(config, __instance.transform, Vector3.zero);
            }

            if (Gameplay.WarriorCrest.IsEquipped &&
                ConfigSettings.extendFuryTime.Value &&
                HeroController.instance.WarriorState.IsInRageMode)
            {
                // Dealing damage extends the time by the same amount as if damage was taken
                // But only up to the default maximum time
                float timeLeft = HeroController.instance.warriorState.RageEffectTimeLeft;
                timeLeft += Gameplay.WarriorRageDamagedRemoveTime;
                HeroController.instance.warriorState.RageEffectTimeLeft = System.Math.Min(timeLeft, Gameplay.WarriorRageDuration);

                timeLeft = HeroController.instance.warriorState.RageHealTimeLeft;
                timeLeft += Gameplay.WarriorRageDamagedRemoveTime;
                HeroController.instance.warriorState.RageHealTimeLeft = System.Math.Min(timeLeft, Gameplay.WarriorRageDuration + Gameplay.WarriorRageGraceTime);
            }
        }
    }
}