using System.Collections.Generic;
using AC;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.UI;
using UnityEngine;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// Says the result of actions that a sighted player only sees in the king's pose:
    /// sitting down or standing up ("Throne: Use" sets isSitting, var 49) and putting the crown on
    /// ("Crown_Use" sets isWearingCrown, var 52). Values are read without changing anything; the first
    /// reading after a scene change is taken silently. Items added to or taken from the king's inventory
    /// (RuntimeInventory.localItems) are said too, as a sighted player sees them appear in the inventory.
    /// </summary>
    internal static class StateWatcher
    {
        private static string _scene;
        private static int _sitting = -1, _crown = -1;
        private static float _next;
        private static List<string> _items;

        public static void Update()
        {
            if (Time.realtimeSinceStartup < _next) return;
            _next = Time.realtimeSinceStartup + 0.3f;
            if (!GameData.AcReady) return;
            string scene = GameData.SceneName;
            int sitting, crown;
            if (!GameData.TryGetInt(GameData.VarIsSitting, out sitting) || !GameData.TryGetInt(GameData.VarWearingCrown, out crown)) return;
            sitting = sitting != 0 ? 1 : 0;
            crown = crown != 0 ? 1 : 0;
            List<string> items = InventoryLabels();
            if (scene != _scene || _items == null || items == null)
            {
                _scene = scene; _sitting = sitting; _crown = crown; _items = items;
                return;
            }
            foreach (var l in items)
                if (!_items.Remove(l)) Speech.Speaker.Queue(string.Format(Str.InventoryAdded, l));
            // The crown leaves the inventory when it is put on; "You are wearing the crown" says that already.
            if (crown == _crown)
                foreach (var l in _items) Speech.Speaker.Queue(string.Format(Str.InventoryRemoved, l));
            _items = items;
            if (sitting != _sitting && scene == "ThroneRoom")
                Speech.Speaker.Queue(sitting == 1 ? Str.NowSitting : Str.NowStanding);
            if (crown != _crown)
                Speech.Speaker.Queue(crown == 1 ? Str.NowWearingCrown : Str.NowNoCrown);
            _sitting = sitting; _crown = crown;
        }

        private static List<string> InventoryLabels()
        {
            return Safe.Get("InventoryLabels", () =>
            {
                var inv = KickStarter.runtimeInventory;
                if (inv == null || inv.localItems == null) return null;
                var list = new List<string>();
                foreach (var item in inv.localItems)
                    if (item != null) list.Add(TextUtil.Clean(item.GetLabel(GameData.Language)));
                return list;
            }, null);
        }
    }
}
