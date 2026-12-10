using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace AlecsAA.AlecsAACode.Patches;

public class OneForAllPatches
{
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.GainsBlock), MethodType.Getter)]
    public static class OneForAllGainsBlockPatch
    {
        static void Postfix(CardModel __instance, ref bool __result)
        {
            if (!AlecsAAConfig.OneForAll)
            {
                return;
            }

            if (__instance is OneForAll)
            {
                __result = true;
            }
        }
    }
    
    [HarmonyPatch(typeof(CardModel), "CanonicalEnergyCost", MethodType.Getter)]
    public static class OneForAllCostPatch
    {
        static void Postfix(CardModel __instance, ref int __result)
        {
            if (!AlecsAAConfig.OneForAll)
            {
                return;
            }

            if (__instance is OneForAll)
            {
                __result = 2;
            }
        }
    }
    
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.Type), MethodType.Getter)]
    public static class OneForAllTypePatch
    {
        static void Postfix(CardModel __instance, ref CardType __result)
        {
            if (!AlecsAAConfig.OneForAll)
            {
                return;
            }

            if (__instance is OneForAll)
            {
                __result = CardType.Skill;
            }
        }
    }
    
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.TargetType), MethodType.Getter)]
    public static class OneForAllTargetPatch
    {
        static void Postfix(CardModel __instance, ref TargetType __result)
        {
            if (!AlecsAAConfig.OneForAll)
            {
                return;
            }

            if (__instance is OneForAll)
            {
                __result = TargetType.Self;
            }
        }
    }
    
    [HarmonyPatch(typeof(OneForAll), "CanonicalVars", MethodType.Getter)]
    public static class OneForAllVarsPatch
    {
        static void Postfix(ref IEnumerable<DynamicVar> __result)
        {
            if (!AlecsAAConfig.OneForAll)
            {
                return;
            }

            __result = new List<DynamicVar> { new BlockVar(10m, ValueProp.Move) };
        }
    }

    [HarmonyPatch(typeof(OneForAll), "OnUpgrade")]
    public static class OneForAllUpgradePatch
    {
        static bool Prefix(OneForAll __instance)
        {
            if (!AlecsAAConfig.OneForAll)
            {
                return true;
            }

            __instance.DynamicVars.Block.UpgradeValueBy(4m);
            return false;
        }
    }
    
    [HarmonyPatch(typeof(OneForAll), "OnPlay")]
    public static class OneForAllOnPlayPatch
    {
        static bool Prefix(OneForAll __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            if (!AlecsAAConfig.OneForAll)
            {
                return true;
            }

            __result = OnPlay(__instance, cardPlay);
            return false;
        }

        static async Task OnPlay(OneForAll card, CardPlay cardPlay)
        {
            await CreatureCmd.GainBlock(card.Owner.Creature, card.DynamicVars.Block, cardPlay);
            List<CardModel> cards = CardPile.GetCards(card.Owner, PileType.Hand)
                .Where(c => Filter(c))
                .ToList();
            if (!cards.Any())
            {
                return;
            }
            
            foreach (Player other in card.Owner.RunState.Players)
            {
                if (other == card.Owner)
                {
                    continue;
                }
                List<CardModel> copies = new List<CardModel>();
                foreach (CardModel source in cards)
                {
                    CardModel copy = source.CreateCloneForPlayer(other);
                    copy.AddKeyword(CardKeyword.Ethereal);
                    copies.Add(copy);
                }
                await CardPileCmd.AddGeneratedCardsToCombat(copies, PileType.Hand, other);
            }
        }

        static bool Filter(CardModel card)
        {
            bool flag1 = card.EnergyCost.GetWithModifiers(CostModifiers.All) == 0 && !card.EnergyCost.CostsX;
            if (!flag1)
            {
                return flag1;
            }
            bool flag2 = card.Type is CardType.Attack or CardType.Skill or CardType.Power;
            return flag2;
        }
    }
}