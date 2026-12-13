// utilla fixed new version (imcrab)
using System;
using GorillaGameModes;
using Utilla.Models;

namespace Utilla.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class ModdedGamemodeAttribute : Attribute
    {
        public readonly Gamemode gamemode;

        /// <summary>Supports every default modded gamemode.</summary>
        public ModdedGamemodeAttribute()
        {
        }

        /// <summary>Registers a custom gamemode that runs on top of a base gamemode.</summary>
        public ModdedGamemodeAttribute(string id, string displayName, GameModeType gameModeType = GameModeType.Infection)
        {
            gamemode = new Gamemode(id, displayName, gameModeType);
        }

        [Obsolete("Use the GameModeType overload instead.")]
        public ModdedGamemodeAttribute(string id, string displayName, BaseGamemode baseGamemode = BaseGamemode.Infection)
        {
            GameModeType? gameModeType = baseGamemode switch
            {
                BaseGamemode.Infection => GameModeType.Infection,
                BaseGamemode.Casual => GameModeType.Casual,
                BaseGamemode.Hunt => GameModeType.HuntDown,
                BaseGamemode.Paintbrawl => GameModeType.Paintbrawl,
                _ => null
            };

            gamemode = new Gamemode(id, displayName, gameModeType);
        }

        /// <summary>Registers a custom gamemode with its own <see cref="GorillaGameManager"/>.</summary>
        public ModdedGamemodeAttribute(string id, string displayName, Type gameManager)
        {
            gamemode = new Gamemode(id, displayName, gameManager);
        }
    }
}
