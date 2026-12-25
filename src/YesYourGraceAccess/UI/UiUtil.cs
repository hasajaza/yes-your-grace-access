using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace YesYourGraceAccess.UI
{
    internal static class UiUtil
    {
        private static readonly Vector3[] _corners = new Vector3[4];

        public static bool IsAlive(Object o) { return o != null; }

        /// <summary>Active, enabled and not hidden by a fully transparent CanvasGroup or a disabled Canvas.</summary>
        public static bool IsVisible(Component c)
        {
            if (c == null) return false;
            GameObject go = c.gameObject;
            if (!go.activeInHierarchy) return false;
            var b = c as Behaviour;
            if (b != null && !b.enabled) return false;
            Transform t = c.transform;
            while (t != null)
            {
                var groups = t.GetComponents<CanvasGroup>();
                for (int i = 0; i < groups.Length; i++)
                {
                    if (groups[i].alpha <= 0.01f) return false;
                    if (groups[i].ignoreParentGroups) { t = null; break; }
                }
                if (t == null) break;
                var canvas = t.GetComponent<Canvas>();
                if (canvas != null && !canvas.enabled) return false;
                t = t.parent;
            }
            var g = c as Graphic;
            if (g != null && g.color.a <= 0.02f) return false;
            return true;
        }

        public static Canvas RootCanvas(Component c)
        {
            if (c == null) return null;
            var canvas = c.GetComponentInParent<Canvas>();
            return canvas == null ? null : canvas.rootCanvas;
        }

        /// <summary>Screen-space centre of a UI element (pixels, origin bottom left).</summary>
        public static Vector2 ScreenCenter(Component c)
        {
            var rt = c == null ? null : c.transform as RectTransform;
            if (rt == null)
            {
                if (c == null) return Vector2.zero;
                Camera cam = Camera.main;
                if (cam == null) return Vector2.zero;
                Vector3 p = cam.WorldToScreenPoint(c.transform.position);
                return new Vector2(p.x, p.y);
            }
            rt.GetWorldCorners(_corners);
            Canvas canvas = RootCanvas(rt);
            Camera camera = null;
            if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) camera = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
            Vector3 center = (_corners[0] + _corners[2]) * 0.5f;
            return RectTransformUtility.WorldToScreenPoint(camera, center);
        }

        /// <summary>Top to bottom, then left to right. Items whose centres are within a few pixels count as one row.</summary>
        public static int CompareVisual(Vector2 a, Vector2 b)
        {
            float rowTolerance = Mathf.Max(6f, Screen.height * 0.012f);
            if (Mathf.Abs(a.y - b.y) > rowTolerance) return b.y.CompareTo(a.y);
            return a.x.CompareTo(b.x);
        }

        /// <summary>Same row, as CompareVisual sees it.</summary>
        public static bool SameRow(Vector2 a, Vector2 b)
        {
            return Mathf.Abs(a.y - b.y) <= Mathf.Max(6f, Screen.height * 0.012f);
        }

        public static bool IsDescendantOf(Transform t, Transform ancestor)
        {
            while (t != null)
            {
                if (t == ancestor) return true;
                t = t.parent;
            }
            return false;
        }

        public static string GetText(Component c)
        {
            var t = c as Text;
            if (t != null) return t.text;
            var tmp = c as TMPro.TMP_Text;
            if (tmp != null) return tmp.text;
            return null;
        }

        public static Color GetColor(Component c)
        {
            var g = c as Graphic;
            return g != null ? g.color : Color.white;
        }

        /// <summary>All visible Text and TextMeshPro components below root (including root).</summary>
        public static List<Component> VisibleTexts(Transform root)
        {
            var list = new List<Component>();
            if (root == null) return list;
            foreach (var t in root.GetComponentsInChildren<Text>(false))
                if (IsVisible(t) && TextUtil.HasContent(t.text)) list.Add(t);
            foreach (var t in root.GetComponentsInChildren<TMPro.TMP_Text>(false))
                if (IsVisible(t) && TextUtil.HasContent(t.text)) list.Add(t);
            return list;
        }

        public static bool ColorsClose(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < 0.02f && Mathf.Abs(a.g - b.g) < 0.02f && Mathf.Abs(a.b - b.b) < 0.02f;
        }

        public static EventSystem Events { get { return EventSystem.current; } }

        public static string PathOf(Transform t)
        {
            if (t == null) return "(null)";
            var parts = new List<string>();
            while (t != null) { parts.Add(t.name); t = t.parent; }
            parts.Reverse();
            return string.Join("/", parts.ToArray());
        }
    }
}
