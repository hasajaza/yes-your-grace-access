using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AC;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Game;
using YesYourGraceAccess.Nav;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Debugging
{
    /// <summary>
    /// Debug dump (Ctrl+Shift+D), the one-time report of Adventure Creator settings and menus that cannot be read
    /// from code (they live in the game's data), and the check that mod keys do not trigger game inputs.
    /// </summary>
    internal static class Diagnostics
    {
        // Input button names Adventure Creator reads (from AC/PlayerInput.cs and others), plus Unity defaults.
        private static readonly string[] InputNames =
        {
            "InteractionA", "InteractionB", "SkipSpeech", "EndCutscene", "EndConversation", "Menu", "ToggleCursor",
            "FlashHotspots", "DefaultInteraction", "CycleCursors", "CycleCursorsBack", "CycleHotspotsLeft", "CycleHotspotsRight",
            "CycleInteractionsLeft", "CycleInteractionsRight", "Icon_Walk", "Run", "ToggleRun", "Jump", "RotateMoveable",
            "RotateMoveableToggle", "ThrowMoveable", "DialogueOption1", "DialogueOption2", "DialogueOption3", "DialogueOption4",
            "DialogueOption5", "DialogueOption6", "DialogueOption7", "DialogueOption8", "DialogueOption9",
            "Fire1", "Fire2", "Fire3", "Submit", "Cancel"
        };
        private static readonly HashSet<string> _undefined = new HashSet<string>();
        private static readonly HashSet<string> _reportedConflicts = new HashSet<string>();
        private static bool _reportedSettings;

        private static bool ButtonDown(string name)
        {
            if (_undefined.Contains(name)) return false;
            try { return Input.GetButtonDown(name); }
            catch { _undefined.Add(name); return false; }
        }

        /// <summary>Logs (once per pair) when a mod key press is also seen by the game as one of its input buttons.</summary>
        public static void CheckConflicts(string modKey)
        {
            if (!ModConfig.LogKeyConflicts.Value) return;
            var names = new List<string>(InputNames);
            Safe.Run("CheckConflicts.menus", () =>
            {
                if (KickStarter.playerMenus == null) return;
                foreach (var m in PlayerMenus.GetMenus(true))
                    if (m != null && m.appearType == AppearType.OnInputKey && !string.IsNullOrEmpty(m.toggleKey)) names.Add(m.toggleKey);
            });
            foreach (string n in names)
            {
                if (n == "Submit" || n == "Cancel") continue; // expected: Unity's own UI navigation, taken over by the mod
                // Fire1-3 (Left Ctrl, Alt, Shift and the mouse buttons) are read by neither the game nor Adventure
                // Creator; Enter with a screen reader's modifier only looked like a conflict.
                if (n == "Fire1" || n == "Fire2" || n == "Fire3") continue;
                if (!ButtonDown(n)) continue;
                string key = modKey + "|" + n;
                if (_reportedConflicts.Contains(key)) continue;
                _reportedConflicts.Add(key);
                Log.Warn("Key conflict: the mod key '" + modKey + "' (" + ModConfig.Key(modKey) + ") also triggers the game input '" + n + "'. Change it in the config file.");
            }
        }

        /// <summary>Writes AC settings and the menu list to the log once, so data-only facts can be checked.</summary>
        public static void ReportSettingsOnce()
        {
            if (_reportedSettings || !GameData.AcReady || KickStarter.settingsManager == null || KickStarter.playerMenus == null) return;
            _reportedSettings = true;
            Safe.Run("ReportSettings", () =>
            {
                var s = KickStarter.settingsManager;
                Log.Info("AC settings: movementMethod=" + s.movementMethod + ", inputMethod=" + s.inputMethod + ", interactionMethod=" + s.interactionMethod + ", hotspotDetection=" + s.hotspotDetection);
                if (KickStarter.speechManager != null)
                    Log.Info("AC speech: allowSpeechSkipping=" + KickStarter.speechManager.allowSpeechSkipping + ", allowGameplaySpeechSkipping=" + KickStarter.speechManager.allowGameplaySpeechSkipping + ", displayForever=" + KickStarter.speechManager.displayForever + ", canSkipWithMouseClicks=" + KickStarter.speechManager.canSkipWithMouseClicks);
                var sb = new StringBuilder("AC menus: ");
                foreach (var m in PlayerMenus.GetMenus(true))
                {
                    if (m == null) continue;
                    sb.Append("'").Append(m.title).Append("' (").Append(m.menuSource).Append(", ").Append(m.appearType);
                    if (!string.IsNullOrEmpty(m.toggleKey)) sb.Append(", key ").Append(m.toggleKey);
                    sb.Append("); ");
                }
                Log.Info(sb.ToString());
                var defined = new List<string>();
                foreach (string n in InputNames) { ButtonDown(n); if (!_undefined.Contains(n)) defined.Add(n); }
                Log.Info("Input buttons defined in the game's Input Manager: " + string.Join(", ", defined.ToArray()));
            });
        }

        private static string ExitsLine()
        {
            var parts = new List<string>();
            foreach (var t in Nav.ExitItem.FindExits())
            {
                var c = t.GetComponent<Collider2D>();
                parts.Add(t.gameObject.name + " at " + (c != null ? c.bounds.center.ToString() : t.transform.position.ToString()));
            }
            if (KickStarter.player != null) parts.Add("king at " + KickStarter.player.transform.position);
            if (KickStarter.playerInput != null) parts.Add("all directions locked " + KickStarter.playerInput.AllDirectionsLocked());
            return string.Join("; ", parts.ToArray());
        }

        public static string Dump()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Yes, Your Grace Access " + ModVersion.Value + " dump " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + "  Screen " + Screen.width + "x" + Screen.height);
            Safe.Run("Dump.state", () =>
            {
                if (KickStarter.stateHandler != null) sb.AppendLine("Game state: " + KickStarter.stateHandler.gameState);
                sb.AppendLine("Language: " + Options.GetLanguage() + " (" + Options.GetLanguageName() + ")");
                sb.AppendLine("Status: " + GameData.StatusSummary());
                sb.AppendLine("To do: " + GameData.TodoSummary());
                sb.AppendLine("Exits: " + ExitsLine());
                sb.AppendLine("Queue: " + GameData.QueueDebug());
                sb.AppendLine("Last line: " + AutoReader.LastLine);
            });
            var es = EventSystem.current;
            sb.AppendLine("EventSystem: " + (es == null ? "none" : es.name + " selected=" + UiUtil.PathOf(es.currentSelectedGameObject != null ? es.currentSelectedGameObject.transform : null) + " navEvents=" + es.sendNavigationEvents));
            sb.AppendLine();
            sb.AppendLine("== Mod areas (current marked *) ==");
            foreach (var r in Navigator.Regions)
            {
                sb.AppendLine((r == Navigator.Current ? "* " : "  ") + r.GetType().Name + " '" + r.Title + "' root=" + UiUtil.PathOf(r.Root));
                var items = Safe.Get("Dump.Build", () => r.Build(), new List<NavItem>());
                for (int i = 0; i < items.Count; i++)
                {
                    var it = items[i];
                    string label = Safe.Get("Dump.Label", () => it.Label(), "(error)");
                    sb.AppendLine("     " + (it == Navigator.CurrentItem ? ">" : " ") + i + " [" + it.GetType().Name + "] " + label + "  @" + it.ScreenPos + "  " + (it.Go != null ? UiUtil.PathOf(it.Go.transform) : ""));
                }
            }
            sb.AppendLine();
            sb.AppendLine("== AC menus ==");
            Safe.Run("Dump.menus", () =>
            {
                if (KickStarter.playerMenus == null) return;
                foreach (var m in PlayerMenus.GetMenus(true))
                {
                    if (m == null) continue;
                    sb.AppendLine("'" + m.title + "' on=" + m.IsOn() + " source=" + m.menuSource + " appear=" + m.appearType + " blocking=" + m.IsBlocking() + " key=" + m.toggleKey + " canvas=" + (m.RuntimeCanvas != null ? m.RuntimeCanvas.name : "-"));
                    foreach (var e in m.elements)
                    {
                        if (e == null) continue;
                        string label = Safe.Get("Dump.elabel", () => e.GetLabel(0, Options.GetLanguage()), "");
                        sb.AppendLine("    " + e.GetType().Name + " '" + e.title + "' visible=" + e.IsVisible + " label='" + label + "'");
                    }
                }
            });
            sb.AppendLine();
            sb.AppendLine("== Hotspots ==");
            Safe.Run("Dump.hotspots", () =>
            {
                foreach (var h in UnityEngine.Object.FindObjectsOfType<Hotspot>())
                    sb.AppendLine("'" + h.GetName(Options.GetLanguage()) + "' on=" + h.IsOn() + " use=" + h.provideUseInteraction + " look=" + h.provideLookInteraction + " path=" + UiUtil.PathOf(h.transform));
            });
            sb.AppendLine();
            sb.AppendLine("== Active canvases ==");
            foreach (var c in UnityEngine.Object.FindObjectsOfType<Canvas>())
            {
                if (!c.isRootCanvas) continue;
                sb.AppendLine("Canvas '" + c.name + "' enabled=" + c.isActiveAndEnabled + " mode=" + c.renderMode + " order=" + c.sortingOrder);
                DumpTree(sb, c.transform, 1);
            }
            return sb.ToString();
        }

        private static void DumpTree(StringBuilder sb, Transform t, int depth)
        {
            if (depth > 14) return;
            for (int i = 0; i < t.childCount; i++)
            {
                Transform c = t.GetChild(i);
                if (!c.gameObject.activeInHierarchy) continue;
                sb.Append(new string(' ', depth * 2)).Append(c.name);
                var comps = c.GetComponents<Component>();
                sb.Append(" [");
                foreach (var comp in comps) if (comp != null && !(comp is Transform)) sb.Append(comp.GetType().Name).Append(' ');
                sb.Append("]");
                var text = c.GetComponent<Text>();
                if (text != null && text.enabled) sb.Append(" text='").Append(text.text.Replace("\n", "\\n")).Append("'");
                var tmp = c.GetComponent<TMPro.TMP_Text>();
                if (tmp != null && tmp.enabled) sb.Append(" tmp='").Append(tmp.text.Replace("\n", "\\n")).Append("'");
                var sel = c.GetComponent<Selectable>();
                if (sel != null) sb.Append(" interactable=").Append(sel.IsInteractable());
                var toggle = c.GetComponent<Toggle>();
                if (toggle != null) sb.Append(" isOn=").Append(toggle.isOn);
                var img = c.GetComponent<Image>();
                if (img != null && img.sprite != null) sb.Append(" sprite='").Append(img.sprite.name).Append("'").Append(IconWords.WordFor(img.sprite) != null ? "=" + IconWords.WordFor(img.sprite) : "");
                sb.Append(" @").Append(UiUtil.ScreenCenter(c));
                sb.AppendLine();
                DumpTree(sb, c, depth + 1);
            }
        }

        public static bool WriteDump()
        {
            try
            {
                string text = Dump();
                string path = Path.Combine(BepInEx.Paths.BepInExRootPath, "YesYourGraceAccess_dump_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
                File.WriteAllText(path, text, Encoding.UTF8);
                Log.Info("Dump written to " + path);
                return true;
            }
            catch (Exception ex)
            {
                Log.Exception("WriteDump", ex);
                return false;
            }
        }
    }
}
