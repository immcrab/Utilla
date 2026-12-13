// utilla fixed new version (imcrab)
using GorillaGameModes;
using GorillaNetworking;
using HarmonyLib;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch(typeof(GorillaNetworkJoinTrigger))]
    internal class DesiredGameModePatches
    {
        [HarmonyPatch(nameof(GorillaNetworkJoinTrigger.GetDesiredGameType)), HarmonyPrefix]
        public static bool DesiredGameTypePatch(GorillaNetworkJoinTrigger __instance, ref string __result)
        {
            if (__instance is GorillaNetworkRankedJoinTrigger || __instance.zone == GTZone.ranked)
            {
                __result = nameof(GameModeType.InfectionCompetitive);
                return false;
            }

            string currentMode = GorillaComputer.instance.currentGameMode.Value;
            if (EnumData<GameModeType>.Shared.NameToEnum.ContainsKey(currentMode)) return true;

            __result = currentMode;

            if (GameModeUtils.GetGamemodeFromId(currentMode)?.BaseGamemode is GameModeType baseGamemode)
            {
                GameModeType verifiedMode = GameMode.GameModeZoneMapping.VerifyModeForZone(
                    __instance.zone, baseGamemode, NetworkSystem.Instance.SessionIsPrivate);

                if (verifiedMode != baseGamemode) __result = verifiedMode.ToString();
            }

            return false;
        }

        [HarmonyPatch(nameof(GorillaNetworkJoinTrigger.GetDesiredGameTypeLocalized)), HarmonyPrefix]
        public static bool DesiredLocalizedGameTypePatch(GorillaNetworkJoinTrigger __instance, ref string __result) =>
            DesiredGameTypePatch(__instance, ref __result);
    }
}
