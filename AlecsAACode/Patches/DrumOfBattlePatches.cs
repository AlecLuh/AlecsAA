using AlecsAA.AlecsAACode.Powers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AlecsAA.AlecsAACode.Patches;

public class DrumOfBattlePatches
{
    [HarmonyPatch(typeof(CardModel), "CanonicalEnergyCost", MethodType.Getter)]
    public static class DrumCostPatch
    {
        static void Postfix(CardModel __instance, ref int __result)
        {
            if (!AlecsAAConfig.DrumOfBattle)
            {
                return;
            }

            if (__instance is DrumOfBattle)
            {
                __result = 0;
            }
        }
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.Type), MethodType.Getter)]
    public static class DrumTypePatch
    {
        static void Postfix(CardModel __instance, ref CardType __result)
        {
            if (!AlecsAAConfig.DrumOfBattle)
            {
                return;
            }

            if (__instance is DrumOfBattle)
            {
                __result = CardType.Power;
            }
        }
    }
    
    [HarmonyPatch(typeof(DrumOfBattle), "OnPlay")]
    public static class DrumApplyPowerPatch
    {
        static async Task Postfix(Task __result, DrumOfBattle __instance, PlayerChoiceContext choiceContext)
        {
            await __result;

            if (!AlecsAAConfig.DrumOfBattle)
            {
                return;
            }

            await CreatureCmd.TriggerAnim(__instance.Owner.Creature, "PowerUp", __instance.Owner.Character.PowerUpAnimDelay);
            await PowerCmd.Apply<DrumOfBattlePower>(choiceContext, __instance.Owner.Creature, 1m, __instance.Owner.Creature, __instance);
        }
    }

    [HarmonyPatch(typeof(DrumOfBattle), nameof(DrumOfBattle.AfterCardExhausted))]
    public static class DrumNoEnergyPatch
    {
        static bool Prefix(ref Task __result)
        {
            if (!AlecsAAConfig.DrumOfBattle)
            {
                return true;
            }

            __result = Task.CompletedTask;
            return false;
        }
    }

    [HarmonyPatch(typeof(DrumOfBattle), "OnUpgrade")]
    public static class DrumUpgradePatch
    {
        static bool Prefix(DrumOfBattle __instance)
        {
            if (!AlecsAAConfig.DrumOfBattle)
            {
                return true;
            }

            __instance.DynamicVars.Cards.UpgradeValueBy(1m);
            return false;
        }
    }
}