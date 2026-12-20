using System.Collections.Generic;
using AC;
using UnityEngine;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.UI;
using AcSpeech = AC.Speech;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// Works out, on any screen, what the game is waiting for, from Adventure Creator's own state only:
    /// the game state (StateHandler.gameState), a dialogue line held on screen until a click
    /// (SpeechManager.displayForever, Dialog.speechList), and the blocking action lists that are running
    /// (ActionListManager / ActionListAssetManager activeLists, Action.isRunning). Nothing is changed.
    ///
    /// It also keeps a trail in LogOutput.log (scene, game state, open menus, running scenes and their current
    /// steps, dialogue lines), so one log shows where a player got stuck, and it says "press Enter to continue"
    /// once when a line has waited a while for the player.
    /// </summary>
    internal static class Situation
    {
        private const float HintDelay = 8f;

        // ---------------- What the game waits for ----------------

        /// <summary>A dialogue line that stays on screen until it is clicked away (displayForever), or null.</summary>
        public static AcSpeech HeldLine()
        {
            return Safe.Get("Situation.HeldLine", () =>
            {
                if (KickStarter.dialog == null || KickStarter.speechManager == null) return null;
                if (!KickStarter.speechManager.displayForever && !KickStarter.speechManager.displayNarrationForever) return null;
                foreach (var s in KickStarter.dialog.speechList)
                    if (s != null && s.isAlive && !s.isBackground) return s;
                return null;
            }, null);
        }

        public static GameState State
        {
            get { return Safe.Get("Situation.State", () => KickStarter.stateHandler != null ? KickStarter.stateHandler.gameState : GameState.Normal, GameState.Normal); }
        }

        /// <summary>Running action lists that pause gameplay, each as "name: current steps".</summary>
        public static List<string> BusyLists(bool forLog)
        {
            var result = new List<string>();
            Safe.Run("Situation.BusyLists", () =>
            {
                var all = new List<ActiveList>();
                if (KickStarter.actionListManager != null) all.AddRange(KickStarter.actionListManager.activeLists);
                if (KickStarter.actionListAssetManager != null) all.AddRange(KickStarter.actionListAssetManager.activeLists);
                foreach (var al in all)
                {
                    if (al == null || al.actionList == null || !al.IsRunning()) continue;
                    if (al.actionList.actionListType != ActionListType.PauseGameplay) continue;
                    var steps = new List<string>();
                    if (al.actionList.actions != null)
                        foreach (var a in al.actionList.actions)
                            if (a != null && a.isRunning)
                            {
                                string step = forLog ? a.GetType().Name : StepWords(a);
                                if (step != null && !steps.Contains(step)) steps.Add(step);
                            }
                    string name = al.actionListAsset != null ? al.actionListAsset.name : al.actionList.gameObject.name;
                    if (forLog) result.Add(name + (steps.Count > 0 ? "[" + string.Join(",", steps.ToArray()) + "]" : ""));
                    else foreach (var s in steps) if (!result.Contains(s)) result.Add(s);
                }
            });
            return result;
        }

        /// <summary>Plain words for a running step; null for containers that only start other steps.</summary>
        private static string StepWords(Action a)
        {
            string t = a.GetType().Name;
            if (t == "ActionParallel" || t == "ActionRunActionList" || t == "ActionEndAction") return null;
            if (t == "ActionSpeech") return Str.StepSpeech;
            if (t == "ActionPause") return Str.StepPause;
            if (t == "ActionCharPathFind" || t == "ActionCharMove" || t == "ActionCharFace" || t == "ActionCharFaceDirection" || t == "ActionCharFollow") return Str.StepWalk;
            if (t == "ActionCharAnim" || t == "ActionAnim" || t == "ActionTransform") return Str.StepAnimation;
            if (t == "ActionCamera" || t == "ActionCameraShake" || t == "ActionFade" || t == "ActionCameraSplit") return Str.StepCamera;
            if (t == "ActionConversation") return Str.StepConversation;
            if (t == "ActionSceneSwitch") return Str.StepScene;
            if (t == "ActionMenuState" || t == "ActionMenuCheck" || t == "ActionMenuSetInputBox") return Str.StepMenu;
            return string.Format(Str.StepOther, TextUtil.Humanize(t.StartsWith("Action") ? t.Substring(6) : t));
        }

        private static string LineText(AcSpeech s)
        {
            if (s == null) return null;
            string who = GameData.SpeakerName(s);
            string text = Safe.Get("Speech.FullText", () => TextUtil.Clean(s.FullText), null);
            return TextUtil.HasContent(who) ? who + ": " + text : text;
        }

        /// <summary>The text of the game's Tutorial Box while it is shown, or null.</summary>
        public static string TutorialText()
        {
            return Safe.Get("Situation.Tutorial", () =>
            {
                Menu m = PlayerMenus.GetMenuWithName("Tutorial Box");
                if (m == null || !m.IsOn()) return null;
                foreach (var e in m.elements)
                    if (e is MenuLabel && e.IsVisible)
                    {
                        string t = TextUtil.Clean(AdvGame.ConvertTokens(e.GetLabel(0, GameData.Language)));
                        if (TextUtil.HasContent(t)) return t;
                    }
                return null;
            }, null);
        }

        /// <summary>What the game is waiting for right now, in plain words (said first by the "what to do" key).</summary>
        /// <summary>What a playing scene is doing: a line waiting for Enter, someone speaking, or its running steps.</summary>
        public static string SceneNow()
        {
            AcSpeech held = HeldLine();
            if (held != null) return string.Format(Str.SitHeldLine, LineText(held));
            if (Safe.Get("Situation.Speaking", () => KickStarter.dialog.IsAnySpeechPlaying(true), false)) return Str.SitSpeaking;
            var steps = BusyLists(false);
            return steps.Count > 0 ? string.Format(Str.SitBusy, TextUtil.Join(", ", steps)) : Str.SitCutscene;
        }

        public static string Describe()
        {
            var parts = new List<string>();
            switch (State)
            {
                case GameState.Paused:
                    parts.Add(Str.SitPaused);
                    break;
                case GameState.DialogOptions:
                    parts.Add(Str.SitChoose);
                    break;
                case GameState.Cutscene:
                    parts.Add(SceneNow());
                    break;
                default:
                    AcSpeech line = HeldLine();
                    if (line != null) parts.Add(string.Format(Str.SitHeldLine, LineText(line)));
                    if (!Safe.Get("Situation.CanInteract", () => KickStarter.stateHandler.CanInteract(), true)) parts.Add(Str.SitNoClicks);
                    break;
            }
            string tip = TutorialText();
            if (tip != null) parts.Add(string.Format(Str.SitTip, tip));
            string areas = Nav.Navigator.OtherAreasWithButtons();
            if (areas != null) parts.Add(string.Format(Str.SitAreas, areas));
            return TextUtil.Join(". ", parts);
        }

        // ---------------- Trail and hint ----------------

        private static float _next;
        private static string _scene, _state, _menus, _busy, _line;
        private static AcSpeech _heldSpeech;
        private static float _heldSince, _lastKey;
        private static bool _hinted;

        public static void Update()
        {
            if (Input.anyKeyDown) _lastKey = Time.realtimeSinceStartup;
            if (Time.realtimeSinceStartup < _next) return;
            _next = Time.realtimeSinceStartup + 0.2f;
            if (!GameData.AcReady) return;

            if (ModConfig.TrailLog.Value)
            {
                Note("scene", ref _scene, GameData.SceneName);
                Note("state", ref _state, State.ToString());
                Note("menus", ref _menus, OpenMenus());
                Note("busy", ref _busy, string.Join("; ", BusyLists(true).ToArray()));
                var latest = Safe.Get("Situation.Latest", () => KickStarter.dialog.GetLatestSpeech(), null);
                Note("line", ref _line, latest != null && latest.isAlive ? LineText(latest) : _line);
            }

            // Hint once when a line has waited for the player for a while and no key was pressed meanwhile.
            AcSpeech held = State == GameState.Cutscene || State == GameState.Normal ? HeldLine() : null;
            if (held != _heldSpeech) { _heldSpeech = held; _heldSince = Time.realtimeSinceStartup; _hinted = false; }
            if (held != null && !_hinted && ModConfig.WaitHints.Value
                && Time.realtimeSinceStartup - _heldSince > HintDelay && Time.realtimeSinceStartup - _lastKey > HintDelay)
            {
                _hinted = true;
                YesYourGraceAccess.Speech.Speaker.Queue(Str.PressEnterToContinue);
            }
        }

        private static void Note(string what, ref string last, string now)
        {
            if (now == last) return;
            last = now;
            Log.Info("Trail: " + what + " = " + (TextUtil.HasContent(now) ? now : "-"));
        }

        private static string OpenMenus()
        {
            return Safe.Get("Situation.OpenMenus", () =>
            {
                var names = new List<string>();
                foreach (var m in PlayerMenus.GetMenus(true))
                {
                    if (m == null || !m.IsOn()) continue;
                    // These change with every line or every mouse move; the "line" entry covers speech.
                    if (m.title == "Subtitles" || m.title == "Hotspot") continue;
                    names.Add(m.title);
                }
                return string.Join(", ", names.ToArray());
            }, "");
        }
    }
}
