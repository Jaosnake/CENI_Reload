using Jaosnake.CeniReload.Core;
using Jaosnake.CeniReload.Localization;
using RoR2;
using RoR2.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Jaosnake.CeniReload.UI
{
    public partial class CeniReloadVaultController
    {
        // Focus outlines can extend 3 units outside each button. Leave 3 units clear between them.
        private const float InspectorActionGap = 9f;

        private void BuildVaultModal()
        {
            var rootCanvas = ResolveHostCanvas();
            Transform hostParent = rootCanvas != null
                ? rootCanvas.transform
                : (_isMainMenuMode ? _mainMenu.transform : _lobby.transform);

            var backdrop = UiFactory.CreatePanel("CENIRELOAD_VaultModalBackdrop", hostParent, UiFactory.BackdropColor);
            UiFactory.StretchFull(backdrop.rectTransform);
            _modalRoot = backdrop.gameObject;

            // Keep inactive while attaching MPEventSystemProvider, UILayerKey, and child MPButtons
            _modalRoot.SetActive(false);

            _modalEventSystemProvider = _modalRoot.AddComponent<MPEventSystemProvider>();
            _modalEventSystemProvider.fallBackToMainEventSystem = true;
            var initialEs = ResolveActiveEventSystem();
            if (initialEs != null)
            {
                _modalEventSystemProvider.eventSystem = initialEs;
            }

            _modalLayer = ScriptableObject.CreateInstance<RoR2.UILayer>();
            _modalLayer.priority = 100;

            _modalLayerKey = _modalRoot.AddComponent<UILayerKey>();
            _modalLayerKey.layer = _modalLayer;
            if (_modalLayerKey.onBeginRepresentTopLayer == null)
                _modalLayerKey.onBeginRepresentTopLayer = new UnityEvent();
            if (_modalLayerKey.onEndRepresentTopLayer == null)
                _modalLayerKey.onEndRepresentTopLayer = new UnityEvent();
            _modalLayerKey.enabled = false;

            var window = UiFactory.CreatePanel("CENIRELOAD_VaultWindow", backdrop.transform, UiFactory.PanelBgColor, UiFactory.AccentCyan);
            var winRect = window.rectTransform;
            winRect.anchorMin = new Vector2(0.5f, 0.5f);
            winRect.anchorMax = new Vector2(0.5f, 0.5f);
            winRect.pivot = new Vector2(0.5f, 0.5f);
            winRect.sizeDelta = new Vector2(960f, 620f);

            var header = UiFactory.CreatePanel("HeaderBar", window.transform, new Color(0.04f, 0.07f, 0.12f, 1f));
            var headerRect = header.rectTransform;
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.sizeDelta = new Vector2(0f, 82f);

            _titleText = UiFactory.CreateText("Title", header.transform, CeniReloadStrings.Get("CENIRELOAD_UI_TITLE"), 22f, UiFactory.AccentCyan, TextAlignmentOptions.Left, FontStyles.Bold);
            _titleText.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            _titleText.rectTransform.anchorMax = new Vector2(0.58f, 1f);
            _titleText.rectTransform.offsetMin = new Vector2(24f, 2f);
            _titleText.rectTransform.offsetMax = new Vector2(0f, -8f);

            _subtitleText = UiFactory.CreateText("Subtitle", header.transform, CeniReloadStrings.Get("CENIRELOAD_UI_SUBTITLE"), 14f, UiFactory.TextMuted, TextAlignmentOptions.Left);
            _subtitleText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _subtitleText.rectTransform.anchorMax = new Vector2(0.58f, 0.5f);
            _subtitleText.rectTransform.offsetMin = new Vector2(24f, 8f);
            _subtitleText.rectTransform.offsetMax = new Vector2(0f, 0f);

            _filterButton = UiFactory.CreateButton(
                "FilterButton",
                header.transform,
                "",
                new Color(0.12f, 0.20f, 0.32f, 1f),
                UiFactory.TextPrimary,
                14f,
                ToggleFilterMode,
                out _filterButtonLabel,
                _modalLayerKey
            );
            var filterRect = _filterButton.GetComponent<RectTransform>();
            filterRect.anchorMin = new Vector2(1f, 0.5f);
            filterRect.anchorMax = new Vector2(1f, 0.5f);
            filterRect.pivot = new Vector2(1f, 0.5f);
            filterRect.sizeDelta = new Vector2(240f, 38f);
            filterRect.anchoredPosition = new Vector2(-126f, 0f);

            _closeButton = UiFactory.CreateButton(
                "CloseButton",
                header.transform,
                CeniReloadStrings.Get("CENIRELOAD_UI_CLOSE"),
                new Color(0.32f, 0.14f, 0.18f, 1f),
                UiFactory.TextPrimary,
                15f,
                OnClickCloseModal,
                out _closeButtonLabel,
                _modalLayerKey
            );
            var closeRect = _closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1f, 0.5f);
            closeRect.anchorMax = new Vector2(1f, 0.5f);
            closeRect.pivot = new Vector2(1f, 0.5f);
            closeRect.sizeDelta = new Vector2(96f, 38f);
            closeRect.anchoredPosition = new Vector2(-20f, 0f);

            var leftPanel = UiFactory.CreatePanel("LeftSlotList", window.transform, UiFactory.SubPanelBgColor);
            _leftPanelImage = leftPanel;
            _leftPanelRect = leftPanel.rectTransform;
            _leftPanelRect.anchorMin = new Vector2(0f, 0f);
            _leftPanelRect.anchorMax = new Vector2(0.54f, 1f);
            _leftPanelRect.offsetMin = new Vector2(20f, 40f);
            _leftPanelRect.offsetMax = new Vector2(-10f, -98f);

            _scrollRect = leftPanel.gameObject.AddComponent<ScrollRect>();
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.scrollSensitivity = 28f;

            var viewport = UiFactory.CreateRect("Viewport", leftPanel.transform);
            UiFactory.StretchFull(viewport, 8f, 8f);
            var maskImg = viewport.gameObject.AddComponent<Image>();
            maskImg.color = new Color(1f, 1f, 1f, 0.01f);
            var mask = viewport.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var content = UiFactory.CreateRect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = new Vector2(0f, 0f);

            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.padding = new RectOffset(4, 4, 4, 4);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = content.gameObject.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _scrollRect.viewport = viewport;
            _scrollRect.content = content;
            _cardsContainer = content;

            var rightPanel = UiFactory.CreatePanel("RightInspector", window.transform, UiFactory.SubPanelBgColor);
            _rightPanelRect = rightPanel.rectTransform;
            _rightPanelRect.anchorMin = new Vector2(0.54f, 0f);
            _rightPanelRect.anchorMax = new Vector2(1f, 1f);
            _rightPanelRect.offsetMin = new Vector2(10f, 40f);
            _rightPanelRect.offsetMax = new Vector2(-20f, -98f);

            _inspectorPortraitFrame = UiFactory.CreatePortraitFrame("InspectorPortrait", rightPanel.transform, null, UiFactory.AccentCyan);
            var inspPortRect = _inspectorPortraitFrame.rectTransform;
            inspPortRect.anchorMin = new Vector2(0f, 1f);
            inspPortRect.anchorMax = new Vector2(0f, 1f);
            inspPortRect.pivot = new Vector2(0f, 1f);
            inspPortRect.sizeDelta = new Vector2(48f, 48f);
            inspPortRect.anchoredPosition = new Vector2(18f, -14f);

            _inspectorLockBadge = UiFactory.CreatePadlockBadge("InspectorLockBadge", rightPanel.transform, 34f);
            var inspLockRect = _inspectorLockBadge.rectTransform;
            inspLockRect.anchorMin = new Vector2(1f, 1f);
            inspLockRect.anchorMax = new Vector2(1f, 1f);
            inspLockRect.pivot = new Vector2(1f, 1f);
            inspLockRect.anchoredPosition = new Vector2(-16f, -20f);
            _inspectorLockBadge.gameObject.SetActive(false);

            _inspectorTitle = UiFactory.CreateText("InspectorTitle", rightPanel.transform, "", 19f, UiFactory.AccentCyan, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            _inspectorTitle.enableAutoSizing = true;
            _inspectorTitle.fontSizeMin = 13f;
            _inspectorTitle.fontSizeMax = 19f;
            _inspectorTitle.rectTransform.anchorMin = new Vector2(0f, 1f);
            _inspectorTitle.rectTransform.anchorMax = new Vector2(1f, 1f);
            _inspectorTitle.rectTransform.pivot = new Vector2(0f, 1f);
            _inspectorTitle.rectTransform.offsetMin = new Vector2(76f, -62f);
            _inspectorTitle.rectTransform.offsetMax = new Vector2(-18f, -14f);

            _inspectorBody = UiFactory.CreateText("InspectorBody", rightPanel.transform, "", 14.5f, UiFactory.TextPrimary, TextAlignmentOptions.TopLeft);
            _inspectorBody.rectTransform.anchorMin = new Vector2(0f, 0f);
            _inspectorBody.rectTransform.anchorMax = new Vector2(1f, 1f);
            _inspectorBody.rectTransform.offsetMin = new Vector2(18f, 256f);
            _inspectorBody.rectTransform.offsetMax = new Vector2(-18f, -72f);

            var inspectorViewport = UiFactory.CreateRect("InspectorViewport", rightPanel.transform);
            inspectorViewport.anchorMin = Vector2.zero; inspectorViewport.anchorMax = Vector2.one;
            inspectorViewport.offsetMax = new Vector2(-18f, -72f);
            var inspectorBackground = inspectorViewport.gameObject.AddComponent<Image>(); inspectorBackground.color = new Color(0f, 0f, 0f, 0.01f);
            inspectorViewport.gameObject.AddComponent<RectMask2D>();
            _inspectorBody.transform.SetParent(inspectorViewport, false);
            _inspectorBody.rectTransform.anchorMin = new Vector2(0f, 1f); _inspectorBody.rectTransform.anchorMax = Vector2.one;
            _inspectorBody.rectTransform.pivot = new Vector2(0.5f, 1f); _inspectorBody.rectTransform.offsetMin = Vector2.zero; _inspectorBody.rectTransform.offsetMax = Vector2.zero;
            _inspectorScroll = inspectorViewport.gameObject.AddComponent<ScrollRect>();
            _inspectorScroll.content = _inspectorBody.rectTransform; _inspectorScroll.viewport = inspectorViewport;
            _inspectorScroll.horizontal = false; _inspectorScroll.movementType = ScrollRect.MovementType.Clamped; _inspectorScroll.scrollSensitivity = 25f;

            _inspectorModStatus = UiFactory.CreateText("ModStatus", rightPanel.transform, "", 13f, UiFactory.AccentGreen, TextAlignmentOptions.Left, FontStyles.Italic);
            _inspectorModStatus.enableAutoSizing = true;
            _inspectorModStatus.fontSizeMin = 10.5f;
            _inspectorModStatus.fontSizeMax = 13.5f;
            _loadButton = UiFactory.CreateButton(
                "LoadCheckpointButton",
                rightPanel.transform,
                CeniReloadStrings.Get("CENIRELOAD_UI_BTN_LOAD"),
                new Color(0.10f, 0.45f, 0.62f, 1f),
                Color.white,
                16f,
                OnClickLoadSelected,
                out _loadButtonLabel,
                _modalLayerKey
            );
            _deleteButton = UiFactory.CreateButton(
                "DeleteSlotButton",
                rightPanel.transform,
                CeniReloadStrings.Get("CENIRELOAD_UI_BTN_DELETE"),
                new Color(0.45f, 0.14f, 0.18f, 1f),
                Color.white,
                14f,
                OnClickRequestDelete,
                out _deleteButtonLabel,
                _modalLayerKey
            );
            _backupButton = UiFactory.CreateButton("PreviousBackup", rightPanel.transform, "", new Color(0.20f, 0.30f, 0.40f, 1f), Color.white, 12f,
                OnClickBackup, out _backupLabel, _modalLayerKey);
            _reportButton = UiFactory.CreateButton("LastRestoreReport", rightPanel.transform, "", new Color(0.20f, 0.30f, 0.40f, 1f), Color.white, 12f,
                OnClickLastReport, out _reportLabel, _modalLayerKey);
            _cancelPreparedButton = UiFactory.CreateButton("CancelPreparedCheckpoint", rightPanel.transform, "", new Color(0.40f, 0.22f, 0.14f, 1f), Color.white, 12f,
                () => { if (!CanHandleModalButtonClick()) return; SnapshotRestore.CancelPrepared(); UpdateInspectorPanel(); }, out _cancelPreparedLabel, _modalLayerKey);
            // Delete and its confirmation replace each other in the same row.
            const float deleteRowBottom = 14f;
            const float deleteRowHeight = 40f;
            float rowTop = PlaceInspectorRow((RectTransform)_deleteButton.transform, deleteRowBottom, deleteRowHeight);
            rowTop = PlaceInspectorRow((RectTransform)_loadButton.transform, rowTop + InspectorActionGap, 44f);
            rowTop = PlaceInspectorRow((RectTransform)_cancelPreparedButton.transform, rowTop + InspectorActionGap, 28f);
            rowTop = PlaceInspectorRow((RectTransform)_reportButton.transform, rowTop + InspectorActionGap, 28f);
            rowTop = PlaceInspectorRow((RectTransform)_backupButton.transform, rowTop + InspectorActionGap, 28f);

            float statusTop = PlaceInspectorRow(_inspectorModStatus.rectTransform, rowTop + 8f, 50f);
            inspectorViewport.offsetMin = new Vector2(18f, statusTop + 4f);

            var confirmPanel = UiFactory.CreatePanel("DeleteConfirmBar", rightPanel.transform, new Color(0.28f, 0.08f, 0.10f, 1f), UiFactory.AccentRed);
            PlaceInspectorRow(confirmPanel.rectTransform, deleteRowBottom, deleteRowHeight);
            _deleteConfirmBar = confirmPanel.gameObject;

            _confirmPromptText = UiFactory.CreateText("ConfirmText", confirmPanel.transform, CeniReloadStrings.Get("CENIRELOAD_UI_CONFIRM_DELETE"), 13f, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            _confirmPromptText.rectTransform.anchorMin = new Vector2(0f, 0f);
            _confirmPromptText.rectTransform.anchorMax = new Vector2(0.46f, 1f);
            _confirmPromptText.rectTransform.offsetMin = new Vector2(10f, 2f);
            _confirmPromptText.rectTransform.offsetMax = new Vector2(0f, -2f);

            _confirmYesButton = UiFactory.CreateButton(
                "ConfirmYes",
                confirmPanel.transform,
                CeniReloadStrings.Get("CENIRELOAD_UI_BTN_CONFIRM_YES"),
                UiFactory.AccentRed,
                Color.white,
                12f,
                OnConfirmDeleteSelected,
                out _confirmYesLabel,
                _modalLayerKey
            );
            var yesRect = _confirmYesButton.GetComponent<RectTransform>();
            yesRect.anchorMin = new Vector2(0.47f, 0.12f);
            yesRect.anchorMax = new Vector2(0.74f, 0.88f);
            yesRect.offsetMin = Vector2.zero;
            yesRect.offsetMax = new Vector2(-InspectorActionGap / 2f, 0f);

            _confirmNoButton = UiFactory.CreateButton(
                "ConfirmNo",
                confirmPanel.transform,
                CeniReloadStrings.Get("CENIRELOAD_UI_BTN_CONFIRM_NO"),
                new Color(0.22f, 0.26f, 0.34f, 1f),
                Color.white,
                12f,
                OnClickCancelDelete,
                out _confirmNoLabel,
                _modalLayerKey
            );
            var noRect = _confirmNoButton.GetComponent<RectTransform>();
            noRect.anchorMin = new Vector2(0.74f, 0.12f);
            noRect.anchorMax = new Vector2(0.98f, 0.88f);
            noRect.offsetMin = new Vector2(InspectorActionGap / 2f, 0f);
            noRect.offsetMax = Vector2.zero;

            _deleteConfirmBar.SetActive(false);

            var allLockedPanel = UiFactory.CreatePanel("AllLockedWarningBanner", window.transform, new Color(0.32f, 0.08f, 0.10f, 0.98f), UiFactory.AccentAmber);
            var warnRect = allLockedPanel.rectTransform;
            warnRect.anchorMin = new Vector2(0f, 0f);
            warnRect.anchorMax = new Vector2(1f, 0f);
            warnRect.pivot = new Vector2(0.5f, 0f);
            warnRect.sizeDelta = new Vector2(-40f, 32f);
            warnRect.anchoredPosition = new Vector2(0f, 34f);
            _allLockedWarningBanner = allLockedPanel.gameObject;

            _allLockedWarningText = UiFactory.CreateText(
                "AllLockedWarningText",
                allLockedPanel.transform,
                "",
                12.5f,
                new Color(1.0f, 0.88f, 0.32f, 1f),
                TextAlignmentOptions.Center,
                FontStyles.Bold
            );
            _allLockedWarningText.enableAutoSizing = true;
            _allLockedWarningText.fontSizeMin = 10f;
            _allLockedWarningText.fontSizeMax = 13f;
            UiFactory.StretchFull(_allLockedWarningText.rectTransform, 12f, 3f);
            _allLockedWarningBanner.SetActive(false);

            var footerBar = UiFactory.CreatePanel("FooterHintBar", window.transform, new Color(0.04f, 0.06f, 0.11f, 0.96f));
            var footerRect = footerBar.rectTransform;
            footerRect.anchorMin = new Vector2(0f, 0f);
            footerRect.anchorMax = new Vector2(1f, 0f);
            footerRect.pivot = new Vector2(0.5f, 0f);
            footerRect.sizeDelta = new Vector2(0f, 28f);

            _footerHintText = UiFactory.CreateText(
                "FooterHintText",
                footerBar.transform,
                CeniReloadStrings.Get("CENIRELOAD_UI_HINT_CLOSE"),
                12f,
                UiFactory.TextMuted,
                TextAlignmentOptions.Center
            );
            UiFactory.StretchFull(_footerHintText.rectTransform, 16f, 2f);
            SyncFooterSpriteAsset();
            _notice = new VaultNoticePanel(_modalRoot.transform, _modalLayerKey);
        }

        private static float PlaceInspectorRow(RectTransform rect, float bottom, float height)
        {
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(-36f, height);
            rect.anchoredPosition = new Vector2(0f, bottom);
            return bottom + height;
        }

        private void SyncFooterSpriteAsset()
        {
            if (_footerHintText == null) return;
            TextMeshProUGUI sourceTmp = null;
            if (_lobby != null && _lobby.readyButton != null)
            {
                sourceTmp = _lobby.readyButton.GetComponentInChildren<TextMeshProUGUI>(true);
            }
            else if (_mainMenu != null && _mainMenu.singlePlayerButton != null)
            {
                sourceTmp = _mainMenu.singlePlayerButton.GetComponentInChildren<TextMeshProUGUI>(true);
            }
            if (sourceTmp != null)
            {
                if (sourceTmp.font != null) _footerHintText.font = sourceTmp.font;
                if (sourceTmp.spriteAsset != null) _footerHintText.spriteAsset = sourceTmp.spriteAsset;
            }
        }
    }
}
