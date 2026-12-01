using System;
using Jaosnake.CeniReload.Core;
using Jaosnake.CeniReload.Localization;
using Jaosnake.CeniReload.Model;
using Jaosnake.CeniReload.Storage;
using RoR2;
using RoR2.UI;
using RoR2.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Jaosnake.CeniReload.UI
{
    public partial class CeniReloadVaultController : MonoBehaviour
    {
        private CharacterSelectController _lobby;
        private MainMenuController _mainMenu;
        private bool _isMainMenuMode;

        private MPButton _triggerButton;
        private TextMeshProUGUI _triggerLabel;

        private GameObject _modalRoot;
        private MPEventSystemProvider _modalEventSystemProvider;
        private RoR2.UILayer _modalLayer;
        private UILayerKey _modalLayerKey;

        private TextMeshProUGUI _titleText;
        private TextMeshProUGUI _subtitleText;
        private MPButton _filterButton;
        private TextMeshProUGUI _filterButtonLabel;
        private MPButton _closeButton;
        private TextMeshProUGUI _closeButtonLabel;
        private TextMeshProUGUI _footerHintText;

        private ScrollRect _scrollRect;
        private Image _leftPanelImage;
        private RectTransform _leftPanelRect;
        private RectTransform _rightPanelRect;
        private Transform _cardsContainer;
        private MPButton _loadButton;
        private TextMeshProUGUI _loadButtonLabel;
        private MPButton _deleteButton;
        private TextMeshProUGUI _deleteButtonLabel;
        private MPButton _backupButton;
        private MPButton _reportButton;
        private MPButton _cancelPreparedButton;
        private TextMeshProUGUI _backupLabel;
        private TextMeshProUGUI _reportLabel;
        private TextMeshProUGUI _cancelPreparedLabel;
        private VaultNoticePanel _notice;

        public static void OpenPreparedLobby()
        {
            var lobby = UnityEngine.Object.FindObjectOfType<CharacterSelectController>();
            if (lobby == null) return;
            var vault = AttachToLobby(lobby);
            vault._selectedSnapshot = SnapshotRestore.PendingSnapshot;
            vault._filterMode = VaultFilterMode.Multiplayer;
            vault.SetModalOpen(true);
        }

        public void OpenPreparedCheckpoint()
        {
            if (!SnapshotRestore.WaitingForLobby) return;
            _selectedSnapshot = SnapshotRestore.PendingSnapshot;
            _filterMode = VaultFilterMode.Multiplayer;
            SetModalOpen(true);
        }

        private GameObject _deleteConfirmBar;
        private TextMeshProUGUI _confirmPromptText;
        private MPButton _confirmYesButton;
        private TextMeshProUGUI _confirmYesLabel;
        private MPButton _confirmNoButton;
        private TextMeshProUGUI _confirmNoLabel;

        private string _lastLanguageName;
        private int _openedFrame = -1;
        private int _closedFrame = -1;
        private int _lastActionFrame = -1;
        private float _lastLockToggleTime = -10f;
        private bool _loggedLobbyGamepadInfo;

        public static CeniReloadVaultController AttachTo(CharacterSelectController controller)
        {
            return AttachToLobby(controller);
        }

        public static CeniReloadVaultController AttachToLobby(CharacterSelectController controller)
        {
            if (controller == null) return null;
            var existing = controller.GetComponent<CeniReloadVaultController>();
            if (existing != null) return existing;

            var vault = controller.gameObject.AddComponent<CeniReloadVaultController>();
            vault.InitializeLobby(controller);
            return vault;
        }

        public static CeniReloadVaultController AttachToMainMenu(MainMenuController controller)
        {
            if (controller == null) return null;
            var existing = controller.GetComponent<CeniReloadVaultController>();
            if (existing != null) return existing;

            var vault = controller.gameObject.AddComponent<CeniReloadVaultController>();
            vault.InitializeMainMenu(controller);
            return vault;
        }

        private void InitializeLobby(CharacterSelectController controller)
        {
            _lobby = controller;
            _isMainMenuMode = false;
            _filterMode = IsInMultiplayerLobby() ? VaultFilterMode.Multiplayer : VaultFilterMode.CurrentSurvivor;

            BuildLobbyTriggerButton();
            BuildVaultModal();
            SetModalOpen(false);
        }

        private void InitializeMainMenu(MainMenuController controller)
        {
            _mainMenu = controller;
            _isMainMenuMode = true;
            _filterMode = VaultFilterMode.All;

            BuildMainMenuTriggerButton();
            BuildVaultModal();
            SetModalOpen(false);
        }

        private static bool IsInMultiplayerLobby()
        {
            return PreGameController.instance != null &&
                   NetworkUser.readOnlyInstancesList != null &&
                   NetworkUser.readOnlyInstancesList.Count > 1;
        }

        private bool IsLobbyHostAllowed()
        {
            if (_isMainMenuMode) return true;
            if (PreGameController.instance != null && !NetworkServer.active) return false;
            return true;
        }

        private void OnEnable()
        {
            if (!_isMainMenuMode && _triggerButton != null)
            {
                ScheduleLobbyAlignment();
            }
        }

        private void OnDestroy()
        {
            if (_modalLayerKey != null)
            {
                _modalLayerKey.enabled = false;
            }
            if (CeniReloadPlugin.IsApplicationQuitting)
            {
                return;
            }
            if (_modalRoot != null)
            {
                Destroy(_modalRoot);
                _modalRoot = null;
            }
            if (_triggerButton != null)
            {
                Destroy(_triggerButton.gameObject);
                _triggerButton = null;
            }
            if (_modalLayer != null)
            {
                Destroy(_modalLayer);
                _modalLayer = null;
            }
        }

        private void Update()
        {
            var primaryEs = ResolveActiveEventSystem();
            if (_modalRoot != null && _modalRoot.activeSelf && !_isMainMenuMode && Time.unscaledTime >= _nextRosterRefresh &&
                (_notice == null || !_notice.IsOpen) && (_deleteConfirmBar == null || !_deleteConfirmBar.activeSelf))
            {
                _nextRosterRefresh = Time.unscaledTime + 0.5f;
                UpdateInspectorPanel();
            }
            if (_notice != null && _notice.IsOpen)
            {
                if (primaryEs != null && !_notice.Contains(primaryEs.currentSelectedGameObject)) FocusDefaultModalControl();
                if (Input.GetKey(KeyCode.JoystickButton4) || Input.GetKey(KeyCode.PageUp)) _notice.Scroll(Time.unscaledDeltaTime);
                if (Input.GetKey(KeyCode.JoystickButton5) || Input.GetKey(KeyCode.PageDown)) _notice.Scroll(-Time.unscaledDeltaTime);
            }
            else if (_inspectorScroll != null && _modalRoot != null && _modalRoot.activeSelf)
            {
                if (Input.GetKey(KeyCode.JoystickButton4) || Input.GetKey(KeyCode.PageUp)) _inspectorScroll.verticalNormalizedPosition = Mathf.Clamp01(_inspectorScroll.verticalNormalizedPosition + Time.unscaledDeltaTime);
                if (Input.GetKey(KeyCode.JoystickButton5) || Input.GetKey(KeyCode.PageDown)) _inspectorScroll.verticalNormalizedPosition = Mathf.Clamp01(_inspectorScroll.verticalNormalizedPosition - Time.unscaledDeltaTime);
            }

            string currentLang = RoR2.Language.currentLanguageName;
            if (!string.Equals(currentLang, _lastLanguageName, StringComparison.Ordinal))
            {
                _lastLanguageName = currentLang;
                if (_modalRoot != null && _modalRoot.activeSelf)
                {
                    RefreshLocalization();
                    RebuildSlotCards();
                }
                else
                {
                    RefreshTriggerLabel();
                }
            }

            if (primaryEs != null)
            {
                var currentSource = primaryEs.currentInputSource;
                if (!_hasLastInputSource || currentSource != _lastInputSource)
                {
                    _hasLastInputSource = true;
                    _lastInputSource = currentSource;
                    if (!_isMainMenuMode && _triggerButton != null)
                    {
                        UpdateLobbyTriggerText(primaryEs);
                        ScheduleLobbyAlignment();
                    }
                    UpdateFooterHint(primaryEs);
                }
            }

            if (!_isMainMenuMode && _triggerButton != null)
            {
                bool hostAllowed = IsLobbyHostAllowed();
                if (_triggerButton.gameObject.activeSelf != hostAllowed)
                {
                    _triggerButton.gameObject.SetActive(hostAllowed);
                    if (!hostAllowed && _modalRoot != null && _modalRoot.activeSelf)
                    {
                        SetModalOpen(false);
                    }
                }

                if (hostAllowed)
                {
                    if (!_loggedLobbyGamepadInfo && primaryEs != null && primaryEs.currentInputSource == MPEventSystem.InputSource.Gamepad)
                    {
                        _loggedLobbyGamepadInfo = true;
                        LogLobbyGamepadDiagnostics(primaryEs);
                    }

                    // Gamepad shortcut in Lobby: Y (Xbox) / Triangle (PlayStation) / Top Face Button opens the Vault
                    if (_modalRoot != null && !_modalRoot.activeSelf &&
                        Time.frameCount > _openedFrame && Time.frameCount > _closedFrame &&
                        _triggerButton.gameObject.activeInHierarchy && VaultGamepadInput.IsGamepadVaultShortcutPressed(primaryEs ?? ResolveActiveEventSystem()))
                    {
                        if (!IsLobbyBlockedByOverlay())
                        {
                            CeniReloadPlugin.Log?.LogInfo("Opening Checkpoint Vault via Lobby gamepad shortcut.");
                            SetModalOpen(true);
                            return;
                        }
                    }
                }
            }

            if (_modalRoot != null && _modalRoot.activeSelf && Time.frameCount > _openedFrame)
            {
                // Keep gamepad focus trapped inside the Vault modal so D-pad/stick can never vanish off-screen
                if (primaryEs != null && primaryEs.currentInputSource == MPEventSystem.InputSource.Gamepad &&
                    (_modalLayerKey == null || _modalLayerKey.representsTopLayer))
                {
                    GameObject selected = primaryEs.currentSelectedGameObject;
                    if (selected == null || !selected.activeInHierarchy || !selected.transform.IsChildOf(_modalRoot.transform))
                    {
                        FocusDefaultModalControl();
                    }
                }

                // Gamepad Lock / Unlock toggle: X (Xbox) / Square (PlayStation) / Y-left (Switch)
                if ((_notice == null || !_notice.IsOpen) && _selectedSnapshot != null && _lastActionFrame != Time.frameCount &&
                    (_deleteConfirmBar == null || !_deleteConfirmBar.activeSelf) &&
                    VaultGamepadInput.IsGamepadLockButtonPressed(primaryEs ?? ResolveActiveEventSystem()))
                {
                    _lastActionFrame = Time.frameCount;
                    ToggleLockOnSnapshot(_selectedSnapshot);
                    return;
                }

                bool cancelPressed = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton1);
                if (!cancelPressed && primaryEs != null && primaryEs.player != null && primaryEs.player.GetButtonDown(15))
                {
                    cancelPressed = true;
                }

                if (cancelPressed && _lastActionFrame != Time.frameCount)
                {
                    _lastActionFrame = Time.frameCount;
                    if (_notice != null && _notice.IsOpen) { _notice.Close(); FocusDefaultModalControl(); }
                    else if (_deleteConfirmBar != null && _deleteConfirmBar.activeSelf)
                    {
                        SetDeleteConfirmVisible(false);
                    }
                    else
                    {
                        SetModalOpen(false);
                    }
                }
            }
        }

        public void RefreshTriggerLabel()
        {
            if (_triggerLabel != null)
            {
                if (_isMainMenuMode)
                {
                    _triggerLabel.text = CeniReloadStrings.Get("CENIRELOAD_MAINMENU_LOAD");
                }
                else
                {
                    UpdateLobbyTriggerText(MPEventSystemManager.primaryEventSystem);
                }
            }

            if (!_isMainMenuMode && isActiveAndEnabled && _triggerButton != null)
            {
                ScheduleLobbyAlignment();
            }
        }

        private void UpdateLobbyTriggerText(MPEventSystem es)
        {
            if (_triggerLabel == null) return;
            string baseLabel = CeniReloadStrings.Get("CENIRELOAD_BTN_OPEN_VAULT");
            string glyph = VaultGamepadInput.GetGamepadVaultGlyph(es);
            _triggerLabel.text = string.IsNullOrEmpty(glyph) ? baseLabel : $"{glyph}{baseLabel}";
        }

        private void UpdateFooterHint(MPEventSystem es = null)
        {
            if (_footerHintText == null) return;
            var activeEs = es ?? ResolveActiveEventSystem();
            if (IsGamepadActive(activeEs))
            {
                string lockGlyph = VaultGamepadInput.GetGamepadLockGlyph(activeEs);
                _footerHintText.text = CeniReloadStrings.Format("CENIRELOAD_UI_HINT_GAMEPAD", lockGlyph,
                    VaultGamepadInput.GetGamepadConfirmGlyph(activeEs), VaultGamepadInput.GetGamepadCancelGlyph(activeEs));
            }
            else
            {
                _footerHintText.text = CeniReloadStrings.Get("CENIRELOAD_UI_HINT_KBM");
            }
        }

        private void SetModalOpen(bool open)
        {
            if (_modalRoot == null) return;

            if (open)
            {
                var activeEs = ResolveActiveEventSystem();
                if (_modalEventSystemProvider != null && activeEs != null)
                {
                    _modalEventSystemProvider.eventSystem = activeEs;
                }

                _openedFrame = Time.frameCount;
                _lastActionFrame = Time.frameCount;
                // In a lobby the survivor filter follows the character currently picked there.
                if (!_isMainMenuMode) _filterSurvivorBody = null;
                if (!_isMainMenuMode && IsInMultiplayerLobby())
                {
                    _filterMode = VaultFilterMode.Multiplayer;
                }
                _modalRoot.SetActive(true);
                if (_modalLayerKey != null) _modalLayerKey.enabled = true;
                _modalRoot.transform.SetAsLastSibling();
                RefreshLocalization();
                RebuildSlotCards();
            }
            else
            {
                bool wasOpen = _modalRoot.activeSelf;
                if (_focusCoroutine != null)
                {
                    StopCoroutine(_focusCoroutine);
                    _focusCoroutine = null;
                }
                if (_modalLayerKey != null) _modalLayerKey.enabled = false;
                _notice?.Close();
                _modalRoot.SetActive(false);

                if (wasOpen)
                {
                    _closedFrame = Time.frameCount;
                    if (_isMainMenuMode)
                    {
                        if (_triggerButton != null && _triggerButton.gameObject.activeInHierarchy && _triggerButton.interactable)
                        {
                            SetSelectedGameObject(_triggerButton.gameObject);
                        }
                    }
                    else if (_lobby != null && _lobby.readyButton != null && _lobby.readyButton.gameObject.activeInHierarchy)
                    {
                        SetSelectedGameObject(_lobby.readyButton.gameObject);
                    }
                }
            }
        }

        private bool CanHandleModalButtonClick()
        {
            if (_modalRoot == null || !_modalRoot.activeSelf || (_notice != null && _notice.IsOpen)) return false;
            if (Time.frameCount <= _openedFrame || _lastActionFrame == Time.frameCount) return false;
            _lastActionFrame = Time.frameCount;
            return true;
        }

        private void OnClickCloseModal()
        {
            if (!CanHandleModalButtonClick()) return;
            SetModalOpen(false);
        }

        private void OnClickRequestDelete()
        {
            if (!CanHandleModalButtonClick()) return;
            if (_selectedSnapshot == null || _selectedSnapshot.isLocked) return;
            SetDeleteConfirmVisible(true);
        }

        private void OnClickCancelDelete()
        {
            if (!CanHandleModalButtonClick()) return;
            SetDeleteConfirmVisible(false);
        }

        private void RefreshLocalization()
        {
            RefreshTriggerLabel();
            _backupLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_BACKUP");
            _reportLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_LAST_REPORT");
            _cancelPreparedLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_CANCEL_PREPARED");
            _titleText.text = CeniReloadStrings.Get("CENIRELOAD_UI_TITLE");
            string subtitleBase = CeniReloadStrings.Get("CENIRELOAD_UI_SUBTITLE");
            _subtitleText.text = VaultRepository.IsUsingCloudStorage()
                ? $"{subtitleBase}  •  <color=#38bdf8>[{CeniReloadStrings.Get("CENIRELOAD_UI_STORAGE_CLOUD")}]</color>"
                : subtitleBase;
            _closeButtonLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_CLOSE");
            _loadButtonLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_BTN_LOAD");
            _deleteButtonLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_BTN_DELETE");
            _confirmPromptText.text = CeniReloadStrings.Get("CENIRELOAD_UI_CONFIRM_DELETE");
            _confirmYesLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_BTN_CONFIRM_YES");
            _confirmNoLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_BTN_CONFIRM_NO");
            UpdateFooterHint();

            if (_filterMode == VaultFilterMode.All)
            {
                _filterButtonLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_FILTER_ALL");
            }
            else if (_filterMode == VaultFilterMode.Multiplayer)
            {
                _filterButtonLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_FILTER_MULTIPLAYER");
            }
            else
            {
                _filterButtonLabel.text = CeniReloadStrings.Format("CENIRELOAD_UI_FILTER_SURVIVOR", GetFilterSurvivorDisplayName());
            }
        }
    }
}
