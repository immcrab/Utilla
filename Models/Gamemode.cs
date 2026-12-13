// utilla fixed new version (imcrab)
using System;
using GorillaGameModes;
using Utilla.Utils;

namespace Utilla.Models
{
    public class Gamemode
    {
        public string DisplayName { get; }

        public string ID { get; }

        public GameModeType? BaseGamemode { get; }

        public Type GameManager { get; }

        /// <summary>Name of the base gamemode, or the ID when there is none.</summary>
        public string GameModeName { get; }

        internal Gamemode(GameModeType gameModeType)
        {
            BaseGamemode = gameModeType;
            ID = GameModeName = gameModeType.ToString();
            DisplayName = GameModeUtils.GetGameModeName(gameModeType);
        }

        public Gamemode(string id, string displayName, GameModeType? game_mode_type = null)
        {
            string baseName = game_mode_type?.ToString();

            BaseGamemode = game_mode_type;
            ID = baseName == null || id.Contains(baseName) ? id : id + baseName;
            GameModeName = baseName ?? ID;
            DisplayName = displayName;
        }

        public Gamemode(string id, string displayName, Type gameManager)
        {
            ID = GameModeName = id;
            DisplayName = displayName;
            GameManager = gameManager;
        }
    }
}
