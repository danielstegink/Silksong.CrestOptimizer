using CrestOptimizer.Settings;
using GlobalSettings;

namespace CrestOptimizer.Helpers.Support
{
    /// <summary>
    /// Stores various methods and functions used elsewhere in the mod
    /// </summary>
    internal static class SupportLibrary
    {
        /// <summary>
        /// Calculates how much Silk a given amount of Focus is worth
        /// </summary>
        /// <param name="focus"></param>
        /// <param name="remainder"></param>
        /// <returns></returns>
        internal static int GetSilkValue(int focus, out int remainder)
        {
            int silkCost = ConfigSettings.focusBindSilkCost.Value;
            if (silkCost < 1) // Silk should cost at least 1 Focus
            {
                silkCost = 1;
            }

            int silk = focus / silkCost;
            remainder = focus % silkCost;

            return silk;
        }

        /// <summary>
        /// Calculates how much Focus a given amount of Silk is worth
        /// </summary>
        /// <param name="silk"></param>
        /// <returns></returns>
        internal static int GetFocusValue(int silk)
        {
            int silkCost = ConfigSettings.focusBindSilkCost.Value;
            if (silkCost < 1) // Silk should cost at least 1 Focus
            {
                silkCost = 1;
            }

            return silkCost * silk;
        }

        /// <summary>
        /// Checks if Hunter Crest is equipped
        /// </summary>
        /// <returns></returns>
        internal static bool IsHunterCrestEquipped()
        {
            return Gameplay.HunterCrest.IsEquipped ||
                    Gameplay.HunterCrest2.IsEquipped ||
                    Gameplay.HunterCrest3.IsEquipped;
        }
    }
}