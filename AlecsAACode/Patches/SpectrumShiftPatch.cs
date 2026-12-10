using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AlecsAA.AlecsAACode.Patches;

public class SpectrumShiftPatch
{
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.Rarity), MethodType.Getter)]
    public static class RarityChangePatch
    {
        static void Postfix(CardModel __instance, ref CardRarity __result)
        {
            if (!AlecsAAConfig.SpectrumShift)
            {
                return;
            }

            if (__instance is SpectrumShift)
            {
                __result = CardRarity.Rare;
            }
        }
    }
}