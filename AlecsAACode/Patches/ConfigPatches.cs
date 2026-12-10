using AlecsAA.AlecsAACode.Cards;
using AlecsAA.AlecsAACode.Cards.Defect;
using AlecsAA.AlecsAACode.Cards.Necrobinder;
using AlecsAA.AlecsAACode.Cards.Regent;
using AlecsAA.AlecsAACode.Cards.Silent;
using AlecsAA.AlecsAACode.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.RelicCollection;

namespace AlecsAA.AlecsAACode.Patches;

public class ConfigPatches
{
    private static bool CardIsEnabled(CardModel card) => card switch
    {
        ClawMachine => AlecsAAConfig.ClawMachine,
        Conjure => AlecsAAConfig.Conjure,
        Doppelganger => AlecsAAConfig.Doppelganger,
        Flick => AlecsAAConfig.Flick,
        Freefall => AlecsAAConfig.Freefall,
        Hammers => AlecsAAConfig.Hammers,
        Retrograde => AlecsAAConfig.Retrograde,
        TurbulentTakeoff => AlecsAAConfig.TurbulentTakeoff,
        Vitrify => AlecsAAConfig.Vitrify,
        _ => true
    };
    
    internal static bool RelicIsEnabled(RelicModel relic) => relic switch
    {
        ChampionBelt => AlecsAAConfig.ChampionBelt,
        DeathWhistle => AlecsAAConfig.DeathWhistle,
        DuVuDoll => AlecsAAConfig.DuVuDoll,
        JestersHood => AlecsAAConfig.JestersHood,
        Matryoshka => AlecsAAConfig.Matryoshka,
        SolarPanel => AlecsAAConfig.SolarPanel,
        VolatileMemory => AlecsAAConfig.VolatileMemory,
        WristBlade => AlecsAAConfig.WristBlade,
        _ => true
    };
    
    private static bool AdjustmentIsEnabled(string cardId) => cardId switch
    {
        "CLAW" => AlecsAAConfig.Claw,
        "CRASH_LANDING" => AlecsAAConfig.CrashLanding,
        "DRUM_OF_BATTLE" => AlecsAAConfig.DrumOfBattle,
        "FORGOTTEN_RITUAL" => AlecsAAConfig.ForgottenRitual,
        "GENESIS" => AlecsAAConfig.Genesis,
        "LOOP" or "LOOP_POWER" => AlecsAAConfig.Loop,
        "ONE_FOR_ALL" => AlecsAAConfig.OneForAll,
        "POISONED_STAB" => AlecsAAConfig.PoisonedStab,
        "SLICE" => AlecsAAConfig.Slice,
        "SPECTRUM_SHIFT" => AlecsAAConfig.SpectrumShift,
        _ => false
    };
    
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.IsAllowedInRun))]
    internal static class CardIsAllowedInRunPatch
    {
        [HarmonyPostfix]
        static void Postfix(CardModel __instance, ref bool __result)
        {
            __result &= CardIsEnabled(__instance);
        }
    }

    [HarmonyPatch(typeof(CardModel), "ShouldShowInCardLibrary", MethodType.Getter)]
    internal static class CardShouldShowPatch
    {
        [HarmonyPostfix]
        static void Postfix(CardModel __instance, ref bool __result)
        {
            __result &= CardIsEnabled(__instance);
        }
    }
    
    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.IsAllowed))]
    internal static class RelicIsAllowedPatch
    {
        [HarmonyPostfix]
        static void Postfix(RelicModel __instance, ref bool __result)
        {
            __result &= RelicIsEnabled(__instance);
        }
    }
    
    [HarmonyPatch(typeof(NRelicCollectionCategory), "LoadRelicNodes")]
    internal static class HideRelicNodesPatch
    {
        [HarmonyPrefix]
        static void Prefix(ref IEnumerable<RelicModel> relics)
        {
            relics = relics.Where(RelicIsEnabled).ToList();
        }
    }

    [HarmonyPatch(typeof(NRelicCollection), nameof(NRelicCollection.AddRelics))]
    internal static class HideInspectRelicsPatch
    {
        [HarmonyPrefix]
        static void Prefix(ref IEnumerable<RelicModel> relics)
        {
            relics = relics.Where(RelicIsEnabled).ToList();
        }
    }
    
    [HarmonyPatch(typeof(LocTable), nameof(LocTable.GetRawText))]
    internal static class AdjustedTextPatch
    {
        [HarmonyPrefix]
        static void Prefix(LocTable __instance, ref string key)
        {
            string adjustedKey = "ALECSAA-" + key;
            if (AdjustmentIsEnabled(key.Split('.')[0]) && __instance.HasEntry(adjustedKey))
            {
                key = adjustedKey;
            }
        }
    }
}