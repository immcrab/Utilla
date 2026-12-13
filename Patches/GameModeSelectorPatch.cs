// utilla fixed new version (imcrab)
using System;
using HarmonyLib;
using Utilla.Behaviours;

namespace Utilla.Patches
{
    [HarmonyPatch(typeof(GameModeSelectorButtonLayout))]
    internal class GameModeSelectorPatch
    {
        [HarmonyPatch(nameof(GameModeSelectorButtonLayout.OnEnable)), HarmonyPrefix]
        public static bool OnEnablePatch(GameModeSelectorButtonLayout __instance)
        {
            if (__instance.superToggleButton != null)
                __instance.superToggleButton.onPressed += __instance._OnPressedSuperToggleButton;

            __instance.SetupButtons();

            if (__instance.TryGetComponent(out UtillaGamemodeSelector selector))
            {
                selector.CheckGameMode();
                selector.ShowPage();
            }
            else
            {
                __instance.gameObject.AddComponent<UtillaGamemodeSelector>();
            }

            return false;
        }

        [HarmonyPatch(nameof(GameModeSelectorButtonLayout.SetupButtons)), HarmonyPrefix]
        public static void SetupButtonsPrefix(GameModeSelectorButtonLayout __instance)
        {
            NetworkSystem.Instance.OnJoinedRoomEvent -= new Action(__instance.SetupButtons);
        }

        [HarmonyPatch(nameof(GameModeSelectorButtonLayout.SetupButtons)), HarmonyPostfix]
        public static void SetupButtonsPostfix(GameModeSelectorButtonLayout __instance)
        {
            if (__instance.TryGetComponent(out UtillaGamemodeSelector selector)) selector.OnSelectorSetup();
        }
    }
}
