using System.Collections.Generic;
using AC;
using YesYourGraceAccess.Core;
using YesYourGraceAccess.UI;

namespace YesYourGraceAccess.Game
{
    /// <summary>The I key: who the King is dealing with right now, and what the game shows about them.</summary>
    internal static class CharacterInfo
    {
        public static string Describe()
        {
            return Safe.Get("CharacterInfo.Describe", () =>
            {
                var parts = new List<string>();
                AC.Char who = AutoReader.LastOtherSpeaker;
                if (who != null)
                {
                    string name = TextUtil.Clean(who.GetName(GameData.Language));
                    bool talking = KickStarter.stateHandler != null &&
                        (KickStarter.stateHandler.gameState == GameState.Cutscene || KickStarter.stateHandler.gameState == GameState.DialogOptions);
                    parts.Add(talking ? string.Format(Str.Talking, name) : name);
                    int lord = GameData.LordIndex(who.gameObject.name);
                    if (lord < 0) lord = GameData.LordIndex(name);
                    if (lord >= 0) parts.Add(GameData.LordState(lord));
                    int agent = GameData.AgentIndex(who.gameObject.name.Replace("(Clone)", "").Trim());
                    if (agent >= 0) parts.Add(GameData.AgentState(agent));
                }
                else parts.Add(Str.NoCharacter);
                parts.Add(GameData.PetitionersLine());
                return TextUtil.Join(". ", parts);
            }, Str.NoCharacter);
        }
    }
}
