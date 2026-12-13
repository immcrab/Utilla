// utilla fixed new version (imcrab)
using System;
using GorillaGameModes;
using HarmonyLib;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch(typeof(GameModeString), nameof(GameModeString.DoesPropertyStringContainGameMode))]
    internal class PropertyStringContainsModePatch
    {
        public static bool Prefix(string propertyString, string gameMode, ref bool __result)
        {
            ReadOnlySpan<char> gameType = GameModeString.GameTypeFromPropertyString(propertyString);
            if (gameType.IsEmpty) return true;

            string modeName = GameModeUtils.GetGamemodeFromId(gameType)?.GameModeName;
            __result = modeName != null && modeName == gameMode;
            return false;
        }
    }
}
