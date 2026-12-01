using System;
using System.Collections.Generic;
using Jaosnake.CeniReload.Core;
using Jaosnake.CeniReload.Localization;
using Jaosnake.CeniReload.Model;
using Jaosnake.CeniReload.Storage;
using RoR2;
using RoR2.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Jaosnake.CeniReload.UI
{
    public partial class CeniReloadVaultController
    {
        private Image _inspectorPortraitFrame;
        private RawImage _inspectorLockBadge;
        private TextMeshProUGUI _inspectorTitle;
        private TextMeshProUGUI _inspectorBody;
        private TextMeshProUGUI _inspectorModStatus;
        private ScrollRect _inspectorScroll;
        private float _nextRosterRefresh;

        private void UpdateInspectorPanel()
        {
            SetDeleteConfirmVisible(false, skipFocusShift: true);
            _backupButton.interactable = _selectedSnapshot != null;
            _cancelPreparedButton.interactable = SnapshotRestore.WaitingForLobby;
            _loadButtonLabel.text = CeniReloadStrings.Get(_selectedSnapshot != null && _selectedSnapshot.isBackupPreview ? "CENIRELOAD_UI_RECOVER" :
                SnapshotRestore.IsPrepared(_selectedSnapshot) ? "CENIRELOAD_UI_LAUNCH_PREPARED" :
                _selectedSnapshot != null && _selectedSnapshot.IsMultiplayer() ? "CENIRELOAD_UI_PREPARE" : "CENIRELOAD_UI_BTN_LOAD");

            if (_selectedSnapshot == null)
            {
                if (_inspectorPortraitFrame != null)
                {
                    _inspectorPortraitFrame.gameObject.SetActive(false);
                }
                if (_inspectorLockBadge != null)
                {
                    _inspectorLockBadge.gameObject.SetActive(false);
                }

                _inspectorTitle.rectTransform.offsetMin = new Vector2(18f, -62f);
                _inspectorTitle.rectTransform.offsetMax = new Vector2(-18f, -14f);
                _inspectorTitle.text = CeniReloadStrings.Get("CENIRELOAD_UI_SLOT_EMPTY");
                _inspectorBody.text = CeniReloadStrings.Get("CENIRELOAD_UI_INSPECT_EMPTY");
                _inspectorModStatus.text = string.Empty;
                _loadButton.interactable = false;
                _deleteButton.interactable = false;
                _deleteButtonLabel.text = CeniReloadStrings.Get("CENIRELOAD_UI_BTN_DELETE");
                UpdateAllLockedWarningBanner();
                UpdateLeftPanelThemeColor();
                WireModalNavigation();
                return;
            }

            var s = _selectedSnapshot;
            bool missingSurvivor = s.HasMissingSurvivors();
            bool isLocked = s.isLocked;

            if (_inspectorPortraitFrame != null)
            {
                _inspectorPortraitFrame.gameObject.SetActive(true);
                Texture portrait = missingSurvivor
                    ? PortraitCache.GetGrayPortrait(s.survivorBodyName)
                    : PortraitCache.GetPortrait(s.survivorBodyName);
                UiFactory.UpdatePortraitFrame(
                    _inspectorPortraitFrame,
                    portrait,
                    missingSurvivor ? UiFactory.AccentRed : (isLocked ? UiFactory.AccentAmber : UiFactory.AccentCyan)
                );
                UiFactory.SetMissingMark(_inspectorPortraitFrame, missingSurvivor);
                _inspectorTitle.rectTransform.offsetMin = new Vector2(76f, -62f);
            }

            if (_inspectorLockBadge != null)
            {
                _inspectorLockBadge.gameObject.SetActive(isLocked);
            }
            _inspectorTitle.rectTransform.offsetMax = new Vector2(isLocked ? -58f : -18f, -14f);

            string survName = CeniReloadStrings.LocalizeGameToken(s.survivorDisplayToken, s.survivorBodyName);
            string stageName = CeniReloadStrings.LocalizeGameToken(s.stageDisplayToken, s.stageSceneName);
            string diffName = CeniReloadStrings.LocalizeGameToken(s.difficultyDisplayToken, s.difficultyName);
            var firstPlayer = (s.players != null && s.players.Count > 0) ? s.players[0] : null;
            uint voidCoins = firstPlayer != null ? firstPlayer.voidCoins : 0;
            int tempItems = s.GetTotalTempItemCount();
            string tempSuffix = tempItems > 0 ? " " + CeniReloadStrings.Format("CENIRELOAD_UI_TEMP_ITEMS", tempItems) : string.Empty;
            string waveLine = s.simulacrumWaveIndex > 0
                ? $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_WAVE")}:</b> {s.simulacrumWaveIndex}\n"
                : string.Empty;
            string playersRosterLine = BuildMultiplayerRosterText(s);

            _inspectorTitle.text = s.IsMultiplayer()
                ? $"{CeniReloadStrings.Format("CENIRELOAD_UI_SLOT_LABEL", s.slotIndex)} — MP ({s.players.Count}P)"
                : $"{CeniReloadStrings.Format("CENIRELOAD_UI_SLOT_LABEL", s.slotIndex)} — {survName}";
            _inspectorBody.text =
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_STAGE")}:</b> <color=#38bdf8>{stageName}</color>\n" +
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_STAGE_NUM")}:</b> {s.stageClearCount + 1}\n" +
                waveLine +
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_LOOP")}:</b> {s.loopClearCount}\n" +
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_TIME")}:</b> {s.FormatRunTime()}\n" +
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_DIFFICULTY")}:</b> {diffName}\n" +
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_VOID_COINS")}:</b> {voidCoins}\n" +
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_ITEMS")}:</b> {s.GetTotalItemCount()}{tempSuffix} / {s.GetTotalMinionCount()}\n" +
                $"<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_SAVED_AT")}:</b> {s.FormatSavedDate()}" +
                playersRosterLine;

            _inspectorBody.rectTransform.sizeDelta = new Vector2(0f, Mathf.Max(_inspectorScroll.viewport.rect.height,
                _inspectorBody.GetPreferredValues(_inspectorBody.text, _inspectorScroll.viewport.rect.width, 0f).y + 8f));
            if (missingSurvivor)
            {
                _inspectorModStatus.fontStyle = FontStyles.Bold;
                _inspectorModStatus.color = UiFactory.AccentRed;
                string missingBody = s.GetFirstMissingSurvivorName();
                string missingMod = s.GetMissingSurvivorMod(missingBody);
                if (string.IsNullOrEmpty(missingMod)) missingMod = CeniReloadStrings.Get("CENIRELOAD_UI_MISSING_SURVIVOR_MOD");
                _inspectorModStatus.text = CeniReloadStrings.Format("CENIRELOAD_UI_MISSING_SURVIVOR_WARN", CheckpointIssue.Escape(s.GetSurvivorDisplayName(missingBody)), CheckpointIssue.Escape(missingMod));
                _loadButton.interactable = true;
                _deleteButton.interactable = !isLocked;
            }
            else if (isLocked)
            {
                bool mismatch = s.HasModMismatch();
                _inspectorModStatus.fontStyle = FontStyles.Bold;
                _inspectorModStatus.color = UiFactory.AccentAmber;
                _inspectorModStatus.text = mismatch
                    ? $"{CeniReloadStrings.Get("CENIRELOAD_UI_LOCK_PROTECTED")}\n{CeniReloadStrings.Get("CENIRELOAD_UI_MOD_MISMATCH")}"
                    : CeniReloadStrings.Get("CENIRELOAD_UI_LOCK_PROTECTED");

                _loadButton.interactable = true;
                _deleteButton.interactable = false;
            }
            else
            {
                bool mismatch = s.HasModMismatch();
                _inspectorModStatus.fontStyle = FontStyles.Italic;
                _inspectorModStatus.text = mismatch
                    ? CeniReloadStrings.Get("CENIRELOAD_UI_MOD_MISMATCH")
                    : CeniReloadStrings.Get("CENIRELOAD_UI_MOD_OK");
                _inspectorModStatus.color = mismatch ? UiFactory.AccentAmber : UiFactory.AccentGreen;

                _loadButton.interactable = true;
                _deleteButton.interactable = true;
            }

            var check = SnapshotRestore.ValidateCheckpoint(s);
            if (!check.CanLoad)
            {
                var blocking = check.Issues.Find(i => i.Blocking);
                _inspectorModStatus.text = blocking.IsMissingSurvivor ? blocking.ToString()
                    : CeniReloadStrings.Get("CENIRELOAD_UI_VALIDATION_TITLE") + ": " + blocking;
                _inspectorModStatus.color = UiFactory.AccentRed;
                // Keep the action available to open the full scrollable error report.
            }
            if (s.isBackupPreview)
            {
                _inspectorModStatus.text = CeniReloadStrings.Get("CENIRELOAD_UI_BACKUP_NOTICE");
                _inspectorModStatus.color = UiFactory.AccentAmber;
                _loadButton.interactable = true;
                _deleteButton.interactable = false;
            }
            _subtitleText.text = CeniReloadStrings.Get(SnapshotRestore.IsPrepared(s) ? "CENIRELOAD_LOBBY_READY" : "CENIRELOAD_UI_SUBTITLE");
            _subtitleText.enableAutoSizing = true; _subtitleText.fontSizeMin = 9f; _subtitleText.fontSizeMax = 14f;
            _backupButton.interactable = VaultRepository.LoadBackup(VaultRepository.GetCurrentProfileKey(), s.GetStorageBucket(), s.slotIndex) != null;

            _deleteButtonLabel.text = isLocked
                ? CeniReloadStrings.Get("CENIRELOAD_UI_BTN_LOCKED")
                : CeniReloadStrings.Get("CENIRELOAD_UI_BTN_DELETE");

            UpdateAllLockedWarningBanner();
            UpdateLeftPanelThemeColor();
            WireModalNavigation();
        }

        private void SetDeleteConfirmVisible(bool visible, bool skipFocusShift = false)
        {
            bool wasConfirmVisible = _deleteConfirmBar != null && _deleteConfirmBar.activeSelf;
            if (_deleteConfirmBar != null) _deleteConfirmBar.SetActive(visible);
            if (_deleteButton != null) _deleteButton.gameObject.SetActive(!visible);

            WireModalNavigation();

            if (!skipFocusShift && _modalRoot != null && _modalRoot.activeInHierarchy)
            {
                if (visible && _confirmNoButton != null)
                {
                    ScheduleFocusNextFrame(_confirmNoButton.gameObject);
                }
                else if (!visible && wasConfirmVisible && _deleteButton != null && _deleteButton.gameObject.activeInHierarchy && _deleteButton.interactable)
                {
                    ScheduleFocusNextFrame(_deleteButton.gameObject);
                }
            }
        }

        private void ShowNotice(string text, string action = null, Action callback = null)
        {
            _notice.Open(text, action, callback);
            ScheduleFocusNextFrame(_notice.Confirm.gameObject);
        }

        private void OnClickLastReport()
        {
            if (!CanHandleModalButtonClick()) return;
            var report = SnapshotRestore.LastOutcome;
            ShowNotice(report == null ? CeniReloadStrings.Get("CENIRELOAD_UI_NO_REPORT") :
                CeniReloadStrings.Format(report.StatusKey, report.PlayersRestored, report.AlliesRestored) + "\n\n" + report.Details);
        }

        private void OnClickBackup()
        {
            if (!CanHandleModalButtonClick() || _selectedSnapshot == null) return;
            var backup = VaultRepository.LoadBackup(VaultRepository.GetCurrentProfileKey(), _selectedSnapshot.GetStorageBucket(), _selectedSnapshot.slotIndex);
            if (backup == null) return;
            _selectedSnapshot = backup;
            UpdateInspectorPanel();
            ShowNotice(CeniReloadStrings.Get("CENIRELOAD_UI_BACKUP_NOTICE"), CeniReloadStrings.Get("CENIRELOAD_UI_RECOVER"), RecoverSelectedBackup);
        }

        private void RecoverSelectedBackup()
        {
            if (_selectedSnapshot == null) return;
            var selected = _selectedSnapshot;
            SnapshotRestore.CancelPrepared();
            bool recovered = VaultRepository.RecoverBackup(VaultRepository.GetCurrentProfileKey(), selected.GetStorageBucket(), selected.slotIndex);
            _selectedSnapshot = null;
            RebuildSlotCards();
            ShowNotice(CeniReloadStrings.Get(recovered ? "CENIRELOAD_UI_BACKUP_DONE" : "CENIRELOAD_UI_BACKUP_FAILED"));
        }

        private void OnClickLoadSelected()
        {
            if (!CanHandleModalButtonClick() || _selectedSnapshot == null) return;
            if (_selectedSnapshot.isBackupPreview)
            {
                ShowNotice(CeniReloadStrings.Get("CENIRELOAD_UI_BACKUP_NOTICE"), CeniReloadStrings.Get("CENIRELOAD_UI_RECOVER"), RecoverSelectedBackup);
                return;
            }
            var check = SnapshotRestore.ValidateCheckpoint(_selectedSnapshot);
            if (!check.CanLoad) { ShowNotice(CeniReloadStrings.Get("CENIRELOAD_UI_VALIDATION_TITLE") + "\n\n" + check); return; }
            var selected = _selectedSnapshot;
            if (check.Issues.Count > 0)
                ShowNotice(CeniReloadStrings.Get("CENIRELOAD_UI_VALIDATION_TITLE") + "\n\n" + check,
                    CeniReloadStrings.Get("CENIRELOAD_UI_LOAD_WARNINGS"), () => StartSelected(selected));
            else StartSelected(selected);
        }

        private void StartSelected(CheckpointSnapshot selected)
        {
            bool started = _isMainMenuMode ? SnapshotRestore.BeginLoadFromMainMenu(selected) : SnapshotRestore.BeginLoadFromLobby(selected);
            if (!started) { ShowNotice(SnapshotRestore.ValidateCheckpoint(selected).ToString()); return; }
            if (SnapshotRestore.WaitingForLobby && !_isMainMenuMode) { UpdateInspectorPanel(); return; }
            SetModalOpen(false);
        }

        private string BuildMultiplayerRosterText(CheckpointSnapshot snap)
        {
            if (snap == null || !snap.IsMultiplayer() || snap.players == null || snap.players.Count == 0)
                return string.Empty;

            var lobbyIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool hasLobby = !_isMainMenuMode && NetworkUser.readOnlyInstancesList != null && NetworkUser.readOnlyInstancesList.Count > 0;
            if (hasLobby)
            {
                for (int i = 0; i < NetworkUser.readOnlyInstancesList.Count; i++)
                {
                    string id = SnapshotCapture.BuildPlayerIdentity(NetworkUser.readOnlyInstancesList[i]);
                    if (!string.IsNullOrEmpty(id)) lobbyIds.Add(id);
                }
            }

            var sb = new System.Text.StringBuilder();
            int presentCount = snap.players.FindAll(p => p != null && !string.IsNullOrEmpty(p.playerId) && lobbyIds.Contains(p.playerId)).Count;
            sb.Append($"\n<b>{CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_PLAYERS")}:</b> {presentCount}/{snap.players.Count}\n");
            for (int i = 0; i < snap.players.Count; i++)
            {
                var p = snap.players[i];
                if (p == null) continue;
                if (i > 0) sb.Append(", ");

                string pName = CheckpointIssue.Escape(!string.IsNullOrEmpty(p.playerName) ? p.playerName : $"P{i + 1}");
                if (hasLobby && !string.IsNullOrEmpty(p.playerId))
                {
                    bool present = lobbyIds.Contains(p.playerId);
                    string badge = present
                        ? $"<color=#4ade80>{pName}</color>"
                        : $"<color=#f87171>{pName} ({CeniReloadStrings.Get("CENIRELOAD_UI_PLAYER_ABSENT")})</color>";
                    sb.Append(badge);
                }
                else
                {
                    sb.Append(pName);
                }
            }
            return sb.ToString();
        }

        private void OnConfirmDeleteSelected()
        {
            if (!CanHandleModalButtonClick()) return;
            if (_selectedSnapshot == null || _selectedSnapshot.isLocked) return;
            string profileKey = VaultRepository.GetCurrentProfileKey();
            VaultRepository.DeleteSlot(profileKey, _selectedSnapshot.GetStorageBucket(), _selectedSnapshot.slotIndex);
            _selectedSnapshot = null;
            SetDeleteConfirmVisible(false, skipFocusShift: true);
            RebuildSlotCards();
        }
    }
}
