// utilla fixed new version (imcrab)
using HarmonyLib;
using Utilla.Models;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch(typeof(GorillaScoreBoard), nameof(GorillaScoreBoard.RoomType)), HarmonyPriority(Priority.VeryHigh)]
    internal class ScoreBoardRoomNamePatch
    {
        public static bool Prefix(ref string __result)
        {
            if (GameModeUtils.CurrentGamemode is not Gamemode gamemode) return true;

            __result = gamemode.DisplayName.ToUpper();
            return false;
        }
    }
}
