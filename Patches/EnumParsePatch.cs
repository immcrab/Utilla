// utilla fixed new version (imcrab)
using System;
using System.Collections.Generic;
using System.Reflection;
using GorillaGameModes;
using HarmonyLib;
using Utilla.Models;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch]
    internal class EnumParsePatch
    {
        public static MethodBase TargetMethod() =>
            typeof(Enum).GetMethod(nameof(Enum.Parse), [typeof(string), typeof(bool)]).MakeGenericMethod(typeof(GameModeType));

        public static bool Prefix(string value, ref object __result)
        {
            if (GameModeUtils.GetGamemodeFromId(value) is Gamemode gamemode)
                __result = gamemode.BaseGamemode ?? GameModeType.Infection;
            else
                __result = EnumData<GameModeType>.Shared.NameToEnum.GetValueOrDefault(value, GameModeType.Infection);

            return false;
        }
    }
}
