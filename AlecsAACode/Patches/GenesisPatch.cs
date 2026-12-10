using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;

namespace AlecsAA.AlecsAACode.Patches;

public class GenesisPatch
{
    [HarmonyPatch(typeof(Genesis), "OnPlay")]
    public static class GenesisStarsPatch
    {
        static async Task Postfix(Task __result, Genesis __instance, PlayerChoiceContext choiceContext)
        {
            await __result;

            if (!AlecsAAConfig.Genesis)
            {
                return;
            }

            decimal stars = __instance.IsUpgraded ? 3m : 2m;
            await PlayerCmd.GainStars(stars, __instance.Owner);
        }
    }
}