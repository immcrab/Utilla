// utilla fixed new version (imcrab)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GorillaGameModes;
using Utilla.Behaviours;
using Utilla.Models;

namespace Utilla.Utils
{
    public static class GameModeUtils
    {
        public static Gamemode CurrentGamemode { get; internal set; }

        public static Gamemode FindGamemodeInString(string gmString)
        {
            if (string.IsNullOrEmpty(gmString)) return null;

            ReadOnlySpan<char> id = GameModeString.GameTypeFromPropertyString(gmString);
            return id.IsEmpty ? GetGamemodeFromSuffix(gmString) : GetGamemodeFromId(id);
        }

        public static Gamemode GetGamemodeFromId(string id) => GetGamemodeFromId(id.AsSpan());

        internal static Gamemode GetGamemodeFromId(ReadOnlySpan<char> id)
        {
            if (!GamemodeManager.HasInstance) return null;

            List<Gamemode> gamemodes = GamemodeManager.Instance.Gamemodes;
            for (int i = gamemodes.Count - 1; i >= 0; i--)
            {
                if (id.SequenceEqual(gamemodes[i].ID)) return gamemodes[i];
            }

            return null;
        }

        private static Gamemode GetGamemodeFromSuffix(string gmString) =>
            GetGamemode(gamemode => gmString.EndsWith(gamemode.ID, StringComparison.Ordinal));

        public static Gamemode GetGamemode(Func<Gamemode, bool> predicate) =>
            GamemodeManager.HasInstance ? GamemodeManager.Instance.Gamemodes.LastOrDefault(predicate) : null;

        public static string GetGameModeName(GameModeType gameModeType)
        {
            GorillaGameManager manager = GetGameModeInstance(gameModeType);
            string name = manager != null ? manager.GameModeName() : GameMode.GameModeZoneMapping.GetModeName(gameModeType);
            string enumName = gameModeType.GetName();

            return string.Equals(name, enumName, StringComparison.OrdinalIgnoreCase)
                ? enumName
                : CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.ToLowerInvariant());
        }

        public static GorillaGameManager GetGameModeInstance(GameModeType gameModeType)
        {
            GorillaGameManager manager = GameMode.GetGameModeInstance(gameModeType);
            return manager ? manager : null;
        }

        public static bool IsSuperGameMode(this GameModeType gameMode) =>
            gameMode is GameModeType.SuperInfect or GameModeType.SuperCasual;

        internal static bool IsBuiltIn(this GameModeType gameMode) =>
            EnumData<GameModeType>.Shared.EnumToName.ContainsKey(gameMode);
    }
}
