using System.Text.RegularExpressions;
using AlecsAA.AlecsAACode.Enchantments;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace AlecsAA.AlecsAACode.Other.Patches;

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

[HarmonyPatch(typeof(CardModel), nameof(CardModel.Title), MethodType.Getter)]
public static class MelodyTitlePatch
{
    static void Postfix(CardModel __instance, ref string __result)
    {
        switch (__instance.Enchantment)
        {
            case WahNote wah:
                __result = "Wah " + __result;
                break;
            case ChoNote cho:
                if (Regex.IsMatch(__result, @"\bWah\b"))
                {
                    __result = Regex.Replace(__result, @"\bWah\b", "Wah Cho");
                }
                else
                {
                    __result = "Cho " + __result;
                }
                break;
            case KiNote ki:
                if (Regex.IsMatch(__result, @"\bCho\b"))
                {
                    __result = Regex.Replace(__result, @"\bCho\b", "Cho Ki");
                } 
                else if (Regex.IsMatch(__result, @"\bWah\b"))
                {
                    __result = Regex.Replace(__result, @"\bWah\b", "Wah Ki");
                }
                else
                {
                    __result = "Ki " + __result;
                }
                break;
        }
    }
}