using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YesYourGraceAccess.Core;

namespace YesYourGraceAccess.UI
{
    /// <summary>
    /// Maps icon sprites to words. The sprites are taken from the game's own component fields
    /// (NotificationPanel, UpgradeDetails, AgentPaymentGUI, MapButtons), so the mapping is exact
    /// for every image that uses one of those sprites. See docs/GAME_NOTES.md, "Icons".
    /// </summary>
    internal static class IconWords
    {
        private static readonly Dictionary<Sprite, string> _map = new Dictionary<Sprite, string>();
        private static float _builtAt = -100f;

        public static void Invalidate() { _builtAt = -100f; }

        private static void Add(Sprite s, string word)
        {
            if (s != null && !_map.ContainsKey(s)) _map[s] = word;
        }

        private static void EnsureBuilt()
        {
            if (Time.realtimeSinceStartup - _builtAt < 10f && _map.Count > 0) return;
            _builtAt = Time.realtimeSinceStartup;
            Safe.Run("IconWords.Build", () =>
            {
                _map.Clear();
                foreach (var n in Resources.FindObjectsOfTypeAll<NotificationPanel>())
                {
                    Add(n.gold, Str.Gold); Add(n.supplies, Str.Supplies); Add(n.army, Str.Army); Add(n.content, Str.Happiness);
                    Add(n.pigeonSend, Str.Pigeon); Add(n.pigeonReturn, Str.Pigeon);
                    Add(n.generalHire, Str.General); Add(n.generalFire, Str.General); Add(n.generalSend, Str.General); Add(n.generalReturn, Str.General);
                    Add(n.witchHire, Str.Witch); Add(n.witchFire, Str.Witch); Add(n.witchSend, Str.Witch); Add(n.witchReturn, Str.Witch);
                    Add(n.hunterHire, Str.Hunter); Add(n.hunterFire, Str.Hunter); Add(n.hunterSend, Str.Hunter); Add(n.hunterReturn, Str.Hunter);
                    Add(n.questNew, Str.Quest); Add(n.questUpdate, Str.Quest); Add(n.questComplete, Str.Quest);
                    Add(n.questNewAndUpdate, Str.Quest); Add(n.questUpdateAndComplete, Str.Quest); Add(n.questNewAndUpdateAndComplete, Str.Quest);
                }
                foreach (var u in Resources.FindObjectsOfTypeAll<UpgradeDetails>())
                {
                    Add(u.goldIcon, Str.Gold); Add(u.suppliesIcon, Str.Supplies); Add(u.armyIcon, Str.Army); Add(u.contentIcon, Str.Happiness);
                }
                foreach (var a in Resources.FindObjectsOfTypeAll<AgentPaymentGUI>())
                {
                    Add(a.goldIcon, Str.Gold); Add(a.generalIcon, Str.General); Add(a.witchIcon, Str.Witch); Add(a.hunterIcon, Str.Hunter);
                }
                Log.Debug("Icon words: " + _map.Count + " sprites mapped.");
            });
        }

        public static string WordFor(Sprite s)
        {
            if (s == null) return null;
            EnsureBuilt();
            string w;
            return _map.TryGetValue(s, out w) ? w : null;
        }

        /// <summary>Word for an icon right next to a text: an Image on the same object, its parent, or a sibling.</summary>
        public static string WordNear(Component textComponent)
        {
            if (textComponent == null) return null;
            Transform t = textComponent.transform;
            string w = WordOnObject(t);
            if (w != null) return w;
            if (t.parent != null)
            {
                w = WordOnObject(t.parent);
                if (w != null) return w;
                for (int i = 0; i < t.parent.childCount; i++)
                {
                    Transform sib = t.parent.GetChild(i);
                    if (sib == t || !sib.gameObject.activeInHierarchy) continue;
                    if (sib.GetComponentInChildren<Text>() != null) continue; // another labelled value, not our icon
                    w = WordOnObject(sib);
                    if (w != null) return w;
                }
            }
            for (int i = 0; i < t.childCount; i++)
            {
                w = WordOnObject(t.GetChild(i));
                if (w != null) return w;
            }
            return null;
        }

        private static string WordOnObject(Transform t)
        {
            if (t == null || !t.gameObject.activeInHierarchy) return null;
            var img = t.GetComponent<Image>();
            return img != null && img.enabled ? WordFor(img.sprite) : null;
        }
    }
}
