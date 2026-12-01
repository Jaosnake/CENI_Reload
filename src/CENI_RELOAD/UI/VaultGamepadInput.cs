using System;
using RoR2.UI;
using UnityEngine;

namespace Jaosnake.CeniReload.UI
{
    internal static class VaultGamepadInput
    {
        internal static string GetGamepadVaultGlyph(MPEventSystem es)
        {
            if (es == null || es.currentInputSource != MPEventSystem.InputSource.Gamepad)
                return string.Empty;

            string hw = GetControllerHardwareName(es);

            if (hw.Contains("dualsense") || hw.Contains("ps5"))
                return "<sprite=\"tmpsprPS5GlyphsUnified\" name=\"texPS5GlyphsUnified_Triangle\"> ";
            if (hw.Contains("dualshock") || hw.Contains("ps4") || hw.Contains("playstation") || hw.Contains("sony"))
                return "<sprite=\"tmpsprPS4GlyphsUnified\" name=\"texPS4GlyphsUnified_1\"> ";
            if (IsSwitchController(hw))
                return "<sprite=\"tmpsprSwitchGlyphsUnified\" name=\"texSwitchGlyphsUnified_2\"> ";

            // Verified from RoR2.Glyphs.RegisterXboxController: element ID 9 (Y) => texXBoxOneGlyphs_11
            return "<sprite=\"tmpsprXboxOneGlyphs\" name=\"texXBoxOneGlyphs_11\"> ";
        }

        internal static string GetGamepadLockGlyph(MPEventSystem es)
        {
            if (es == null || es.currentInputSource != MPEventSystem.InputSource.Gamepad)
                return string.Empty;

            string hw = GetControllerHardwareName(es);

            if (hw.Contains("dualsense") || hw.Contains("ps5"))
                return "<sprite=\"tmpsprPS5GlyphsUnified\" name=\"texPS5GlyphsUnified_Square\"> ";
            if (hw.Contains("dualshock") || hw.Contains("ps4") || hw.Contains("playstation") || hw.Contains("sony"))
                return "<sprite=\"tmpsprPS4GlyphsUnified\" name=\"texPS4GlyphsUnified_3\"> ";
            if (IsSwitchController(hw))
                return "<sprite=\"tmpsprSwitchGlyphsUnified\" name=\"texSwitchGlyphsUnified_3\"> ";

            // Verified from RoR2.Glyphs.RegisterXboxController: element ID 8 (X) => texXBoxOneGlyphs_7
            return "<sprite=\"tmpsprXboxOneGlyphs\" name=\"texXBoxOneGlyphs_7\"> ";
        }

        // Same element IDs as RoR2.Glyphs: bottom / right face buttons (Switch: A is on the right).
        internal static string GetGamepadConfirmGlyph(MPEventSystem es) =>
            GetFaceGlyph(es, "Cross", "texPS4GlyphsUnified_0", "texSwitchGlyphsUnified_0", "texXBoxOneGlyphs_0");

        internal static string GetGamepadCancelGlyph(MPEventSystem es) =>
            GetFaceGlyph(es, "Circle", "texPS4GlyphsUnified_2", "texSwitchGlyphsUnified_1", "texXBoxOneGlyphs_1");

        private static string GetFaceGlyph(MPEventSystem es, string ps5, string ps4, string switchName, string xbox)
        {
            if (es == null || es.currentInputSource != MPEventSystem.InputSource.Gamepad)
                return string.Empty;

            string hw = GetControllerHardwareName(es);

            if (hw.Contains("dualsense") || hw.Contains("ps5"))
                return $"<sprite=\"tmpsprPS5GlyphsUnified\" name=\"texPS5GlyphsUnified_{ps5}\"> ";
            if (hw.Contains("dualshock") || hw.Contains("ps4") || hw.Contains("playstation") || hw.Contains("sony"))
                return $"<sprite=\"tmpsprPS4GlyphsUnified\" name=\"{ps4}\"> ";
            if (IsSwitchController(hw))
                return $"<sprite=\"tmpsprSwitchGlyphsUnified\" name=\"{switchName}\"> ";

            return $"<sprite=\"tmpsprXboxOneGlyphs\" name=\"{xbox}\"> ";
        }

        internal static bool IsGamepadLockButtonPressed(MPEventSystem activeEs)
        {
            bool hasRewiredJoystick = false;
            if (activeEs != null && activeEs.player != null)
            {
                // RewiredConsts.Action.UISubmitAlt = 31 (X on Xbox / Square on PS)
                if (activeEs.currentInputSource == MPEventSystem.InputSource.Gamepad &&
                    activeEs.player.GetButtonDown(31))
                {
                    return true;
                }

                if (activeEs.player.controllers != null)
                {
                    var joysticks = activeEs.player.controllers.Joysticks;
                    if (joysticks.Count > 0) hasRewiredJoystick = true;
                    for (int i = 0; i < joysticks.Count; i++)
                    {
                        if (IsJoystickLeftFaceButtonJustPressed(joysticks[i])) return true;
                    }
                }
            }

            if (Rewired.ReInput.isReady && Rewired.ReInput.controllers != null)
            {
                var allJoys = Rewired.ReInput.controllers.Joysticks;
                if (allJoys.Count > 0) hasRewiredJoystick = true;
                for (int i = 0; i < allJoys.Count; i++)
                {
                    if (IsJoystickLeftFaceButtonJustPressed(allJoys[i])) return true;
                }
            }

            // Only fall back to Unity legacy Input when Rewired has no joysticks (prevents 1-frame skew double-toggle!)
            return !hasRewiredJoystick && Input.GetKeyDown(KeyCode.JoystickButton2);
        }

        private static bool IsJoystickLeftFaceButtonJustPressed(Rewired.Joystick joy)
        {
            if (joy == null) return false;

            var templates = joy.Templates;
            if (templates != null)
            {
                for (int t = 0; t < templates.Count; t++)
                {
                    var tpl = templates[t];
                    if (tpl == null || tpl.elements == null) continue;
                    var elements = tpl.elements;
                    for (int e = 0; e < elements.Count; e++)
                    {
                        if (elements[e] is Rewired.IControllerTemplateButton tplBtn && tplBtn.exists && tplBtn.justPressed)
                        {
                            string desc = elements[e].descriptiveName ?? string.Empty;
                            if (desc.IndexOf("Action Top Row 1", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                desc.IndexOf("Action Left", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                desc.IndexOf("Left Face", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            string hw = $"{joy.name} {joy.hardwareName}".ToLowerInvariant();
            bool isSwitch = IsSwitchController(hw);
            if (isSwitch)
            {
                if (joy.GetButtonDownById(6)) return true;
            }
            else
            {
                // Verified from RoR2.Glyphs: Xbox X / PS4 Square / PS5 Square = element ID 8
                if (joy.GetButtonDownById(8)) return true;
            }

            var buttons = joy.Buttons;
            for (int b = 0; b < buttons.Count; b++)
            {
                var btn = buttons[b];
                if (btn == null || !btn.justPressed) continue;

                string elName = btn.elementIdentifier != null ? (btn.elementIdentifier.name ?? string.Empty) : string.Empty;
                int elId = btn.elementIdentifier != null ? btn.elementIdentifier.id : -1;

                if ((!isSwitch && elId == 8) ||
                    (isSwitch && elId == 6) ||
                    (!isSwitch && elName.Equals("X", StringComparison.OrdinalIgnoreCase)) ||
                    (isSwitch && elName.Equals("Y", StringComparison.OrdinalIgnoreCase)) ||
                    elName.Equals("Square", StringComparison.OrdinalIgnoreCase) ||
                    elName.Equals("Action Top Row 1", StringComparison.OrdinalIgnoreCase) ||
                    elName.Equals("Button X", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (b == 2 && IsGenericOrUnlabeledButton(elName))
                {
                    return true;
                }
            }

            return false;
        }

        internal static bool IsGamepadVaultShortcutPressed(MPEventSystem activeEs)
        {

            if (activeEs != null && activeEs.player != null && activeEs.player.controllers != null)
            {
                var joysticks = activeEs.player.controllers.Joysticks;
                for (int i = 0; i < joysticks.Count; i++)
                {
                    if (IsJoystickTopFaceButtonJustPressed(joysticks[i])) return true;
                }
            }

            var allEventSystems = MPEventSystem.readOnlyInstancesList;
            if (allEventSystems != null)
            {
                for (int e = 0; e < allEventSystems.Count; e++)
                {
                    var mpEs = allEventSystems[e];
                    if (mpEs == null || mpEs == activeEs || mpEs.player == null || mpEs.player.controllers == null) continue;
                    var joysticks = mpEs.player.controllers.Joysticks;
                    for (int i = 0; i < joysticks.Count; i++)
                    {
                        if (IsJoystickTopFaceButtonJustPressed(joysticks[i])) return true;
                    }
                }
            }

            if (Rewired.ReInput.isReady && Rewired.ReInput.controllers != null)
            {
                var allJoys = Rewired.ReInput.controllers.Joysticks;
                for (int i = 0; i < allJoys.Count; i++)
                {
                    if (IsJoystickTopFaceButtonJustPressed(allJoys[i])) return true;
                }
            }

            return Input.GetKeyDown(KeyCode.JoystickButton3);
        }

        private static bool IsJoystickTopFaceButtonJustPressed(Rewired.Joystick joy)
        {
            if (joy == null) return false;

            // 1. Universal Rewired Controller Templates (GamepadTemplate -> Action Top Row 2 = Y / Triangle / Switch X)
            var templates = joy.Templates;
            if (templates != null)
            {
                for (int t = 0; t < templates.Count; t++)
                {
                    var tpl = templates[t];
                    if (tpl == null || tpl.elements == null) continue;
                    var elements = tpl.elements;
                    for (int e = 0; e < elements.Count; e++)
                    {
                        if (elements[e] is Rewired.IControllerTemplateButton tplBtn && tplBtn.exists && tplBtn.justPressed)
                        {
                            string desc = elements[e].descriptiveName ?? string.Empty;
                            if (desc.IndexOf("Action Top Row 2", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                desc.IndexOf("Top Face", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            // 2. Verified RoR2 hardware element IDs: Switch/Pro uses ID 7; Xbox/PS4/PS5/Stadia use ID 9
            string hw = $"{joy.name} {joy.hardwareName}".ToLowerInvariant();
            bool isSwitch = IsSwitchController(hw);
            if (isSwitch)
            {
                if (joy.GetButtonDownById(7)) return true;
            }
            else
            {
                if (joy.GetButtonDownById(9)) return true;
            }

            // 3. Element name scan + safe generic button index 3 fallback (for DirectInput / 8BitDo / Steam Input virtual gamepads)
            var buttons = joy.Buttons;
            for (int b = 0; b < buttons.Count; b++)
            {
                var btn = buttons[b];
                if (btn == null || !btn.justPressed) continue;

                string elName = btn.elementIdentifier != null ? (btn.elementIdentifier.name ?? string.Empty) : string.Empty;
                int elId = btn.elementIdentifier != null ? btn.elementIdentifier.id : -1;

                if ((!isSwitch && elId == 9) ||
                    (isSwitch && elId == 7) ||
                    elName.Equals("Y", StringComparison.OrdinalIgnoreCase) ||
                    elName.Equals("Triangle", StringComparison.OrdinalIgnoreCase) ||
                    elName.Equals("Action Top Row 2", StringComparison.OrdinalIgnoreCase) ||
                    elName.Equals("Button Y", StringComparison.OrdinalIgnoreCase) ||
                    elName.Equals("Face Button Top", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (b == 3 && IsGenericOrUnlabeledButton(elName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsGenericOrUnlabeledButton(string elementName)
        {
            return string.IsNullOrWhiteSpace(elementName) ||
                elementName.Trim().StartsWith("Button ", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsSwitchController(string hardwareName)
        {
            return hardwareName.Contains("switch") || hardwareName.Contains("pro controller") || hardwareName.Contains("joy-con");
        }

        private static string GetControllerHardwareName(MPEventSystem es)
        {
            string hw = string.Empty;
            var controllers = es.player?.controllers;
            var lastCtrl = controllers?.GetLastActiveController();
            if (lastCtrl != null && lastCtrl.type == Rewired.ControllerType.Joystick)
            {
                hw = $"{lastCtrl.name} {lastCtrl.hardwareName}".ToLowerInvariant();
            }
            else if (controllers != null && controllers.Joysticks != null && controllers.Joysticks.Count > 0)
            {
                var firstJoy = controllers.Joysticks[0];
                if (firstJoy != null)
                {
                    hw = $"{firstJoy.name} {firstJoy.hardwareName}".ToLowerInvariant();
                }
            }
            return hw;
        }
    }
}
