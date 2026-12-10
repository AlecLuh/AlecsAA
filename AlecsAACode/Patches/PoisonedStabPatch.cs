using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AlecsAA.AlecsAACode.Patches;

public class PoisonedStabPatch
{
    [HarmonyPatch(typeof(CardModel), "CanonicalTags", MethodType.Getter)]
    public static class StrikeTagPatch
    {
        static void Postfix(CardModel __instance, ref HashSet<CardTag> __result)
        {
            if (__instance is PoisonedStab)
            {
                __result = new HashSet<CardTag>(__result) { CardTag.Strike };
            }
        }
    }
}