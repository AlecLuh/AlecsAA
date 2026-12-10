using HarmonyLib;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace AlecsAA.AlecsAACode.Patches;

public class CrashLandingPatches
{
    [HarmonyPatch(typeof(CardModel), "CanonicalEnergyCost", MethodType.Getter)]
    public static class CrashLandingCostPatch
    {
        static void Postfix(CardModel __instance, ref int __result)
        {
            if (!AlecsAAConfig.CrashLanding)
            {
                return;
            }

            if (__instance is CrashLanding)
            {
                __result = 2;
            }
        }
    }

    [HarmonyPatch(typeof(CrashLanding), "CanonicalVars", MethodType.Getter)]
    public static class CrashLandingDamagePatch
    {
        static void Postfix(ref IEnumerable<DynamicVar> __result)
        {
            if (!AlecsAAConfig.CrashLanding)
            {
                return;
            }

            __result = new List<DynamicVar> { new DamageVar(27m, ValueProp.Move) };
        }
    }
    
    [HarmonyPatch(typeof(CrashLanding), "OnUpgrade")]
    public static class CrashLandingUpgradePatch
    {
        static bool Prefix(CrashLanding __instance)
        {
            if (!AlecsAAConfig.CrashLanding)
            {
                return true;
            }

            __instance.DynamicVars.Damage.UpgradeValueBy(8m);
            return false;
        }
    }
}