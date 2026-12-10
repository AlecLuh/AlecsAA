using System.Reflection;
using System.Text.RegularExpressions;
using AlecsAA.AlecsAACode.Enchantments;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace AlecsAA.AlecsAACode.Other.Patches;

public class NoteEnchantPatches
{
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.Tags), MethodType.Getter)]
    public static class NoteTagsPatch
    {
        static void Postfix(CardModel __instance, ref IEnumerable<CardTag> __result)
        {
            switch (__instance.Enchantment)
            {
                case WahNote wah:
                    if (!__result.Contains(CardTag.Wah)) 
                    { 
                        __result = __result.Append(CardTag.Wah);
                    }
                    break;

                case ChoNote cho:
                    if (!__result.Contains(CardTag.Cho))
                    {
                        __result = __result.Append(CardTag.Cho);
                    }
                    break;

                case KiNote ki:
                    if (!__result.Contains(CardTag.Ki))
                    {
                        __result = __result.Append(CardTag.Ki);
                    }
                    break;
            }
        }
    }

    [HarmonyPatch]
    public static class MelodyTitlePatch
    {
        static IEnumerable<MethodBase> TargetMethods() =>
            PatchingUtilities.TargetGetterOverrides(typeof(CardModel), nameof(CardModel.Title));

        private static string Loc(string key)
        {
            return new LocString("enchantments", $"ALECSAA-NOTE_TITLE.{key}").GetRawText();
        }
        
        static void Postfix(CardModel __instance, ref string __result)
        {
            switch (__instance.Enchantment)
            {
                case WahNote:
                    __result = InsertNoteAfter(__result, Loc("wah"));
                    break;
                case ChoNote:
                    __result = InsertNoteAfter(__result, Loc("cho"), existingNotesCheck: [Loc("wah")]);
                    break;
                case KiNote:
                    __result = InsertNoteAfter(__result, Loc("ki"), existingNotesCheck: [Loc("cho"), Loc("wah")]);
                    break;
            }
        }

        static string InsertNoteAfter(string cardTitle, string newNote, params string[] existingNotesCheck)
        {
            foreach (string note in existingNotesCheck)
            {
                // notePattern represents an instance of a note without any letters before or after it.
                // For example, "Cho" in "Chosen" would not qualify because it's a part of a larger word.
                string notePattern = $@"(?<!\p{{L}}){Regex.Escape(note)}(?!\p{{L}})";

                if (Regex.IsMatch(cardTitle, notePattern))
                {
                    return Regex.Replace(cardTitle, notePattern, m => m.Value + Loc("separation") + newNote);
                }
            }
            return newNote + Loc("separation") + cardTitle;
        }
    }
}