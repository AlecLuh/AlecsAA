using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AlecsAA.AlecsAACode.Patches;

public class SlicePatch
{
    [HarmonyPatch(typeof(Slice), "OnPlay")]
    public static class SliceDiscardPatch
    {
        static async Task Postfix(Task __result, Slice __instance, PlayerChoiceContext choiceContext)
        {
            await __result;

            if (!AlecsAAConfig.Slice)
            {
                return;
            }

            if (__instance.IsUpgraded)
            {
                CardModel cardModel = (await CardSelectCmd.FromHand(
                    prefs: new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1),
                    context: choiceContext,
                    player: __instance.Owner,
                    filter: null,
                    source: __instance)).FirstOrDefault();
                if (cardModel != null)
                {
                    await CardCmd.Discard(choiceContext, cardModel);
                }

                return;
            }

            CardPile pile = PileType.Hand.GetPile(__instance.Owner);
            CardModel cardModel2 = __instance.Owner.RunState.Rng.CombatCardSelection.NextItem(pile.Cards);
            if (cardModel2 != null)
            {
                await CardCmd.Discard(choiceContext, cardModel2);
            }
        }
    }
    
    [HarmonyPatch(typeof(Slice), "OnUpgrade")]
    public static class SliceUpgradePatch
    {
        static bool Prefix(Slice __instance)
        {
            if (!AlecsAAConfig.Slice)
            {
                return true;
            }

            __instance.DynamicVars.Damage.UpgradeValueBy(2m);
            return false;
        }
    }
}