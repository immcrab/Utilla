// utilla fixed new version (imcrab)
using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using Utilla.Behaviours;

namespace Utilla
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    internal class Plugin : BaseUnityPlugin
    {
        public static new ManualLogSource Logger;

        public Plugin()
        {
            Logger = base.Logger;

            DontDestroyOnLoad(this);
            Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, PluginInfo.GUID);

            Events.GameInitialized += OnGameInitialized;
        }

        private void OnGameInitialized(object sender, EventArgs args)
        {
            DontDestroyOnLoad(new GameObject(
                $"{PluginInfo.Name} {PluginInfo.Version}",
                typeof(UtillaNetworkController),
                typeof(GamemodeManager),
                typeof(VersionDisplay)));
        }
    }
}
