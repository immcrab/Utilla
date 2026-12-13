// utilla fixed new version (imcrab)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GorillaGameModes;
using GorillaNetworking;
using GorillaTag;
using GorillaTagScripts.VirtualStumpCustomMaps;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Utilla.Models;
using Utilla.Tools;
using Utilla.Utils;

namespace Utilla.Behaviours
{
    [RequireComponent(typeof(GameModeSelectorButtonLayout))]
    [DisallowMultipleComponent]
    internal class UtillaGamemodeSelector : MonoBehaviour
    {
        private static GameObject fallbackTemplateButton;

        public GameModeSelectorButtonLayout Layout;
        public GTZone Zone;

        public int CurrentPage;
        public int PageCount;
        public int PageCapacity;

        private readonly Dictionary<bool, List<Gamemode>> selectorGameModes = [];
        private readonly HashSet<ModeSelectButton> modifiedButtons = [];

        public bool Active => isActiveAndEnabled && (ZoneManagement.instance.activeZones?.Contains(Zone) ?? false);

        private bool IsReady => PageCapacity > 0 && GamemodeManager.Initialization.Task.IsCompleted;

        private bool IsVirtualStump => Layout is CustomMapModeSelector;

        public async void Awake()
        {
            Layout = GetComponent<GameModeSelectorButtonLayout>();
            Zone = Layout.zone;

            while (Layout.currentButtons.Count == 0)
            {
                await Task.Yield();
                if (this == null) return;
            }

            ModifySelectionButtons();
            CreatePageButtons(Layout.currentButtons[0].gameObject);

            await GamemodeManager.Initialization.Task;
            if (this == null) return;

            if (Active || IsVirtualStump) CheckGameMode();
            ShowPage();
        }

        public void OnEnable()
        {
            NetworkSystem.Instance.OnJoinedRoomEvent += new Action(ShowPage);
            NetworkSystem.Instance.OnReturnedToSinglePlayer += new Action(ShowPage);
        }

        public void OnDisable()
        {
            NetworkSystem.Instance.OnJoinedRoomEvent -= new Action(ShowPage);
            NetworkSystem.Instance.OnReturnedToSinglePlayer -= new Action(ShowPage);
        }

        public void OnSelectorSetup()
        {
            selectorGameModes.Clear();
            ModifySelectionButtons();
            ShowPage();
        }

        public List<Gamemode> GetSelectorGameModes()
        {
            bool isPrivate = NetworkSystem.Instance.SessionIsPrivate;
            if (selectorGameModes.TryGetValue(isPrivate, out List<Gamemode> gamemodes)) return gamemodes;

            IEnumerable<GameModeType> zoneModes = IsVirtualStump
                ? CustomMapModeSelector.gamemodes
                : GameMode.GameModeZoneMapping.GetModesForZone(Zone, isPrivate);
            bool isSuper = Layout.superToggleButton != null && Layout.superToggleButton.isOn;

            gamemodes = [];
            AddVisible(zoneModes.Select(mode => GamemodeManager.Instance.DefaultGameModesPerMode.GetValueOrDefault(mode)));
            AddVisible(zoneModes.Select(mode => GamemodeManager.Instance.ModdedGamemodesPerMode.GetValueOrDefault(mode)));
            AddVisible(GamemodeManager.Instance.CustomGameModes);

            selectorGameModes.Add(isPrivate, gamemodes);
            return gamemodes;

            void AddVisible(IEnumerable<Gamemode> source) =>
                gamemodes.AddRange(source.Where(gamemode => gamemode != null && IsVisible(gamemode, isSuper)));
        }

        private static bool IsVisible(Gamemode gamemode, bool isSuper)
        {
            if (gamemode.BaseGamemode is not GameModeType baseGamemode) return true;

            return isSuper
                ? baseGamemode is not (GameModeType.Casual or GameModeType.Infection)
                : !baseGamemode.IsSuperGameMode();
        }

        public void CheckGameMode()
        {
            if (!IsReady) return;

            if (!Active)
            {
                ShowPage();
                return;
            }

            string currentMode = GorillaComputer.instance.currentGameMode.Value;
            if (GamemodeManager.Instance.CustomGameModes.Exists(mode => mode.ID == currentMode)) return;

            if (IsVirtualStump)
            {
                SetDefaultMode(CustomMapModeSelector.defaultGamemodeForLoadedMap.GetName());
                return;
            }

            List<Gamemode> gamemodes = GetSelectorGameModes();
            int index = gamemodes.FindIndex(mode => mode.ID == currentMode);

            if (index >= 0)
            {
                CurrentPage = index / PageCapacity;
                ShowPage();
            }
            else if (gamemodes.Count > 0)
            {
                SetDefaultMode(gamemodes[0].ID);
            }
        }

        public void SetDefaultMode(string defaultMode)
        {
            if (GorillaComputer.instance.currentGameMode.Value.Contains("MODDED_")
                && Enum.TryParse(defaultMode, out GameModeType modeType)
                && GamemodeManager.Instance.ModdedGamemodesPerMode.TryGetValue(modeType, out Gamemode moddedMode))
            {
                defaultMode = moddedMode.ID;
            }

            Logging.Info($"Setting default game mode to {defaultMode}");
            GorillaComputer.instance.SetGameModeWithoutButton(defaultMode);

            CurrentPage = Mathf.Max(GetSelectorGameModes().FindIndex(mode => mode.ID == defaultMode), 0) / PageCapacity;
            ShowPage();
        }

        public void NextPage()
        {
            CurrentPage = CurrentPage + 1 < PageCount ? CurrentPage + 1 : 0;
            ShowPage();
        }

        public void PreviousPage()
        {
            CurrentPage = CurrentPage > 0 ? CurrentPage - 1 : PageCount - 1;
            ShowPage();
        }

        public void ShowPage()
        {
            if (!IsReady) return;

            List<Gamemode> gamemodes = GetSelectorGameModes();
            PageCount = Mathf.CeilToInt(gamemodes.Count / (float)PageCapacity);
            CurrentPage = Mathf.Clamp(CurrentPage, 0, Mathf.Max(PageCount - 1, 0));

            string currentMode = GorillaComputer.instance.currentGameMode.Value;
            int firstIndex = CurrentPage * PageCapacity;

            for (int i = 0; i < Layout.currentButtons.Count; i++)
            {
                ModeSelectButton button = Layout.currentButtons[i];
                int index = firstIndex + i;
                Gamemode gamemode = i < PageCapacity && index < gamemodes.Count ? gamemodes[index] : null;
                bool isUsed = !string.IsNullOrEmpty(gamemode?.ID);

                if (button.gameObject.activeSelf != isUsed) button.gameObject.SetActive(isUsed);
                button.enabled = isUsed;

                if (isUsed)
                {
                    button.SetInfo(gamemode.ID, gamemode.DisplayName.ToUpper(), false, null);
                    button.OnGameModeChanged(currentMode);
                }
                else
                {
                    button.SetInfo(string.Empty, string.Empty, false, null);
                }
            }
        }

        private void CreatePageButtons(GameObject templateButton)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.SetActive(false);
            Mesh cubeMesh = cube.GetComponent<MeshFilter>().sharedMesh;
            Destroy(cube);

            float x = IsVirtualStump ? -0.78f : -0.745f;
            float nextY = IsVirtualStump ? 0.1f : -0.095f;

            CreatePageButton(templateButton, cubeMesh, "-->", NextPage).transform.localPosition = new Vector3(x, nextY, -0.03f);
            CreatePageButton(templateButton, cubeMesh, "<--", PreviousPage).transform.localPosition = new Vector3(x, -0.75f, -0.03f);

            if (templateButton.transform.childCount != 0) fallbackTemplateButton = templateButton;
        }

        private static GameObject CreatePageButton(GameObject templateButton, Mesh mesh, string text, UnityAction onPressed)
        {
            Transform template = templateButton.transform;

            GameObject button = Instantiate(template.childCount == 0 ? fallbackTemplateButton : templateButton);
            button.GetComponent<MeshFilter>().sharedMesh = mesh;
            button.GetComponent<Renderer>().material = templateButton.GetComponent<GorillaPressableButton>().unpressedMaterial;
            button.transform.parent = template.parent;
            button.transform.localRotation = template.localRotation;
            button.transform.localScale = Vector3.one * 0.1427168f;

            SetButtonText(button, text);

            Destroy(button.GetComponent<ModeSelectButton>());

            UnityEvent pressEvent = new();
            pressEvent.AddListener(onPressed);
            button.AddComponent<GorillaPressableButton>().onPressButton = pressEvent;

            Transform splash = button.transform.Find("NewSplash");
            if (splash != null) splash.gameObject.SetActive(false);

            return button;
        }

        private static void SetButtonText(GameObject button, string text)
        {
            Transform title = button.transform.Find("Title");
            TMP_Text tmpText = title != null && title.TryGetComponent(out TMP_Text titleText)
                ? titleText
                : button.GetComponentInChildren<TMP_Text>(true);

            if (tmpText != null)
            {
                tmpText.gameObject.SetActive(true);
                tmpText.enabled = true;
                tmpText.transform.localPosition = Vector3.forward * 0.525f;
                tmpText.transform.localEulerAngles = Vector3.up * 180f;
                tmpText.transform.localScale = Vector3.Scale(tmpText.transform.localScale, new Vector3(0.5f, 0.5f, 1f));
                tmpText.text = text;
                tmpText.color = Color.black;
                tmpText.horizontalAlignment = HorizontalAlignmentOptions.Center;

                if (tmpText.TryGetComponent(out StaticLodGroup lodGroup)) Destroy(lodGroup);
                return;
            }

            Text legacyText = button.GetComponentInChildren<Text>();
            if (legacyText != null)
            {
                legacyText.text = text;
                legacyText.transform.localScale = Vector3.Scale(legacyText.transform.localScale, new Vector3(2f, 2f, 1f));
            }
        }

        private void ModifySelectionButtons()
        {
            PageCapacity = Layout.currentButtons.Count(button => button.gameObject.activeSelf);

            foreach (ModeSelectButton button in Layout.currentButtons)
            {
                if (!modifiedButtons.Add(button)) continue;

                TMP_Text title = button.gameModeTitle;
                title.fontSizeMax = title.fontSize;
                title.fontSizeMin = 0f;
                title.enableAutoSizing = true;

                Vector3 position = title.transform.localPosition;
                title.transform.localPosition = new Vector3(position.x, 0f, position.z + 0.08f);
            }
        }
    }
}
