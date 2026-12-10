using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace AlecsAA.AlecsAACode.Patches;

public class LoopPowerPatch
{
    [HarmonyPatch(typeof(LoopPower), nameof(LoopPower.AfterPlayerTurnStart))]
    public static class LoopNoTurnStartPatch
    {
        static bool Prefix(ref Task __result)
        {
            if (!AlecsAAConfig.Loop)
            {
                return true;
            }

            __result = Task.CompletedTask;
            return false;
        }
    }

    [HarmonyPatch(typeof(AbstractModel), "ModifyOrbPassiveTriggerCounts")]
    public static class LoopExtraTriggerPatch
    {
        static void Postfix(AbstractModel __instance, OrbModel orb, ref int __result)
        {
            if (!AlecsAAConfig.Loop)
            {
                return;
            }

            if (__instance is not LoopPower loop)
            {
                return;
            }

            if (orb.Owner != loop.Owner.Player)
            {
                return;
            }

            if (orb != loop.Owner.Player.PlayerCombatState.OrbQueue.Orbs[0])
            {
                return;
            }

            __result += loop.Amount;
        }
    }
}