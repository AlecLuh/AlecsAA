using AlecsAA.AlecsAACode.Cards.Interfaces;
using AlecsAA.AlecsAACode.Other;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AlecsAA.AlecsAACode.Patches;

public class ClawPatches
{
    [HarmonyPatch(typeof(Claw), "OnPlay")]
    public static class ClawBuffPatch
    {
        static void Postfix(Claw __instance, ref Task __result)
        {
            if (!AlecsAAConfig.Claw)
            {
                return;
            }
            
            __result = AfterOnPlayPatch(__instance, __result);
        }

        private static async Task AfterOnPlayPatch(Claw claw, Task original)
        {
            await original;

            decimal baseValue = claw.DynamicVars["Increase"].BaseValue;

            // Original OnPlay evaluates damage increase for all Claw, so this will search for all other cards with Claw tag
            // that still need to be evaluated.
            var otherClaws = claw.Owner.PlayerCombatState.AllCards
                .Where(c => c is not Claw && c.Tags.Contains(CustomEnums.Claw)).ToList();

            foreach (CardModel c in otherClaws)
            {
                if (c is IBuffableFromClawPlay buffable)
                {
                    //Stores damage increase so damage info isn't lost on card downgrade.
                    buffable.BuffFromClawPlay(baseValue);
                }
            }
        }
    }
    
    [HarmonyPatch(typeof(CardModel), "CanonicalTags", MethodType.Getter)]
    public static class ClawTagPatch
    {
        static void Postfix(CardModel __instance, ref HashSet<CardTag> __result)
        {
            if (!AlecsAAConfig.Claw)
            {
                return;
            }

            if (__instance is Claw)
            {
                __result = new HashSet<CardTag>(__result) { CustomEnums.Claw };
            }
        }
    }
}