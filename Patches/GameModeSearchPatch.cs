// utilla fixed new version (imcrab)
using GorillaGameModes;
using HarmonyLib;
using Utilla.Models;
using Utilla.Tools;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch(typeof(GameMode), nameof(GameMode.FindGameModeInPropertyString))]
    internal class GameModeSearchPatch
    {
        public static bool Prefix(string gmString, ref string __result)
        {
            if (GameModeUtils.FindGamemodeInString(gmString) is Gamemode gamemode)
            {
                __result = gamemode.ID;
                return false;
            }

            Logging.Error($"Game mode could not be found in string: {gmString}");
            return true;
        }
    }
}
