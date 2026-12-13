// utilla fixed new version (imcrab)
using System;
using System.Linq;
using BepInEx;
using Utilla.Models;

namespace Utilla
{
    public class PluginInfo
    {
        public const string Name = "Utilla";
        public const string Author = "imcrab";
        public const string GUID = "org.legoandmars.gorillatag.utilla";
        public const string Version = "2.0.0";

        public BaseUnityPlugin Plugin { get; set; }
        public Gamemode[] Gamemodes { get; set; }
        public Action<string> OnGamemodeJoin { get; set; }
        public Action<string> OnGamemodeLeave { get; set; }

        public override string ToString() =>
            $"{Plugin.Info.Metadata.Name} [{string.Join(", ", Gamemodes.Select(x => x.DisplayName))}]";
    }
}
