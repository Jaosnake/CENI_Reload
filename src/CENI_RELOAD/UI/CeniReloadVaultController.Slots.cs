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
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jaosnake.CeniReload.UI
{
    public partial class CeniReloadVaultController
    {
        private GameObject _allLockedWarningBanner;
        private TextMeshProUGUI _allLockedWarningText;

        private sealed class SlotCardView
        {
            public int SlotNumber;
            public CheckpointSnapshot Snapshot;
            public MPButton Button;
            public Image AccentStrip;
            public Image PortraitFrame;
            public RawImage LockBadge;
            public VaultFocusHighlight Highlight;
        }

        private enum VaultFilterMode
        {
            CurrentSurvivor,
            Multiplayer,
            All
        }

        private VaultFilterMode _filterMode = VaultFilterMode.CurrentSurvivor;
        // Survivor shown while filtering by survivor; null follows the character picked in the profile.
        private string _filterSurvivorBody;
        private CheckpointSnapshot _selectedSnapshot;
        private readonly List<GameObject> _spawnedCards = new List<GameObject>();
        private readonly List<SlotCardView> _cardViews = new List<SlotCardView>();

        private string GetSelectedSurvivorBodyName()
        {
            var localUser = LocalUserManager.GetFirstLocalUser();
            var survivorDef = localUser?.userProfile?.GetSurvivorPreference();
            if (survivorDef != null && survivorDef.bodyPrefab != null)
            {
                return survivorDef.bodyPrefab.name;
            }
            return string.Empty;
        }

        private string GetPreferredSurvivorBucket()
        {
            string body = GetSelectedSurvivorBodyName();
            return string.IsNullOrEmpty(body) ? string.Empty : VaultRepository.SanitizePathSegment(body);
        }

        private string GetFilterSurvivorBucket()
        {
            return string.IsNullOrEmpty(_filterSurvivorBody) ? GetPreferredSurvivorBucket() : _filterSurvivorBody;
        }

        private string GetFilterSurvivorDisplayName()
        {
            string bucket = GetFilterSurvivorBucket();
            if (string.IsNullOrEmpty(bucket)) return "-";

            var preference = LocalUserManager.GetFirstLocalUser()?.userProfile?.GetSurvivorPreference();
            if (preference != null && string.Equals(bucket, GetPreferredSurvivorBucket(), StringComparison.OrdinalIgnoreCase))
            {
                return CeniReloadStrings.LocalizeGameToken(preference.displayNameToken, preference.cachedName);
            }

            foreach (var snapshot in VaultRepository.GetSurvivorSlots(VaultRepository.GetCurrentProfileKey(), bucket))
            {
                if (snapshot != null)
                {
                    return CeniReloadStrings.LocalizeGameToken(snapshot.survivorDisplayToken, snapshot.survivorBodyName);
                }
            }
            return bucket;
        }

        private void ToggleFilterMode()
        {
            if (!CanHandleModalButtonClick()) return;

            string profileKey = VaultRepository.GetCurrentProfileKey();
            var savedBuckets = new List<string>();
            foreach (var snapshot in VaultRepository.GetAllProfileSnapshots(profileKey))
            {
                savedBuckets.Add(snapshot.GetStorageBucket());
            }

            bool hasMp = IsInMultiplayerLobby() || VaultRepository.HasAnyMultiplayerSnapshots(profileKey);
            var entries = VaultFilterCycle.Build(GetPreferredSurvivorBucket(), savedBuckets, hasMp, VaultRepository.MultiplayerBucket);
            var next = VaultFilterCycle.Next(entries, (int)_filterMode,
                _filterMode == VaultFilterMode.CurrentSurvivor ? GetFilterSurvivorBucket() : string.Empty);

            _filterMode = (VaultFilterMode)next.Mode;
            _filterSurvivorBody = _filterMode == VaultFilterMode.CurrentSurvivor ? next.Bucket : null;

            _selectedSnapshot = null;
            RefreshLocalization();
            RebuildSlotCards();
        }

        private void RebuildSlotCards()
        {
            foreach (var card in _spawnedCards)
            {
                if (card != null)
                {
                    card.SetActive(false);
                    card.transform.SetParent(null, false);
                    Destroy(card);
                }
            }
            _spawnedCards.Clear();
            _cardViews.Clear();

            string profileKey = VaultRepository.GetCurrentProfileKey();
            // Read the selection again: the file may have changed since the Vault was last open.
            if (_selectedSnapshot != null)
            {
                _selectedSnapshot = VaultRepository.LoadSlot(profileKey, _selectedSnapshot.GetStorageBucket(), _selectedSnapshot.slotIndex);
            }

            MPButton firstSelectable = null;
            MPButton selectedCardButton = null;
            CheckpointSnapshot firstPopulated = null;

            if (_filterMode == VaultFilterMode.All)
            {
                var all = VaultRepository.GetAllProfileSnapshots(profileKey);
                if (all.Count == 0)
                {
                    CreateEmptyNoticeCard();
                }
                else
                {
                    if (_selectedSnapshot == null)
                    {
                        _selectedSnapshot = all[0];
                    }

                    for (int i = 0; i < all.Count; i++)
                    {
                        var snap = all[i];
                        var btn = CreateSlotCard(snap.slotIndex, snap);
                        if (firstSelectable == null) firstSelectable = btn;
                        if (firstPopulated == null) firstPopulated = snap;
                        if (IsSameSnapshot(snap, _selectedSnapshot))
                        {
                            selectedCardButton = btn;
                        }
                    }
                }
            }
            else
            {
                string bucketKey = _filterMode == VaultFilterMode.Multiplayer
                    ? VaultRepository.MultiplayerBucket
                    : GetFilterSurvivorBucket();
                var slots = VaultRepository.GetSurvivorSlots(profileKey, bucketKey);

                // Never leave the inspector (and its Load button) pointing at a card this filter does not list.
                if (_selectedSnapshot != null && !SnapshotRestore.IsPrepared(_selectedSnapshot) &&
                    !string.Equals(_selectedSnapshot.GetStorageBucket(), bucketKey, StringComparison.OrdinalIgnoreCase))
                {
                    _selectedSnapshot = null;
                }

                if (_selectedSnapshot == null)
                {
                    for (int i = 0; i < VaultRepository.MaxSlotsPerSurvivor; i++)
                    {
                        if (slots[i] != null)
                        {
                            _selectedSnapshot = slots[i];
                            break;
                        }
                    }
                }

                for (int i = 0; i < VaultRepository.MaxSlotsPerSurvivor; i++)
                {
                    var snap = slots[i];
                    var btn = CreateSlotCard(i + 1, snap);
                    if (snap != null && firstPopulated == null)
                    {
                        firstPopulated = snap;
                        firstSelectable = btn;
                    }
                    else if (firstSelectable == null)
                    {
                        firstSelectable = btn;
                    }

                    if (snap != null && IsSameSnapshot(snap, _selectedSnapshot))
                    {
                        selectedCardButton = btn;
                    }
                }
            }

            if (_selectedSnapshot == null)
            {
                _selectedSnapshot = firstPopulated;
            }

            UpdateCardVisualsInPlace();
            UpdateInspectorPanel();
            WireModalNavigation();

            var focusTarget = selectedCardButton ?? firstSelectable ?? _closeButton;
            if (focusTarget != null)
            {
                ScheduleFocusNextFrame(focusTarget.gameObject);
            }
        }

        private void SelectSnapshotInPlace(CheckpointSnapshot snapshot)
        {
            if (IsSameSnapshot(_selectedSnapshot, snapshot) && (_selectedSnapshot == null) == (snapshot == null))
            {
                return;
            }

            _selectedSnapshot = snapshot;
            UpdateCardVisualsInPlace();
            UpdateInspectorPanel();
            WireModalNavigation();
        }

        private void ToggleLockOnSnapshot(CheckpointSnapshot snapshot)
        {
            if (snapshot == null) return;
            if ((Time.unscaledTime - _lastLockToggleTime) < 0.18f) return;
            _lastLockToggleTime = Time.unscaledTime;

            string profileKey = VaultRepository.GetCurrentProfileKey();
            string bucketKey = snapshot.GetStorageBucket();
            if (!VaultRepository.ToggleSlotLock(profileKey, bucketKey, snapshot.slotIndex, out bool newLocked))
            {
                return;
            }

            snapshot.isLocked = newLocked;
            if (IsSameSnapshot(_selectedSnapshot, snapshot))
            {
                _selectedSnapshot.isLocked = newLocked;
            }

            // Keep any matching SlotCardView snapshot synchronized
            for (int i = 0; i < _cardViews.Count; i++)
            {
                var v = _cardViews[i];
                if (v?.Snapshot != null && IsSameSnapshot(v.Snapshot, snapshot))
                {
                    v.Snapshot.isLocked = newLocked;
                }
            }

            UpdateCardVisualsInPlace();
            UpdateInspectorPanel();
            WireModalNavigation();

            // If user locked a slot while focus was sitting on Delete, shift focus cleanly to Load / Card
            var activeEs = ResolveActiveEventSystem();
            if (newLocked && activeEs != null && _deleteButton != null &&
                activeEs.currentSelectedGameObject == _deleteButton.gameObject)
            {
                MPButton fallback = GetPrimaryActionButton() ?? GetSelectedOrFirstCardButton() ?? _closeButton;
                if (fallback != null)
                {
                    ScheduleFocusNextFrame(fallback.gameObject);
                }
            }
        }

        private static Color GetCardBackgroundColor(CheckpointSnapshot snapshot, bool isSelected)
        {
            if (snapshot == null) return UiFactory.CardEmptyColor;
            if (snapshot.IsMultiplayer())
                return isSelected ? UiFactory.CardMultiplayerSelectedColor : UiFactory.CardMultiplayerBgColor;
            if (snapshot.IsSpecialModeOrArtifact())
                return isSelected ? UiFactory.CardSpecialModeSelectedColor : UiFactory.CardSpecialModeBgColor;
            return isSelected ? UiFactory.CardSelectedColor : UiFactory.CardBgColor;
        }

        private static Color GetCardAccentColor(CheckpointSnapshot snapshot, bool missingSurvivor, bool modMismatch)
        {
            if (snapshot == null) return new Color(0.28f, 0.34f, 0.44f, 0.7f);
            if (missingSurvivor) return UiFactory.AccentRed;
            if (snapshot.isLocked) return UiFactory.AccentAmber;
            if (snapshot.IsMultiplayer()) return UiFactory.AccentRed;
            if (snapshot.IsSpecialModeOrArtifact()) return UiFactory.AccentGreen;
            if (modMismatch) return UiFactory.AccentAmber;
            return UiFactory.AccentCyan;
        }

        private void UpdateLeftPanelThemeColor()
        {
            if (_leftPanelImage == null) return;

            bool isMpContext = false;
            bool isSpecialContext = false;

            if (_filterMode == VaultFilterMode.Multiplayer)
            {
                isMpContext = true;
            }
            else if (_selectedSnapshot != null)
            {
                isMpContext = _selectedSnapshot.IsMultiplayer();
                isSpecialContext = !isMpContext && _selectedSnapshot.IsSpecialModeOrArtifact();
            }
            else if (PreGameController.instance != null)
            {
                isMpContext = NetworkUser.readOnlyInstancesList != null && NetworkUser.readOnlyInstancesList.Count > 1;
                string gm = GameModeCatalog.GetGameModeName(PreGameController.instance.gameModeIndex) ?? string.Empty;
                if (!isMpContext && gm.IndexOf("InfiniteTower", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    isSpecialContext = true;
                }
            }

            if (isMpContext)
                _leftPanelImage.color = UiFactory.SubPanelMultiplayerBgColor;
            else if (isSpecialContext)
                _leftPanelImage.color = UiFactory.SubPanelSpecialModeBgColor;
            else
                _leftPanelImage.color = UiFactory.SubPanelBgColor;
        }

        private void UpdateAllLockedWarningBanner()
        {
            if (_allLockedWarningBanner == null || _allLockedWarningText == null) return;

            string profileKey = VaultRepository.GetCurrentProfileKey();
            string checkBucket = _selectedSnapshot != null
                ? _selectedSnapshot.GetStorageBucket()
                : (_filterMode == VaultFilterMode.Multiplayer
                    ? VaultRepository.MultiplayerBucket
                    : (_filterMode == VaultFilterMode.CurrentSurvivor ? GetFilterSurvivorBucket() : string.Empty));

            bool allLocked = !string.IsNullOrEmpty(checkBucket) && VaultRepository.AreAllSlotsLocked(profileKey, checkBucket);
            _allLockedWarningBanner.SetActive(allLocked);

            if (allLocked)
            {
                string displayLabel = string.Equals(checkBucket, VaultRepository.MultiplayerBucket, StringComparison.OrdinalIgnoreCase)
                    ? CeniReloadStrings.LocalizeGameToken("TITLE_MULTIPLAYER", "Multiplayer")
                    : (_selectedSnapshot != null
                        ? CeniReloadStrings.LocalizeGameToken(_selectedSnapshot.survivorDisplayToken, _selectedSnapshot.survivorBodyName)
                        : GetFilterSurvivorDisplayName());
                _allLockedWarningText.text = CeniReloadStrings.Format("CENIRELOAD_UI_ALL_LOCKED_WARN", displayLabel);
            }

            float bottomOffset = allLocked ? 72f : 40f;
            if (_leftPanelRect != null)
            {
                _leftPanelRect.offsetMin = new Vector2(_leftPanelRect.offsetMin.x, bottomOffset);
            }
            if (_rightPanelRect != null)
            {
                _rightPanelRect.offsetMin = new Vector2(_rightPanelRect.offsetMin.x, bottomOffset);
            }
        }

        private void UpdateCardVisualsInPlace()
        {
            for (int i = 0; i < _cardViews.Count; i++)
            {
                var view = _cardViews[i];
                if (view == null) continue;

                bool hasData = view.Snapshot != null;
                bool isSelected = hasData && IsSameSnapshot(view.Snapshot, _selectedSnapshot);
                bool missingSurvivor = hasData && view.Snapshot.HasMissingSurvivors();
                bool modMismatch = hasData && view.Snapshot.HasModMismatch();
                bool isLocked = hasData && view.Snapshot.isLocked;

                Color bg = GetCardBackgroundColor(view.Snapshot, isSelected);
                Color accent = GetCardAccentColor(view.Snapshot, missingSurvivor, modMismatch);
                Color borderColor = isSelected
                    ? (missingSurvivor ? UiFactory.AccentRed : (isLocked ? UiFactory.AccentAmber : UiFactory.AccentCyan))
                    : (missingSurvivor
                        ? new Color(0.88f, 0.28f, 0.32f, 0.50f)
                        : (isLocked ? new Color(0.98f, 0.78f, 0.22f, 0.65f) : new Color(1f, 1f, 1f, 0.12f)));

                if (view.Highlight != null)
                {
                    view.Highlight.SetBaseColors(bg, borderColor);
                }

                if (view.AccentStrip != null)
                {
                    view.AccentStrip.color = accent;
                }

                if (view.LockBadge != null)
                {
                    view.LockBadge.gameObject.SetActive(isLocked);
                }

                if (view.PortraitFrame != null && hasData)
                {
                    Color portraitBorder = missingSurvivor
                        ? UiFactory.AccentRed
                        : (isLocked ? UiFactory.AccentAmber : (isSelected ? UiFactory.AccentCyan : new Color(1f, 1f, 1f, 0.22f)));
                    var pOutline = view.PortraitFrame.GetComponent<Outline>();
                    if (pOutline != null)
                    {
                        pOutline.effectColor = portraitBorder;
                    }
                }
            }

            UpdateLeftPanelThemeColor();
        }

        private static bool IsSameSnapshot(CheckpointSnapshot a, CheckpointSnapshot b)
        {
            if (a == null || b == null) return false;
            return a.slotIndex == b.slotIndex &&
                   string.Equals(a.GetStorageBucket(), b.GetStorageBucket(), StringComparison.OrdinalIgnoreCase);
        }

        private void CreateEmptyNoticeCard()
        {
            var panel = UiFactory.CreatePanel("EmptyNotice", _cardsContainer, UiFactory.CardEmptyColor);
            var le = panel.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 76f;

            var txt = UiFactory.CreateText("NoticeText", panel.transform, CeniReloadStrings.Get("CENIRELOAD_UI_NO_SAVES"), 15f, UiFactory.TextMuted, TextAlignmentOptions.Center);
            UiFactory.StretchFull(txt.rectTransform, 14f, 10f);
            _spawnedCards.Add(panel.gameObject);
        }

        private MPButton CreateSlotCard(int slotNumber, CheckpointSnapshot snapshot)
        {
            bool hasData = snapshot != null;
            bool isSelected = hasData && IsSameSnapshot(snapshot, _selectedSnapshot);
            bool missingSurvivor = hasData && snapshot.HasMissingSurvivors();
            bool modMismatch = hasData && snapshot.HasModMismatch();
            bool isLocked = hasData && snapshot.isLocked;

            Color bg = GetCardBackgroundColor(snapshot, isSelected);
            Color accent = GetCardAccentColor(snapshot, missingSurvivor, modMismatch);
            Color borderColor = isSelected
                ? (missingSurvivor ? UiFactory.AccentRed : (isLocked ? UiFactory.AccentAmber : UiFactory.AccentCyan))
                : (missingSurvivor
                    ? new Color(0.88f, 0.28f, 0.32f, 0.50f)
                    : (isLocked ? new Color(0.98f, 0.78f, 0.22f, 0.65f) : new Color(1f, 1f, 1f, 0.12f)));

            var cardImg = UiFactory.CreatePanel($"CENIRELOAD_SlotCard_{slotNumber}", _cardsContainer, bg, borderColor);
            var cardOutline = cardImg.GetComponent<Outline>();
            var le = cardImg.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 84f;

            var strip = UiFactory.CreatePanel("AccentStrip", cardImg.transform, accent);
            strip.raycastTarget = false;
            strip.rectTransform.anchorMin = new Vector2(0f, 0f);
            strip.rectTransform.anchorMax = new Vector2(0f, 1f);
            strip.rectTransform.pivot = new Vector2(0f, 0.5f);
            strip.rectTransform.sizeDelta = new Vector2(6f, 0f);

            var btn = cardImg.gameObject.AddComponent<MPButton>();
            btn.targetGraphic = cardImg;
            btn.allowAllEventSystems = true;
            btn.requiredTopLayer = _modalLayerKey;
            btn.defaultFallbackButton = false;

            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.selectedColor = Color.white;
            colors.pressedColor = new Color(0.84f, 0.86f, 0.90f, 1f);
            colors.colorMultiplier = 1f;
            btn.colors = colors;

            var nav = btn.navigation;
            nav.mode = Navigation.Mode.Explicit;
            btn.navigation = nav;

            var highlight = cardImg.gameObject.AddComponent<VaultFocusHighlight>();
            highlight.Configure(cardImg, cardOutline, bg, borderColor, () =>
            {
                // Live in-place preview while navigating with D-pad/stick (never destroys the card!)
                SelectSnapshotInPlace(snapshot);
            });

            if (hasData)
            {
                var rightClick = cardImg.gameObject.AddComponent<VaultRightClickHandler>();
                rightClick.Initialize(() =>
                {
                    if (!CanHandleModalButtonClick()) return;
                    SelectSnapshotInPlace(snapshot);
                    ToggleLockOnSnapshot(snapshot);
                });
            }

            btn.onClick.AddListener(() =>
            {
                if (!CanHandleModalButtonClick()) return;
                SelectSnapshotInPlace(snapshot);

                // In Gamepad mode, pressing A on a slot card moves focus straight to LOAD CHECKPOINT (or DELETE SLOT)
                if (snapshot != null && IsGamepadActive())
                {
                    MPButton actionBtn = GetPrimaryActionButton();
                    if (actionBtn != null && actionBtn != btn)
                    {
                        ScheduleFocusNextFrame(actionBtn.gameObject);
                    }
                }
            });

            var autoScroll = cardImg.gameObject.AddComponent<VaultAutoScroll>();
            autoScroll.Initialize(_scrollRect, cardImg.rectTransform);

            Image portraitFrame = null;
            RawImage lockBadge = null;
            string slotHeader = CeniReloadStrings.Format("CENIRELOAD_UI_SLOT_LABEL", slotNumber);
            if (!hasData)
            {
                var top = UiFactory.CreateText("SlotTitle", cardImg.transform, $"{slotHeader} — {CeniReloadStrings.Get("CENIRELOAD_UI_SLOT_EMPTY")}", 15f, UiFactory.TextMuted, TextAlignmentOptions.Left, FontStyles.Bold);
                top.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                top.rectTransform.anchorMax = new Vector2(1f, 1f);
                top.rectTransform.offsetMin = new Vector2(18f, 2f);
                top.rectTransform.offsetMax = new Vector2(-14f, -8f);

                var hint = UiFactory.CreateText("SlotHint", cardImg.transform, CeniReloadStrings.Get("CENIRELOAD_UI_SLOT_EMPTY_HINT"), 12f, new Color(0.45f, 0.52f, 0.62f, 1f), TextAlignmentOptions.Left);
                hint.rectTransform.anchorMin = new Vector2(0f, 0f);
                hint.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                hint.rectTransform.offsetMin = new Vector2(18f, 8f);
                hint.rectTransform.offsetMax = new Vector2(-14f, 0f);
            }
            else
            {
                Texture portrait = missingSurvivor
                    ? PortraitCache.GetGrayPortrait(snapshot.survivorBodyName)
                    : PortraitCache.GetPortrait(snapshot.survivorBodyName);
                Color portraitBorder = missingSurvivor
                    ? UiFactory.AccentRed
                    : (isLocked ? UiFactory.AccentAmber : (isSelected ? UiFactory.AccentCyan : new Color(1f, 1f, 1f, 0.22f)));

                portraitFrame = UiFactory.CreatePortraitFrame("Portrait", cardImg.transform, portrait, portraitBorder);
                UiFactory.SetMissingMark(portraitFrame, missingSurvivor);
                var portRect = portraitFrame.rectTransform;
                portRect.anchorMin = new Vector2(0f, 0.5f);
                portRect.anchorMax = new Vector2(0f, 0.5f);
                portRect.pivot = new Vector2(0f, 0.5f);
                portRect.sizeDelta = new Vector2(56f, 56f);
                portRect.anchoredPosition = new Vector2(14f, 0f);

                string survName = CeniReloadStrings.LocalizeGameToken(snapshot.survivorDisplayToken, snapshot.survivorBodyName);
                string stageName = CeniReloadStrings.LocalizeGameToken(snapshot.stageDisplayToken, snapshot.stageSceneName);
                string diffName = CeniReloadStrings.LocalizeGameToken(snapshot.difficultyDisplayToken, snapshot.difficultyName);

                var topLeft = UiFactory.CreateText("TopLeft", cardImg.transform, $"{slotHeader}  •  {survName}", 14.5f, UiFactory.TextPrimary, TextAlignmentOptions.Left, FontStyles.Bold);
                topLeft.enableWordWrapping = false;
                topLeft.overflowMode = TextOverflowModes.Ellipsis;
                topLeft.rectTransform.anchorMin = new Vector2(0f, 0.62f);
                topLeft.rectTransform.anchorMax = new Vector2(0.72f, 1f);
                topLeft.rectTransform.offsetMin = new Vector2(80f, 0f);
                topLeft.rectTransform.offsetMax = new Vector2(-4f, -6f);

                var topRight = UiFactory.CreateText("TopRight", cardImg.transform, snapshot.FormatSavedDate(), 11.5f, UiFactory.TextMuted, TextAlignmentOptions.Right);
                topRight.enableWordWrapping = false;
                topRight.rectTransform.anchorMin = new Vector2(0.70f, 0.62f);
                topRight.rectTransform.anchorMax = new Vector2(1f, 1f);
                topRight.rectTransform.offsetMin = new Vector2(0f, 0f);
                topRight.rectTransform.offsetMax = new Vector2(-12f, -6f);

                string stageWord = CeniReloadStrings.Get("CENIRELOAD_UI_LABEL_STAGE");
                string midLine = missingSurvivor
                    ? $"<color=#ff5c5c><b>[{CeniReloadStrings.Get("CENIRELOAD_UI_MISSING_SURVIVOR_BADGE")}]</b></color>  {stageName} ({stageWord} {snapshot.stageClearCount + 1})"
                    : $"{stageName}  ({stageWord} {snapshot.stageClearCount + 1})";

                var mid = UiFactory.CreateText("Mid", cardImg.transform, midLine, 13.5f, UiFactory.AccentCyan, TextAlignmentOptions.Left);
                mid.enableWordWrapping = false;
                mid.overflowMode = TextOverflowModes.Ellipsis;
                mid.rectTransform.anchorMin = new Vector2(0f, 0.30f);
                mid.rectTransform.anchorMax = new Vector2(1f, 0.64f);
                mid.rectTransform.offsetMin = new Vector2(80f, 0f);
                mid.rectTransform.offsetMax = new Vector2(-46f, 0f);

                var bot = UiFactory.CreateText("Bot", cardImg.transform, $"{snapshot.FormatRunTime()}  |  {diffName}  |  {snapshot.GetTotalItemCount()} {CeniReloadStrings.Get("CENIRELOAD_UI_ITEMS_SHORT")}", 12f, UiFactory.TextMuted, TextAlignmentOptions.Left);
                bot.enableWordWrapping = false;
                bot.overflowMode = TextOverflowModes.Ellipsis;
                bot.rectTransform.anchorMin = new Vector2(0f, 0f);
                bot.rectTransform.anchorMax = new Vector2(1f, 0.32f);
                bot.rectTransform.offsetMin = new Vector2(80f, 6f);
                bot.rectTransform.offsetMax = new Vector2(-46f, 0f);

                // Glowing RoR2 Character-Select-style 2D Padlock badge in bottom-right of card
                lockBadge = UiFactory.CreatePadlockBadge("LockBadge", cardImg.transform, 30f);
                var lockRect = lockBadge.rectTransform;
                lockRect.anchorMin = new Vector2(1f, 0f);
                lockRect.anchorMax = new Vector2(1f, 0f);
                lockRect.pivot = new Vector2(1f, 0f);
                lockRect.anchoredPosition = new Vector2(-10f, 8f);
                lockBadge.gameObject.SetActive(isLocked);
            }

            _cardViews.Add(new SlotCardView
            {
                SlotNumber = slotNumber,
                Snapshot = snapshot,
                Button = btn,
                AccentStrip = strip,
                PortraitFrame = portraitFrame,
                LockBadge = lockBadge,
                Highlight = highlight
            });

            _spawnedCards.Add(cardImg.gameObject);
            return btn;
        }
    }
}
