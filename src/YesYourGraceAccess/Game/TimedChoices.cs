using System;
using AC;
using HarmonyLib;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.Speech;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Game
{
    /// <summary>
    /// Timed dialogue choices. AC's Conversation.Interact starts the countdown with Invoke("RunDefault", timer); when it
    /// runs out, RunDefault picks options[defaultOption] (AC/Conversation.cs). Five to ten seconds are not enough to hear
    /// the answers with a screen reader, so with WaitForTimedChoices on (the default) the mod cancels that Invoke.
    /// Every answer, the game's default one included, stays in the list, so no outcome is lost.
    /// </summary>
    internal static class TimedChoices
    {
        private const string RunDefault = "RunDefault";

        private static Conversation Active
        {
            get { return KickStarter.playerInput != null ? KickStarter.playerInput.activeConversation : null; }
        }

        /// <summary>True when this timed conversation waits for the player because the mod stopped its timer.</summary>
        public static bool IsStopped(Conversation c)
        {
            return c != null && c.isTimed && ModConfig.WaitForTimedChoices.Value;
        }

        public static void OnInteract(Conversation c)
        {
            if (!IsStopped(c)) return;
            c.CancelInvoke(RunDefault);
            Log.Info("Timed choice: timer stopped (" + c.timer + " s)");
        }

        /// <summary>The answer the game picks when the time runs out, as the game shows it, or null.</summary>
        public static string DefaultAnswer(Conversation c)
        {
            if (c == null || c.options == null || c.defaultOption < 0 || c.defaultOption >= c.options.Count) return null;
            var o = c.options[c.defaultOption];
            if (o == null) return null;
            string s = o.label;
            if (KickStarter.runtimeLanguages != null)
                s = KickStarter.runtimeLanguages.GetTranslation(o.label, o.lineID, Options.GetLanguage());
            s = TextUtil.Clean(AdvGame.ConvertTokens(s));
            return TextUtil.HasContent(s) ? s : null;
        }

        /// <summary>What is said about a timed conversation when it starts, and by the timer item.</summary>
        public static string Describe(Conversation c, bool secondsLeft)
        {
            if (c == null || !c.isTimed) return null;
            if (IsStopped(c))
            {
                string answer = DefaultAnswer(c);
                string msg = string.Format(Str.TimedChoiceStopped, UnityEngine.Mathf.CeilToInt(c.timer));
                return answer != null ? msg + " " + string.Format(Str.TimedChoiceDefault, answer) : msg;
            }
            float fraction = secondsLeft ? UnityEngine.Mathf.Clamp01(c.GetTimeRemaining()) : 1f;
            return string.Format(Str.TimerLeft, UnityEngine.Mathf.CeilToInt(fraction * c.timer));
        }

        /// <summary>Key Ctrl+Shift+T: turn the stopping of timers on or off.</summary>
        public static void Toggle()
        {
            ModConfig.WaitForTimedChoices.Value = !ModConfig.WaitForTimedChoices.Value;
            var c = Active;
            if (ModConfig.WaitForTimedChoices.Value)
            {
                if (c != null && c.isTimed) c.CancelInvoke(RunDefault);
                Speaker.Say(Str.TimedChoicesWait);
            }
            else Speaker.Say(Str.TimedChoicesGameTimer);
        }
    }

    [HarmonyPatch(typeof(Conversation), nameof(Conversation.Interact), new Type[] { typeof(ActionConversation) })]
    internal static class Patch_ConversationInteract
    {
        private static void Postfix(Conversation __instance)
        {
            try { TimedChoices.OnInteract(__instance); }
            catch (Exception ex) { Log.Exception("Patch_ConversationInteract", ex); }
        }
    }
}
