// utilla fixed new version (imcrab)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using GorillaGameModes;
using GorillaNetworking;
using HarmonyLib;
using UnityEngine;
using Utilla.Tools;
using Utilla.Utils;

namespace Utilla.Patches
{
    [HarmonyPatch(typeof(GorillaComputer))]
    internal static class GorillaComputerPatches
    {
        public static bool AllowSettingMode { get; internal set; }

        public static string ModePreferenceKey { get; private set; }

        [HarmonyPatch(nameof(GorillaComputer.SetGameModeWithoutButton)), HarmonyPrefix, HarmonyPriority(Priority.First)]
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool SetModePatch()
        {
            if (!AllowSettingMode) return false;

            // Frame 0 is this prefix and frame 1 the patched method, so frame 2 is the caller.
            Type caller = new StackFrame(2, false).GetMethod()?.DeclaringType;
            return caller?.FullName.Contains(nameof(GameModeSelectorButtonLayout)) != true;
        }

        [HarmonyPatch(nameof(GorillaComputer.UpdateGameModeText)), HarmonyPrefix]
        public static bool UpdateModeTextPatch(GorillaComputer __instance)
        {
            LocalisationManager.TryGetKeyForCurrentLocale("CURRENT_MODE", out string currentMode, "CURRENT MODE");

            string mode;
            if (NetworkSystem.Instance != null && NetworkSystem.Instance.InRoom)
                mode = GameModeUtils.CurrentGamemode?.DisplayName.ToUpper() ?? GorillaScoreBoard.error;
            else
                LocalisationManager.TryGetKeyForCurrentLocale("NOT_IN_ROOM", out mode, "-NOT IN ROOM-");

            string text = $"{currentMode}\n{mode}";
            if (__instance.currentGameModeText.Value != text) __instance.currentGameModeText.Value = text;

            return false;
        }

        [HarmonyPatch(nameof(GorillaComputer.InitializeGameMode), new Type[0]), HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> InitializeModeTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            string lastString = null;

            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldstr)
                {
                    lastString = (string)instruction.operand;
                }
                else if (ModePreferenceKey == null
                    && instruction.operand is MethodInfo { Name: nameof(PlayerPrefs.GetString) } method
                    && method.DeclaringType == typeof(PlayerPrefs))
                {
                    ModePreferenceKey = lastString;
                }

                yield return instruction;
            }
        }

        [HarmonyPatch(nameof(GorillaComputer.InitializeGameMode), new Type[0]), HarmonyPrefix]
        internal static bool InitializeModePatch(GorillaComputer __instance)
        {
            if (__instance.didInitializeGameMode) return false;

            string gameMode = PlayerPrefs.GetString(ModePreferenceKey, nameof(GameModeType.Infection));
            Logging.Message($"Initial game mode: {gameMode}");

            GorillaComputer.sessionCount = 100;
            __instance.leftHanded = PlayerPrefs.GetInt("leftHanded", 0) == 1;
            __instance.OnModeSelectButtonPress(gameMode, __instance.leftHanded);
            GameModePages.SetSelectedGameModeShared(gameMode);
            __instance.didInitializeGameMode = true;

            return false;
        }
    }
}
