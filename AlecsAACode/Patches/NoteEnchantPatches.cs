using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using AlecsAA.AlecsAACode.Enchantments;
using BaseLib.Utils.Patching;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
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

    // Credit to @Pikcube for creating the code for the transpiler which AddVFXPatch relies on.
    // This code will be unimplemented until Tempo library releases so I can use (basically) async prefixes that can
    // play melodyVFX. The transpiler is for where I'm hooking onto playing a melody *after* another melody.
    /*
    [HarmonyPatch]
    public static class AddVFXPatch
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var type in AccessTools.AllTypes()
                         .Where(t => t.IsSubclassOf(typeof(CardModel)) && !t.IsAbstract))
            {
                var method = type.GetMethod("OnPlay",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

                var moveNext = AccessTools.AsyncMoveNext(method);

                if (moveNext != null)
                    yield return AccessTools.AsyncMoveNext(method);
            }
        }

        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(
            IEnumerable<CodeInstruction> instructions,
            ILGenerator generator,
            MethodBase original
        )
        {
            var codeInstructions = instructions as CodeInstruction[] ?? [.. instructions];
            var codeMatcher = new CodeMatcher(codeInstructions, generator);

            codeMatcher
                .MatchStartForward(
                    CodeMatch.LoadsConstant(CardTag.Wah),
                    CodeMatch.Calls(typeof(MelodyCmd).Method("PlayMelodyVfx"))
                );

            if (codeMatcher.IsValid)
            {
                return AsyncMethodCall.Create(
                    generator,
                    codeInstructions,
                    original,
                    typeof(AddVFXPatch).Method("DoCho"),
                    afterState: typeof(MelodyCmd).Method("PlayMelodyVfx")
                );
            }

            codeMatcher
                .Start()
                .MatchStartForward(
                    CodeMatch.LoadsConstant(CardTag.Ki),
                    CodeMatch.Calls(typeof(MelodyCmd).Method("PlayMelodyVfx"))
                );

            if (codeMatcher.IsValid)
            {
                return AsyncMethodCall.Create(
                    generator,
                    codeInstructions,
                    original,
                    typeof(AddVFXPatch).Method("DoCho"),
                    beforeState: typeof(MelodyCmd).Method("PlayMelodyVfx")
                );
            }

            return codeInstructions;
        }

        private static async Task DoCho(CardModel __instance)
        {
            await MelodyCmd.PlayMelodyVfx(__instance.Owner.Creature, CardTag.Cho);
        }
    }
    */
}