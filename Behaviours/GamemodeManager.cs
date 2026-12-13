// utilla fixed new version (imcrab)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Bootstrap;
using GorillaGameModes;
using GorillaNetworking;
using UnityEngine;
using Utilla.Attributes;
using Utilla.Models;
using Utilla.Patches;
using Utilla.Tools;
using Utilla.Utils;

namespace Utilla.Behaviours
{
    internal class GamemodeManager : MonoBehaviour
    {
        public static GamemodeManager Instance { get; private set; }

        public static bool HasInstance => Instance != null;

        public static TaskCompletionSource<GamemodeManager> Initialization { get; } = new();

        public readonly Dictionary<GameModeType, Gamemode> DefaultGameModesPerMode = [];
        public readonly Dictionary<GameModeType, Gamemode> ModdedGamemodesPerMode = [];

        public List<Gamemode> Gamemodes { get; private set; } = [];
        public List<Gamemode> ModdedGamemodes { get; private set; } = [];
        public List<Gamemode> CustomGameModes { get; private set; } = [];

        private List<PluginInfo> pluginInfos = [];
        private GameObject customGameModeContainer;

        public void Awake()
        {
            if (HasInstance && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;

            Events.RoomJoined += OnRoomJoin;
            Events.RoomLeft += OnRoomLeft;

            customGameModeContainer = new GameObject("Utilla Custom Game Modes");
            customGameModeContainer.transform.SetParent(GameMode.instance.transform);

            GorillaComputer.instance.currentGameMode.Value =
                PlayerPrefs.GetString(GorillaComputerPatches.ModePreferenceKey, nameof(GameModeType.Infection));

            foreach (GameModeType mode in EnumData<GameModeType>.Shared.Values)
            {
                if (mode is GameModeType.None or GameModeType.Count) continue;

                DefaultGameModesPerMode.Add(mode, new Gamemode(mode));
                ModdedGamemodesPerMode.Add(mode, new Gamemode("MODDED_", $"Modded {GameModeUtils.GetGameModeName(mode)}", mode));
            }

            ModdedGamemodes = [.. ModdedGamemodesPerMode.Values];
            pluginInfos = GetPluginInfos();
            CustomGameModes = pluginInfos.SelectMany(info => info.Gamemodes).Except(ModdedGamemodes).ToList();

            Gamemodes = [.. DefaultGameModesPerMode.Values, .. ModdedGamemodes, .. CustomGameModes];
            Logging.Info($"Game modes: {string.Join(", ", Gamemodes.Select(mode => mode.DisplayName))}");

            ModdedGamemodes.ForEach(RegisterGamemode);
            CustomGameModes.ForEach(RegisterGamemode);

            Initialization.TrySetResult(this);
        }

        private List<PluginInfo> GetPluginInfos()
        {
            List<PluginInfo> infos = [];

            foreach (BepInEx.PluginInfo info in Chainloader.PluginInfos.Values)
            {
                BaseUnityPlugin plugin = info?.Instance;
                if (plugin == null) continue;

                try
                {
                    Type type = plugin.GetType();
                    Gamemode[] gamemodes = GetGamemodes(type);
                    if (gamemodes.Length == 0) continue;

                    infos.Add(new PluginInfo
                    {
                        Plugin = plugin,
                        Gamemodes = gamemodes,
                        OnGamemodeJoin = CreateJoinLeaveAction(plugin, type, typeof(ModdedGamemodeJoinAttribute)),
                        OnGamemodeLeave = CreateJoinLeaveAction(plugin, type, typeof(ModdedGamemodeLeaveAttribute))
                    });
                }
                catch (Exception ex)
                {
                    Logging.Error($"Could not read game modes of {info.Metadata.Name}: {ex}");
                }
            }

            return infos;
        }

        private Gamemode[] GetGamemodes(Type type) =>
            type.GetCustomAttributes<ModdedGamemodeAttribute>()
                .SelectMany(attribute => attribute.gamemode != null ? [attribute.gamemode] : ModdedGamemodes)
                .Distinct()
                .ToArray();

        private static Action<string> CreateJoinLeaveAction(BaseUnityPlugin plugin, Type type, Type attribute)
        {
            ParameterExpression gamemode = Expression.Parameter(typeof(string));
            ConstantExpression instance = Expression.Constant(plugin);
            Action<string> action = null;

            foreach (MethodInfo method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (method.GetCustomAttribute(attribute) == null) continue;

                ParameterInfo[] parameters = method.GetParameters();
                Expression call;

                if (parameters.Length == 0)
                    call = Expression.Call(instance, method);
                else if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
                    call = Expression.Call(instance, method, gamemode);
                else
                    continue;

                action += Expression.Lambda<Action<string>>(call, gamemode).Compile();
            }

            return action;
        }

        private void RegisterGamemode(Gamemode gamemode)
        {
            if (GameMode.gameModeKeyByName.ContainsKey(gamemode.ID))
            {
                Logging.Warning($"Game mode already exists: {gamemode.ID}");
            }
            else if (gamemode.BaseGamemode is GameModeType baseGamemode)
            {
                if (GameMode.gameModeKeyByName.TryGetValue(baseGamemode.GetName(), out int key))
                    GameMode.gameModeKeyByName.Add(gamemode.ID, key);
                else
                    Logging.Warning($"Game mode {gamemode.ID} is based on {baseGamemode}, which the game has not loaded");
            }
            else if (gamemode.GameManager?.IsSubclassOf(typeof(GorillaGameManager)) == true)
            {
                CreateGameManager(gamemode);
            }
            else
            {
                Logging.Warning($"Game mode {gamemode.ID} has no base game mode or game manager");
            }
        }

        private void CreateGameManager(Gamemode gamemode)
        {
            GameObject managerObject = new($"{gamemode.ID}: {gamemode.GameManager.Name}");
            managerObject.SetActive(false);

            GorillaGameManager manager = (GorillaGameManager)managerObject.AddComponent(gamemode.GameManager);
            int key = (int)manager.GameType();

            if (GameMode.gameModeTable.TryGetValue(key, out GorillaGameManager existing))
            {
                Logging.Error($"Game mode '{existing.GameModeName()}' is already using GameType '{key}'");
                Destroy(managerObject);
                return;
            }

            GameMode.gameModeTable[key] = manager;
            GameMode.gameModeKeyByName[gamemode.ID] = key;
            GameMode.gameModeNames.Add(gamemode.ID);
            GameMode.gameModes.Add(manager);

            managerObject.transform.SetParent(customGameModeContainer.transform);
            managerObject.SetActive(true);

            if (manager.fastJumpLimit == 0f || manager.fastJumpMultiplier == 0f)
            {
                Logging.Warning($"{gamemode.GameManager.Name} does not assign its fast jump speed, using its local player speed");

                float[] speed = manager.LocalPlayerSpeed();
                manager.fastJumpLimit = speed[0];
                manager.fastJumpMultiplier = speed[1];
            }
        }

        internal void OnRoomJoin(object sender, Events.RoomJoinedArgs args)
        {
            Logging.Info($"Joined room with game mode {args.Gamemode}");
            NotifyPlugins(args.Gamemode, info => info.OnGamemodeJoin);
        }

        internal void OnRoomLeft(object sender, Events.RoomJoinedArgs args)
        {
            Logging.Info($"Left room with game mode {args.Gamemode}");
            NotifyPlugins(args.Gamemode, info => info.OnGamemodeLeave);
        }

        private void NotifyPlugins(string gamemode, Func<PluginInfo, Action<string>> getAction)
        {
            if (gamemode == null) return;

            foreach (PluginInfo info in pluginInfos)
            {
                if (!info.Gamemodes.Any(x => gamemode.Contains(x.ID))) continue;

                try
                {
                    getAction(info)?.Invoke(gamemode);
                }
                catch (Exception ex)
                {
                    Logging.Error($"{info.Plugin.Info.Metadata.Name} failed to handle a room change: {ex}");
                }
            }
        }
    }
}
