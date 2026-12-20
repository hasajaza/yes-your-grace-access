using System.Collections.Generic;
using AC;
using UnityEngine;
using UnityEngine.UI;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Speech;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// Reads what changed on screen after the player did something (pressed a button, hovered an item).
    /// It takes a snapshot of all visible texts before the action and compares it with the screen a moment
    /// later, so the effect is verified on screen rather than assumed from the call.
    /// </summary>
    internal static class TextWatcher
    {
        private const int MaxLines = 8;
        private static Dictionary<Component, string> _before;
        private static float _check1 = -1f, _check2 = -1f;
        private static bool _sayIfNothing;
        private static Transform _ignoreRoot;
        private static readonly List<Transform> _ownedByNewRegions = new List<Transform>();
        // A press that starts a short scene (End Slides' Next fades the screen, then writes the next slide):
        // the window's texts change only when the scene ends, so the watch follows the scene.
        private static Transform _followRoot;
        private static float _followUntil;
        private const float FollowMax = 15f;

        public static bool Armed { get { return _before != null; } }

        public static Dictionary<Component, string> Snapshot()
        {
            var map = new Dictionary<Component, string>();
            foreach (var t in Object.FindObjectsOfType<Text>())
                if (UiUtil.IsVisible(t) && TextUtil.HasContent(t.text)) map[t] = t.text;
            foreach (var t in Object.FindObjectsOfType<TMPro.TMP_Text>())
                if (UiUtil.IsVisible(t) && TextUtil.HasContent(t.text)) map[t] = t.text;
            return map;
        }

        /// <summary>Starts watching. ignoreRoot: texts under this object (the item itself) are not reported.</summary>
        public static void Arm(Transform ignoreRoot, bool sayIfNothing) { Arm(ignoreRoot, sayIfNothing, null); }

        /// <summary>followRoot: the pressed window; if the press starts a scene, its changed texts are read when the scene ends.</summary>
        public static void Arm(Transform ignoreRoot, bool sayIfNothing, Transform followRoot)
        {
            _followRoot = followRoot;
            _scene = 0;
            _followUntil = Time.realtimeSinceStartup + FollowMax;
            _before = Safe.Get("TextWatcher.Snapshot", () => Snapshot(), null);
            _ignoreRoot = ignoreRoot;
            _sayIfNothing = sayIfNothing;
            float now = Time.realtimeSinceStartup;
            _check1 = now + 0.15f;
            _check2 = now + 0.6f;
            _ownedByNewRegions.Clear();
        }

        /// <summary>A new area opened; its texts are announced by the navigator, not here.</summary>
        public static void ExcludeRoot(Transform root) { if (root != null) _ownedByNewRegions.Add(root); }

        public static void Cancel() { _before = null; StopFollowing(); }

        public static void Update()
        {
            if (_before == null) return;
            float now = Time.realtimeSinceStartup;
            if (_check1 > 0 && now >= _check1)
            {
                _check1 = -1f;
                Check(false);
            }
            else if (_check2 > 0 && now >= _check2)
            {
                _check2 = -1f;
                if (Following(now))
                {
                    // The scene still plays: look again shortly, only inside the pressed window.
                    _check2 = now + 0.25f;
                    return;
                }
                if (_before != null) Check(true);
                _before = null;
                StopFollowing();
            }
        }

        private static void Check(bool final)
        {
            Safe.Run("TextWatcher.Check", () =>
            {
                var after = Snapshot();
                var lines = new List<KeyValuePair<Vector2, string>>();
                foreach (var kv in after)
                {
                    string old;
                    if (_before.TryGetValue(kv.Key, out old) && old == kv.Value) continue;
                    if (Ignored(kv.Key)) continue;
                    string label = Describers.DescribeText(kv.Key);
                    if (!TextUtil.HasContent(label)) continue;
                    if (AutoReader.IsCurrentSpeech(label)) continue;
                    lines.Add(new KeyValuePair<Vector2, string>(UiUtil.ScreenCenter(kv.Key), label));
                }
                _before = after;
                if (lines.Count == 0)
                {
                    if (final && _sayIfNothing) Speaker.Say(Str.NoTooltip);
                    return;
                }
                _sayIfNothing = false;
                lines.Sort((a, b) => UiUtil.CompareVisual(a.Key, b.Key));
                var parts = new List<string>();
                for (int i = 0; i < lines.Count && i < MaxLines; i++) parts.Add(lines[i].Value);
                Speaker.Queue(TextUtil.Join(". ", parts));
            });
        }

        // 0: no scene seen; 1: the press started a scene that still plays; 2: it ended, waiting for the window to settle.
        private static int _scene;

        /// <summary>True while the final look must wait for a scene the press started.</summary>
        private static bool Following(float now)
        {
            if (_followRoot == null) return false;
            if (!_followRoot.gameObject.activeInHierarchy || now >= _followUntil)
            {
                // The window closed during the scene (or it ran too long): what follows is not this press's answer.
                bool inScene = _scene != 0;
                StopFollowing();
                if (inScene) { _before = null; return true; }
                return false;
            }
            GameState st = Situation.State;
            if (st == GameState.Cutscene) { _scene = 1; return true; }
            if (_scene == 1)
            {
                if (st != GameState.Normal) { StopFollowing(); _before = null; return true; }  // a conversation took over
                _scene = 2;
                return true;
            }
            return false;
        }

        private static void StopFollowing() { _followRoot = null; _scene = 0; }

        private static bool Ignored(Component c)
        {
            Transform t = c.transform;
            // While following a scene, only the pressed window's texts count, and not button labels: the navigator
            // announces new buttons itself.
            if (_followRoot != null && _scene == 2)
            {
                if (!UiUtil.IsDescendantOf(t, _followRoot)) return true;
                if (c.GetComponentInParent<Selectable>() != null) return true;
            }
            if (_ignoreRoot != null && UiUtil.IsDescendantOf(t, _ignoreRoot)) return true;
            foreach (var r in _ownedByNewRegions) if (r != null && UiUtil.IsDescendantOf(t, r)) return true;
            if (AutoReader.IsNotificationText(t)) return true;
            if (AutoReader.IsSubtitleText(t)) return true;
            return false;
        }
    }
}
