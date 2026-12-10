using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AlecsAA.AlecsAACode.Patches;

public class ForgottenRitualPatch
{
    [HarmonyPatch(typeof(CardModel), "CanonicalEnergyCost", MethodType.Getter)]
    public static class ForgottenRitualCostPatch
    {
        static void Postfix(CardModel __instance, ref int __result)
        {
            if (!AlecsAAConfig.ForgottenRitual)
            {
                return;
            }

            if (__instance is ForgottenRitual)
            {
                __result = 2;
            }
        }
    }

    [HarmonyPatch(typeof(ForgottenRitual), "OnPlay")]
    public static class ForgottenRitualNoOnPlayPatch
    {
        static bool Prefix(ref Task __result)
        {
            if (!AlecsAAConfig.ForgottenRitual)
            {
                return true;
            }

            __result = Task.CompletedTask;
            return false;
        }
    }

    [HarmonyPatch(typeof(ForgottenRitual), "ShouldGlowGoldInternal", MethodType.Getter)]
    public static class ForgottenRitualRemoveGlowPatch
    {
        static void Postfix(ref bool __result)
        {
            if (!AlecsAAConfig.ForgottenRitual)
            {
                return;
            }

            __result = false;
        }
    }
    
    [HarmonyPatch(typeof(AbstractModel), "AfterCardExhausted")]
    public static class ForgottenRitualAfterExhaustPatch
    {
        static async Task Postfix(Task __result, AbstractModel __instance,
            PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
        {
            await __result;

            if (!AlecsAAConfig.ForgottenRitual)
            {
                return;
            }

            if (card is ForgottenRitual ritual && card == __instance)
            {
                await PlayerCmd.GainEnergy(ritual.DynamicVars.Energy.IntValue, ritual.Owner);
            }
        }
    }
}