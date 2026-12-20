using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YesYourGraceAccess.Core;

namespace YesYourGraceAccess.UI
{
    /// <summary>
    /// Triggers exactly what the game's UI already does for mouse and keyboard users:
    /// Unity's submit event (what Enter does on a selected button), pointer events (what the mouse does),
    /// and the normal Slider/Dropdown value API. No game logic is called directly.
    /// </summary>
    internal static class UiActions
    {
        private static readonly List<GameObject> _hoverChain = new List<GameObject>();

        private static PointerEventData MakePointer(GameObject go)
        {
            var es = EventSystem.current;
            var data = new PointerEventData(es);
            data.button = PointerEventData.InputButton.Left;
            Vector2 pos = go != null ? UiUtil.ScreenCenter(go.transform) : Vector2.zero;
            data.position = pos;
            data.pressPosition = pos;
            data.clickCount = 1;
            data.clickTime = Time.unscaledTime;
            data.eligibleForClick = true;
            data.pointerEnter = go;
            var result = new RaycastResult();
            result.gameObject = go;
            result.screenPosition = pos;
            data.pointerCurrentRaycast = result;
            data.pointerPressRaycast = result;
            return data;
        }

        /// <summary>Marks the object as selected in Unity's EventSystem (the visual keyboard focus).</summary>
        public static void Select(GameObject go)
        {
            if (go == null) return;
            Safe.Run("UiActions.Select", () =>
            {
                var es = EventSystem.current;
                if (es == null || es.alreadySelecting) return;
                if (es.currentSelectedGameObject != go) es.SetSelectedGameObject(go);
            });
        }

        /// <summary>
        /// Moves the "mouse" over the object: pointer exit for objects it leaves and pointer enter for the object
        /// and its parents, in the order Unity's input module uses. This shows the same hover details as the mouse.
        /// </summary>
        public static void Hover(GameObject go)
        {
            Safe.Run("UiActions.Hover", () =>
            {
                var newChain = new List<GameObject>();
                for (Transform t = go != null ? go.transform : null; t != null; t = t.parent)
                {
                    newChain.Add(t.gameObject);
                    if (t.GetComponent<Canvas>() != null && t.GetComponent<Canvas>().isRootCanvas) break;
                }
                var data = MakePointer(go);
                foreach (var old in _hoverChain)
                    if (old != null && !newChain.Contains(old)) ExecuteEvents.Execute(old, data, ExecuteEvents.pointerExitHandler);
                for (int i = newChain.Count - 1; i >= 0; i--)
                    if (!_hoverChain.Contains(newChain[i])) ExecuteEvents.Execute(newChain[i], data, ExecuteEvents.pointerEnterHandler);
                _hoverChain.Clear();
                _hoverChain.AddRange(newChain);
            });
        }

        public static void Unhover()
        {
            Safe.Run("UiActions.Unhover", () =>
            {
                var data = MakePointer(null);
                foreach (var old in _hoverChain)
                    if (old != null) ExecuteEvents.Execute(old, data, ExecuteEvents.pointerExitHandler);
                _hoverChain.Clear();
            });
        }

        public static bool HasClickHandler(GameObject go)
        {
            if (go == null) return false;
            if (ExecuteEvents.CanHandleEvent<IPointerClickHandler>(go)) return true;
            if (ExecuteEvents.CanHandleEvent<IPointerDownHandler>(go)) return true;
            if (ExecuteEvents.CanHandleEvent<ISubmitHandler>(go)) return true;
            return false;
        }

        /// <summary>Presses the object like Enter on a selected button, or like a mouse click if it has no submit handler.</summary>
        public static bool Activate(GameObject go)
        {
            if (go == null) return false;
            return Safe.Get("UiActions.Activate", () =>
            {
                var input = go.GetComponent<InputField>();
                if (input != null)
                {
                    Select(go);
                    input.ActivateInputField();
                    return true;
                }
                var selectable = go.GetComponent<Selectable>();
                if (selectable != null && !selectable.IsInteractable()) return false;

                bool submitted = false;
                if (selectable is Button || selectable is Toggle)
                {
                    var es = EventSystem.current;
                    submitted = ExecuteEvents.Execute(go, new BaseEventData(es), ExecuteEvents.submitHandler);
                }
                // Also deliver pointer down/up for handlers that only listen to those (EventTrigger entries set up by AC
                // menus with "pointer down"), but never a second click on a Button or Toggle that already got submit.
                var data = MakePointer(go);
                if (!submitted)
                {
                    GameObject down = ExecuteEvents.ExecuteHierarchy(go, data, ExecuteEvents.pointerDownHandler);
                    data.pointerPress = down != null ? down : ExecuteEvents.GetEventHandler<IPointerClickHandler>(go);
                    data.rawPointerPress = go;
                    if (data.pointerPress != null) ExecuteEvents.Execute(data.pointerPress, data, ExecuteEvents.pointerUpHandler);
                    GameObject click = ExecuteEvents.GetEventHandler<IPointerClickHandler>(go);
                    if (click != null) ExecuteEvents.Execute(click, data, ExecuteEvents.pointerClickHandler);
                    submitted = down != null || click != null;
                }
                else
                {
                    // Pointer-down-only EventTrigger entries on the same object (UIPointerState.PointerDown in AC).
                    var trigger = go.GetComponent<EventTrigger>();
                    if (trigger != null && HasTrigger(trigger, EventTriggerType.PointerDown) && !HasTrigger(trigger, EventTriggerType.PointerClick))
                        ExecuteEvents.Execute(go, data, ExecuteEvents.pointerDownHandler);
                }
                return submitted;
            }, false);
        }

        private static bool HasTrigger(EventTrigger t, EventTriggerType type)
        {
            if (t.triggers == null) return false;
            foreach (var e in t.triggers) if (e != null && e.eventID == type) return true;
            return false;
        }

        /// <summary>Changes sliders and dropdowns through their normal value API (fires onValueChanged as the mouse would).</summary>
        public static bool Adjust(GameObject go, int direction)
        {
            if (go == null) return false;
            return Safe.Get("UiActions.Adjust", () =>
            {
                var slider = go.GetComponent<Slider>();
                if (slider != null && slider.IsInteractable())
                {
                    float range = slider.maxValue - slider.minValue;
                    float step = slider.wholeNumbers ? 1f : range / 20f;
                    if (slider.wholeNumbers && range > 40f) step = Mathf.Round(range / 20f);
                    slider.value = Mathf.Clamp(slider.value + direction * step, slider.minValue, slider.maxValue);
                    return true;
                }
                var dropdown = go.GetComponent<Dropdown>();
                if (dropdown != null && dropdown.IsInteractable() && dropdown.options != null && dropdown.options.Count > 0)
                {
                    int v = Mathf.Clamp(dropdown.value + direction, 0, dropdown.options.Count - 1);
                    if (v != dropdown.value) dropdown.value = v;
                    return true;
                }
                var tmpDropdown = go.GetComponent<TMPro.TMP_Dropdown>();
                if (tmpDropdown != null && tmpDropdown.IsInteractable() && tmpDropdown.options != null && tmpDropdown.options.Count > 0)
                {
                    int v = Mathf.Clamp(tmpDropdown.value + direction, 0, tmpDropdown.options.Count - 1);
                    if (v != tmpDropdown.value) tmpDropdown.value = v;
                    return true;
                }
                var scrollbar = go.GetComponent<Scrollbar>();
                if (scrollbar != null && scrollbar.IsInteractable())
                {
                    scrollbar.value = Mathf.Clamp01(scrollbar.value + direction * 0.1f);
                    return true;
                }
                return false;
            }, false);
        }

        /// <summary>Scrolls a ScrollRect so that the item is in view (only changes what is visible on screen).</summary>
        public static void ScrollIntoView(GameObject go)
        {
            Safe.Run("UiActions.ScrollIntoView", () =>
            {
                if (go == null) return;
                var sr = go.GetComponentInParent<ScrollRect>();
                if (sr == null || sr.content == null || sr.viewport == null && sr.transform as RectTransform == null) return;
                RectTransform viewport = sr.viewport != null ? sr.viewport : (RectTransform)sr.transform;
                var item = go.transform as RectTransform;
                if (item == null) return;
                Vector3[] vc = new Vector3[4], ic = new Vector3[4];
                viewport.GetWorldCorners(vc);
                item.GetWorldCorners(ic);
                if (sr.vertical)
                {
                    float contentHeight = sr.content.rect.height - viewport.rect.height;
                    if (contentHeight <= 0) return;
                    float scale = viewport.lossyScale.y == 0 ? 1 : viewport.lossyScale.y;
                    if (ic[1].y > vc[1].y) sr.verticalNormalizedPosition = Mathf.Clamp01(sr.verticalNormalizedPosition + (ic[1].y - vc[1].y) / scale / contentHeight);
                    else if (ic[0].y < vc[0].y) sr.verticalNormalizedPosition = Mathf.Clamp01(sr.verticalNormalizedPosition - (vc[0].y - ic[0].y) / scale / contentHeight);
                }
            });
        }
    }
}
