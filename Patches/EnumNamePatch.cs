// utilla fixed new version (imcrab)
using System.Reflection;
using GorillaGameModes;
using HarmonyLib;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch]
    public class EnumNamePatch
    {
        public static MethodBase TargetMethod() =>
            typeof(EnumUtilExt).GetMethod(nameof(EnumUtilExt.GetName)).MakeGenericMethod(typeof(GameModeType));

        public static bool Prefix(GameModeType e, ref string __result)
        {
            if (e.IsBuiltIn()) return true;

            GorillaGameManager manager = GameModeUtils.GetGameModeInstance(e);
            if (manager == null) return true;

            __result = manager.GameTypeName();
            return false;
        }
    }
}
