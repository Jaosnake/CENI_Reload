using System.Collections;
using System.Collections.Generic;
using RoR2;
using RoR2.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jaosnake.CeniReload.UI
{
    public partial class CeniReloadVaultController
    {
        private MPEventSystem.InputSource _lastInputSource;
        private bool _hasLastInputSource;
        private Coroutine _focusCoroutine;

        private MPEventSystem ResolveActiveEventSystem()
        {
            if (_lobby != null)
            {
                var loc = _lobby.GetComponent<MPEventSystemLocator>();
                if (loc != null && loc.eventSystem != null)
                {
                    return loc.eventSystem;
                }
            }
            return MPEventSystemManager.primaryEventSystem ?? MPEventSystemManager.combinedEventSystem;
        }

        private bool IsGamepadActive(MPEventSystem es = null)
        {
            var activeEs = es ?? ResolveActiveEventSystem();
            return activeEs != null && activeEs.currentInputSource == MPEventSystem.InputSource.Gamepad;
        }

        private bool IsLobbyBlockedByOverlay()
        {
            if (PauseScreenController.instancesList != null && PauseScreenController.instancesList.Count > 0)
                return true;
            if (SimpleDialogBox.instancesList != null && SimpleDialogBox.instancesList.Count > 0)
                return true;

            UILayerKey lobbyLayer = _triggerButton != null ? _triggerButton.requiredTopLayer : null;
            if (lobbyLayer != null && lobbyLayer.isActiveAndEnabled && !lobbyLayer.representsTopLayer)
            {
                return true;
            }
            return false;
        }

        private void LogLobbyGamepadDiagnostics(MPEventSystem es)
        {
            try
            {
                string joyInfo = "none";
                if (es != null && es.player != null && es.player.controllers != null && es.player.controllers.Joysticks.Count > 0)
                {
                    var j = es.player.controllers.Joysticks[0];
                    if (j != null)
                    {
                        joyInfo = $"(buttons={j.buttonCount}, templates={j.templateCount})";
                    }
                }
                else if (Rewired.ReInput.isReady && Rewired.ReInput.controllers != null && Rewired.ReInput.controllers.Joysticks.Count > 0)
                {
                    var j = Rewired.ReInput.controllers.Joysticks[0];
                    if (j != null)
                    {
                        joyInfo = $"global (buttons={j.buttonCount}, templates={j.templateCount})";
                    }
                }

                UILayerKey lobbyLayer = _triggerButton != null ? _triggerButton.requiredTopLayer : null;
                string layerInfo = lobbyLayer != null
                    ? $"(active={lobbyLayer.isActiveAndEnabled}, top={lobbyLayer.representsTopLayer})"
                    : "null";
                CeniReloadPlugin.Log?.LogInfo($"Lobby gamepad ready: joystick={joyInfo}, lobbyLayer={layerInfo}");
            }
            catch
            {
                // Ignore non-critical diagnostics failures
            }
        }

        private MPButton GetPrimaryActionButton()
        {
            if (_loadButton != null && _loadButton.gameObject.activeInHierarchy && _loadButton.interactable)
                return _loadButton;
            if (_deleteConfirmBar != null && _deleteConfirmBar.activeSelf && _confirmNoButton != null && _confirmNoButton.interactable)
                return _confirmNoButton;
            if (_deleteButton != null && _deleteButton.gameObject.activeInHierarchy && _deleteButton.interactable)
                return _deleteButton;
            return _closeButton;
        }

        private MPButton GetSelectedOrFirstCardButton()
        {
            MPButton first = null;
            for (int i = 0; i < _cardViews.Count; i++)
            {
                var v = _cardViews[i];
                if (v == null || v.Button == null || !v.Button.gameObject.activeInHierarchy) continue;
                if (first == null) first = v.Button;
                if (v.Snapshot != null && IsSameSnapshot(v.Snapshot, _selectedSnapshot))
                {
                    return v.Button;
                }
            }
            return first;
        }

        private void FocusDefaultModalControl()
        {
            if (_notice != null && _notice.IsOpen) { SetSelectedGameObject(_notice.Confirm.gameObject); return; }
            MPButton target = GetSelectedOrFirstCardButton() ?? GetPrimaryActionButton() ?? _closeButton;
            if (target != null && target.gameObject.activeInHierarchy)
            {
                SetSelectedGameObject(target.gameObject);
            }
        }

        private void WireModalNavigation()
        {
            if (_notice != null && _notice.IsOpen) return;
            MPButton selectedCard = GetSelectedOrFirstCardButton();
            MPButton rightAction = GetPrimaryActionButton();

            bool loadActive = _loadButton != null && _loadButton.gameObject.activeInHierarchy && _loadButton.interactable;
            bool deleteActive = _deleteButton != null && _deleteButton.gameObject.activeInHierarchy && _deleteButton.interactable;
            bool confirmActive = _deleteConfirmBar != null && _deleteConfirmBar.activeSelf;

            // Left column: slot cards
            for (int i = 0; i < _cardViews.Count; i++)
            {
                var btn = _cardViews[i]?.Button;
                if (btn == null) continue;

                MPButton prev = i > 0 ? _cardViews[i - 1]?.Button : _filterButton;
                MPButton next = (i + 1) < _cardViews.Count ? _cardViews[i + 1]?.Button : null;

                SetExplicitNavigation(btn, prev, next, null, rightAction);
            }

            // Header bar: Filter <-> Close
            SetExplicitNavigation(_filterButton, null, selectedCard ?? rightAction, null, _closeButton);
            SetExplicitNavigation(_closeButton, null, rightAction ?? selectedCard, _filterButton, null);

            // Right inspector: Load, Delete / Confirm Yes & No
            MPButton belowLoad = confirmActive
                ? _confirmNoButton
                : (deleteActive ? _deleteButton : null);

            if (_loadButton != null)
            {
                SetExplicitNavigation(_loadButton, _closeButton, belowLoad, selectedCard ?? _filterButton, null);
            }

            if (_deleteButton != null)
            {
                SetExplicitNavigation(_deleteButton, loadActive ? _loadButton : _closeButton, null, selectedCard ?? _filterButton, null);
            }

            if (_confirmYesButton != null)
            {
                SetExplicitNavigation(_confirmYesButton, loadActive ? _loadButton : _closeButton, null, selectedCard ?? _filterButton, _confirmNoButton);
            }

            if (_confirmNoButton != null)
            {
                SetExplicitNavigation(_confirmNoButton, loadActive ? _loadButton : _closeButton, null, _confirmYesButton, null);
            }
            var utilities = new List<MPButton>();
            foreach (var button in new[] { _backupButton, _reportButton, _cancelPreparedButton, _loadButton, _deleteButton })
                if (button != null && button.gameObject.activeInHierarchy && button.interactable) utilities.Add(button);
            for (int i = 0; i < utilities.Count; i++)
                SetExplicitNavigation(utilities[i], i == 0 ? _closeButton : utilities[i - 1],
                    i + 1 < utilities.Count ? utilities[i + 1] : _closeButton, selectedCard ?? _filterButton, null);
            if (confirmActive)
            {
                SetExplicitNavigation(_loadButton, _reportButton, _confirmNoButton, selectedCard, null);
                SetExplicitNavigation(_confirmNoButton, _loadButton, _closeButton, _confirmYesButton, null);
            }
        }

        private static void SetExplicitNavigation(Selectable target, Selectable up, Selectable down, Selectable left, Selectable right)
        {
            if (target == null) return;
            var nav = target.navigation;
            nav.mode = Navigation.Mode.Explicit;
            nav.selectOnUp = up;
            nav.selectOnDown = down;
            nav.selectOnLeft = left;
            nav.selectOnRight = right;
            target.navigation = nav;
        }

        private void ScheduleFocusNextFrame(GameObject target)
        {
            if (target == null) return;
            if (!isActiveAndEnabled || _modalRoot == null || !_modalRoot.activeInHierarchy)
            {
                SetSelectedGameObject(target);
                return;
            }

            if (_focusCoroutine != null)
            {
                StopCoroutine(_focusCoroutine);
            }
            _focusCoroutine = StartCoroutine(EnsureFocusNextFrame(target));
        }

        private IEnumerator EnsureFocusNextFrame(GameObject target)
        {
            yield return null;
            _focusCoroutine = null;
            if (target != null && target.activeInHierarchy && _modalRoot != null && _modalRoot.activeInHierarchy)
            {
                SetSelectedGameObject(target);
            }
        }

        private void SetSelectedGameObject(GameObject target)
        {
            if (target == null) return;
            EventSystem es = ResolveActiveEventSystem();
            if (es == null) es = EventSystem.current;
            if (es != null)
            {
                es.SetSelectedGameObject(target);
            }
        }
    }
}
