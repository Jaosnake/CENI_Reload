using System;
using System.Collections;
using System.Text.RegularExpressions;
using Jaosnake.CeniReload.Localization;
using RoR2;
using RoR2.UI;
using RoR2.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jaosnake.CeniReload.UI
{
    public partial class CeniReloadVaultController
    {
        private Coroutine _alignCoroutine;

        private void ScheduleLobbyAlignment()
        {
            if (!isActiveAndEnabled || _isMainMenuMode || _triggerButton == null) return;
            if (_alignCoroutine != null)
            {
                StopCoroutine(_alignCoroutine);
            }
            _alignCoroutine = StartCoroutine(SetUpLobbyTrigger());
        }

        private Canvas ResolveHostCanvas()
        {
            Canvas canvas = null;
            if (_isMainMenuMode && _mainMenu != null)
            {
                canvas = _mainMenu.GetComponentInParent<Canvas>();
                if (canvas == null && _mainMenu.mainMenuButtonPanel != null)
                {
                    canvas = _mainMenu.mainMenuButtonPanel.GetComponentInParent<Canvas>();
                }
                if (canvas == null && _mainMenu.singlePlayerButton != null)
                {
                    canvas = _mainMenu.singlePlayerButton.GetComponentInParent<Canvas>();
                }
            }
            else if (_lobby != null)
            {
                canvas = _lobby.GetComponentInParent<Canvas>();
            }

            if (canvas != null && canvas.rootCanvas != null)
            {
                return canvas.rootCanvas;
            }
            return canvas;
        }

        private UILayerKey FindLobbyLayerKey()
        {
            if (_lobby == null) return null;
            if (_lobby.readyButton != null &&
                _lobby.readyButton.requiredTopLayer != null &&
                _lobby.readyButton.requiredTopLayer.isActiveAndEnabled)
            {
                return _lobby.readyButton.requiredTopLayer;
            }

            var parentLayer = _lobby.GetComponentInParent<UILayerKey>();
            if (parentLayer != null && parentLayer.isActiveAndEnabled)
            {
                return parentLayer;
            }

            var activeChildLayer = _lobby.GetComponentInChildren<UILayerKey>(false);
            if (activeChildLayer != null && activeChildLayer.isActiveAndEnabled)
            {
                return activeChildLayer;
            }

            return null;
        }

        private UILayerKey FindMainMenuLayerKey()
        {
            if (_mainMenu == null) return null;
            if (_mainMenu.singlePlayerButton != null && _mainMenu.singlePlayerButton.requiredTopLayer != null)
            {
                return _mainMenu.singlePlayerButton.requiredTopLayer;
            }
            return _mainMenu.GetComponentInParent<UILayerKey>()
                ?? _mainMenu.GetComponentInChildren<UILayerKey>(true);
        }

        private void BuildLobbyTriggerButton()
        {
            var rootCanvas = ResolveHostCanvas();
            Transform hostParent = rootCanvas != null ? rootCanvas.transform : _lobby.transform;
            UILayerKey lobbyLayer = FindLobbyLayerKey();

            _triggerButton = UiFactory.CreateButton(
                "CENIRELOAD_OpenVaultButton",
                hostParent,
                CeniReloadStrings.Get("CENIRELOAD_BTN_OPEN_VAULT"),
                new Color(0.08f, 0.24f, 0.36f, 0.96f),
                UiFactory.AccentCyan,
                14f,
                () => SetModalOpen(true),
                out _triggerLabel,
                lobbyLayer
            );

            if (_triggerLabel != null)
            {
                _triggerLabel.enableAutoSizing = true;
                _triggerLabel.fontSizeMin = 10f;
                _triggerLabel.fontSizeMax = 15f;
                _triggerLabel.enableWordWrapping = false;
            }

            ApplyBottomLeftDock(_triggerButton.GetComponent<RectTransform>(), hostParent as RectTransform);

            var triggerNav = _triggerButton.navigation;
            triggerNav.mode = Navigation.Mode.None;
            _triggerButton.navigation = triggerNav;

            var highlight = _triggerButton.gameObject.GetComponent<VaultFocusHighlight>();
            if (highlight != null)
            {
                highlight.SetBaseColors(new Color(0.08f, 0.24f, 0.36f, 0.96f), UiFactory.AccentCyan);
            }
            else
            {
                var outline = _triggerButton.gameObject.GetComponent<Outline>();
                if (outline != null) outline.effectColor = UiFactory.AccentCyan;
            }

            ScheduleLobbyAlignment();
        }

        private void BuildMainMenuTriggerButton()
        {
            if (_mainMenu == null) return;

            HGButton templateBtn = _mainMenu.singlePlayerButton;
            Transform listParent = templateBtn != null ? templateBtn.transform.parent : null;

            if (listParent == null && _mainMenu.mainMenuButtonPanel != null)
            {
                var found = _mainMenu.mainMenuButtonPanel.GetComponentInChildren<HGButton>(true);
                if (found != null)
                {
                    templateBtn = found;
                    listParent = found.transform.parent;
                }
            }

            if (listParent == null)
            {
                listParent = _mainMenu.transform;
            }

            // Clean up any pre-existing button before cloning
            foreach (string oldName in new[] { "CENIRELOAD_MainMenuLoadButton", "CENIRELOAD_MainMenuVaultButton" })
            {
                Transform existingBtn = listParent.Find(oldName);
                if (existingBtn != null)
                {
                    existingBtn.gameObject.SetActive(false);
                    existingBtn.SetParent(null, false);
                    Destroy(existingBtn.gameObject);
                }
            }

            // Locate the Multiplayer button inside the same menu list so we insert right between Multiplayer and Alternate Game Modes
            HGButton multiplayerBtn = null;
            if (_mainMenu.onlineMultiplayerButtonTransition != null &&
                _mainMenu.onlineMultiplayerButtonTransition.transform.parent == listParent)
            {
                multiplayerBtn = _mainMenu.onlineMultiplayerButtonTransition;
            }
            else
            {
                string localizedMulti = RoR2.Language.GetString("TITLE_MULTIPLAYER") ?? "Multiplayer";
                for (int i = 0; i < listParent.childCount; i++)
                {
                    var child = listParent.GetChild(i);
                    var hg = child.GetComponent<HGButton>();
                    if (hg == null || hg == templateBtn) continue;

                    var tmp = hg.GetComponentInChildren<TextMeshProUGUI>(true);
                    string txt = tmp != null ? StripRichTextTags(tmp.text).Trim() : string.Empty;
                    if (child.name.IndexOf("Multi", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        txt.Equals(localizedMulti, StringComparison.OrdinalIgnoreCase) ||
                        txt.Equals("Multiplayer", StringComparison.OrdinalIgnoreCase) ||
                        txt.Equals("Multijogador", StringComparison.OrdinalIgnoreCase))
                    {
                        multiplayerBtn = hg;
                        break;
                    }
                }
            }

            // Menu mods may destroy or repurpose the Single Player button, so prefer the
            // Multiplayer button we sit next to as the template.
            if (multiplayerBtn != null) templateBtn = multiplayerBtn;

            if (templateBtn != null)
            {
                // Clone native Main Menu button so font, sprite, hover highlight, sound, and layout are 100% identical
                GameObject clone = Instantiate(templateBtn.gameObject, listParent, false);
                clone.name = "CENIRELOAD_MainMenuLoadButton";
                clone.SetActive(true);

                // Remove any LanguageTextMeshController and ViewableTag so RoR2 doesn't overwrite our label or throw on shutdown
                var langControllers = clone.GetComponentsInChildren<LanguageTextMeshController>(true);
                for (int i = 0; i < langControllers.Length; i++)
                {
                    DestroyImmediate(langControllers[i]);
                }
                var viewableTags = clone.GetComponentsInChildren<ViewableTag>(true);
                for (int i = 0; i < viewableTags.Length; i++)
                {
                    DestroyImmediate(viewableTags[i]);
                }

                // Hide any "NEW" notification badge if present
                for (int i = clone.transform.childCount - 1; i >= 0; i--)
                {
                    var c = clone.transform.GetChild(i);
                    if (c.name.IndexOf("New", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        c.name.IndexOf("Notification", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        c.gameObject.SetActive(false);
                    }
                }

                var hgBtn = clone.GetComponent<HGButton>();
                _triggerButton = hgBtn;
                _triggerLabel = clone.GetComponentInChildren<TextMeshProUGUI>(true);

                if (_triggerLabel != null)
                {
                    _triggerLabel.text = CeniReloadStrings.Get("CENIRELOAD_MAINMENU_LOAD");
                }

                if (hgBtn != null)
                {
                    hgBtn.onClick = new Button.ButtonClickedEvent();
                    hgBtn.onClick.AddListener(() => SetModalOpen(true));
                    hgBtn.updateTextOnHover = false;
                    hgBtn.hoverToken = string.Empty;

                    var hoverTarget = hgBtn.hoverLanguageTextMeshController;
                    if (hoverTarget != null)
                    {
                        var hoverTmp = hoverTarget.GetComponent<TextMeshProUGUI>();
                        if (hoverTmp != null)
                        {
                            hgBtn.onSelect.AddListener(() =>
                            {
                                hoverTmp.text = CeniReloadStrings.Get("CENIRELOAD_MAINMENU_LOAD_DESC");
                            });
                            var trigger = clone.GetComponent<EventTrigger>() ?? clone.AddComponent<EventTrigger>();
                            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                            entry.callback.AddListener(_ =>
                            {
                                hoverTmp.text = CeniReloadStrings.Get("CENIRELOAD_MAINMENU_LOAD_DESC");
                            });
                            trigger.triggers.Add(entry);
                        }
                    }
                }

                // Insert strictly between Multiplayer and Alternate Game Modes
                int insertIndex = multiplayerBtn != null
                    ? multiplayerBtn.transform.GetSiblingIndex() + 1
                    : Math.Min(templateBtn.transform.GetSiblingIndex() + 2, listParent.childCount - 1);
                clone.transform.SetSiblingIndex(insertIndex);

                // Rewire explicit navigation if Main Menu uses Navigation.Mode.Explicit
                Selectable anchorAbove = multiplayerBtn != null ? (Selectable)multiplayerBtn : templateBtn;
                if (anchorAbove != null && _triggerButton != null && anchorAbove.navigation.mode == Navigation.Mode.Explicit)
                {
                    var aboveNav = anchorAbove.navigation;
                    Selectable nextDown = aboveNav.selectOnDown;
                    aboveNav.selectOnDown = _triggerButton;
                    anchorAbove.navigation = aboveNav;

                    var trigNav = _triggerButton.navigation;
                    trigNav.mode = Navigation.Mode.Explicit;
                    trigNav.selectOnUp = anchorAbove;
                    trigNav.selectOnDown = nextDown;
                    _triggerButton.navigation = trigNav;

                    if (nextDown != null)
                    {
                        var nextNav = nextDown.navigation;
                        if (nextNav.mode == Navigation.Mode.Explicit)
                        {
                            nextNav.selectOnUp = _triggerButton;
                            nextDown.navigation = nextNav;
                        }
                    }
                }
            }
            else
            {
                UILayerKey mainMenuLayer = FindMainMenuLayerKey();
                _triggerButton = UiFactory.CreateButton(
                    "CENIRELOAD_MainMenuLoadButton",
                    listParent,
                    CeniReloadStrings.Get("CENIRELOAD_MAINMENU_LOAD"),
                    new Color(0.16f, 0.20f, 0.26f, 0.94f),
                    UiFactory.TextPrimary,
                    18f,
                    () => SetModalOpen(true),
                    out _triggerLabel,
                    mainMenuLayer
                );
                var layoutElem = _triggerButton.gameObject.AddComponent<LayoutElement>();
                layoutElem.minHeight = 46f;
                layoutElem.preferredHeight = 46f;
                layoutElem.flexibleWidth = 1f;
            }
        }

        // Free corner under the character panel, in both keyboard and controller layouts.
        // Anchored by screen fraction so it keeps its place at any resolution.
        private void ApplyBottomLeftDock(RectTransform trigRect, RectTransform canvasRect)
        {
            if (trigRect == null) return;
            if (canvasRect != null && trigRect.parent != canvasRect)
            {
                trigRect.SetParent(canvasRect, false);
            }

            var anchor = new Vector2(0.02f, 0.072f); // y = centre of the Back / Accept footer line
            trigRect.anchorMin = anchor;
            trigRect.anchorMax = anchor;
            trigRect.pivot = new Vector2(0f, 0.5f);
            trigRect.sizeDelta = new Vector2(192f, 40f);
            trigRect.anchoredPosition = Vector2.zero;
            trigRect.localScale = Vector3.one;
            trigRect.localRotation = Quaternion.identity;
        }

        private IEnumerator SetUpLobbyTrigger()
        {
            yield return null;
            yield return null;

            if (_triggerButton == null || _lobby == null || _isMainMenuMode) yield break;

            if (_triggerButton.requiredTopLayer == null)
            {
                var lobbyLayer = FindLobbyLayerKey();
                if (lobbyLayer != null)
                {
                    _triggerButton.requiredTopLayer = lobbyLayer;
                }
            }

            var rootCanvas = ResolveHostCanvas();
            if (rootCanvas == null) yield break;

            var trigRect = _triggerButton.GetComponent<RectTransform>();
            var canvasRect = rootCanvas.transform as RectTransform;
            if (trigRect == null || canvasRect == null) yield break;

            // Sync TMP font/spriteAsset from lobby Ready button so Xbox/PS glyphs render crisp and full-color
            if (_triggerLabel != null && _lobby.readyButton != null)
            {
                var readyTmp = _lobby.readyButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (readyTmp != null)
                {
                    if (readyTmp.font != null) _triggerLabel.font = readyTmp.font;
                    if (readyTmp.spriteAsset != null) _triggerLabel.spriteAsset = readyTmp.spriteAsset;
                }
            }

            ApplyBottomLeftDock(trigRect, canvasRect);
        }

        private static string StripRichTextTags(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return Regex.Replace(input, "<[^>]+>", string.Empty).Trim();
        }
    }
}
