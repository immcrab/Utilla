// utilla fixed new version (imcrab)
using System.Collections.Generic;
using GorillaGameModes;
using HarmonyLib;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch(typeof(GorillaGameManager)), HarmonyWrapSafe]
    internal class GameModePatches
    {
        [HarmonyPatch(nameof(GorillaGameManager.GameTypeName)), HarmonyPrefix]
        public static bool GameTypeNamePatch(GorillaGameManager __instance, ref string __result)
        {
            GameModeType gameType = __instance.GameType();
            if (gameType.IsBuiltIn()) return true;

            foreach (KeyValuePair<string, int> pair in GameMode.gameModeKeyByName)
            {
                if (pair.Value == (int)gameType) __result = pair.Key;
            }

            return false;
        }
    }
}
