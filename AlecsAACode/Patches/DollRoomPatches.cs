using AlecsAA.AlecsAACode.Relics;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;

namespace AlecsAA.AlecsAACode.Patches;

public class DollRoomPatches
{
	[HarmonyPatch(typeof(DollRoom))]
	public static class DollRoomPatch
	{
		private struct DollChoice : IComparable<DollChoice>
		{
			public RelicModel relic;

			public string descriptionKey;

			public int CompareTo(DollChoice other)
			{
				return relic.CompareTo(other.relic);
			}
		}

		private static readonly DollChoice[] _dolls = new DollChoice[5]
		{
			new DollChoice
			{
				relic = ModelDb.Relic<DaughterOfTheWind>(),
				descriptionKey = "DOLL_ROOM.pages.DAUGHTER_OF_WIND.description"
			},
			new DollChoice
			{
				relic = ModelDb.Relic<MrStruggles>(),
				descriptionKey = "DOLL_ROOM.pages.MR_STRUGGLES.description"
			},
			new DollChoice
			{
				relic = ModelDb.Relic<BingBong>(),
				descriptionKey = "DOLL_ROOM.pages.FABLE.description"
			},
			new DollChoice
			{ 
				relic = ModelDb.Relic<Matryoshka>(),
				descriptionKey = "DOLL_ROOM.pages.MATRYOSHKA.description"
			},
			new DollChoice
			{
				relic = ModelDb.Relic<DuVuDoll>(),
				descriptionKey = "DOLL_ROOM.pages.DU_VU_DOLL.description"
			}
		};
		
		private static List<DollChoice> EnabledDolls =>
			_dolls.Where(doll => ConfigPatches.RelicIsEnabled(doll.relic)).ToList();

		private static readonly Action<DollRoom> StopAudio =
			AccessTools.MethodDelegate<Action<DollRoom>>(AccessTools.Method(typeof(DollRoom), "StopAudio"));

		private static readonly Action<EventModel, LocString, IEnumerable<EventOption>> SetEventState =
			AccessTools.MethodDelegate<Action<EventModel, LocString, IEnumerable<EventOption>>>(
				AccessTools.Method(typeof(EventModel), "SetEventState"));

		private static readonly Action<EventModel, LocString> SetEventFinished =
			AccessTools.MethodDelegate<Action<EventModel, LocString>>(
				AccessTools.Method(typeof(EventModel), "SetEventFinished"));

		private static readonly Func<EventModel, string, LocString> L10NLookup =
			AccessTools.MethodDelegate<Func<EventModel, string, LocString>>(
				AccessTools.Method(typeof(EventModel), "L10NLookup"));

		[HarmonyPatch("ChooseRandom"), HarmonyPrefix]
		private static bool ChooseRandomPrefix(DollRoom __instance, ref Task __result)
		{
			__result = ChooseRandom(__instance);
			return false;
		}

		[HarmonyPatch("TakeSomeTime"), HarmonyPrefix]
		private static bool TakeSomeTimePrefix(DollRoom __instance, ref Task __result)
		{
			__result = TakeSomeTime(__instance);
			return false;
		}

		[HarmonyPatch("Examine"), HarmonyPrefix]
		private static bool ExaminePrefix(DollRoom __instance, ref Task __result)
		{
			__result = Examine(__instance);
			return false;
		}

		private static async Task ChooseRandom(DollRoom e)
		{
			await ChooseDollAndShowDescription(e, e.Rng.NextItem(EnabledDolls));
		}

		private static async Task TakeSomeTime(DollRoom e)
		{
			await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), e.Owner.Creature,
				(DamageVar)e.DynamicVars["TakeTimeHpLoss"], null, null, null);
			IEnumerable<DollChoice> enumerable = EnabledDolls.StableShuffle(e.Rng).Take(2);
			List<EventOption> list = new List<EventOption>();
			foreach (DollChoice item in enumerable)
			{
				list.Add(OptionFromChoice(e, item));
			}

			SetEventState(e, L10NLookup(e, "DOLL_ROOM.pages.TAKE_SOME_TIME.description"), list);
		}

		private static async Task Examine(DollRoom e)
		{
			await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), e.Owner.Creature,
				(DamageVar)e.DynamicVars["ExamineHpLoss"], null, null, null);
			IEnumerable<DollChoice> enumerable = EnabledDolls.ToList().StableShuffle(e.Rng);
			List<EventOption> list = new List<EventOption>();
			foreach (DollChoice item in enumerable)
			{
				list.Add(OptionFromChoice(e, item));
			}

			SetEventState(e, L10NLookup(e, "DOLL_ROOM.pages.EXAMINE.description"), list);
		}

		private static EventOption OptionFromChoice(DollRoom e, DollChoice choice)
		{
			LocString title = choice.relic.Title;
			LocString locString = L10NLookup(e, "DOLL_ROOM.pages.TAKE.options.TAKE.description");
			locString.Add("RelicName", choice.relic.Title);
			return new EventOption(e, Func, title, locString, choice.relic.Title.GetRawText(),
				HoverTipFactory.FromRelic(choice.relic)).WithOverridenHistoryName(choice.relic.Title);

			Task Func()
			{
				return ChooseDollAndShowDescription(e, choice);
			}
		}

		private static async Task ChooseDollAndShowDescription(DollRoom e, DollChoice choice)
		{
			StopAudio(e);
			await RelicCmd.Obtain(choice.relic.ToMutable(), e.Owner);
			SetEventFinished(e, L10NLookup(e, choice.descriptionKey));
		}
	}

	[HarmonyPatch(typeof(EventModel), "InitialPortraitPath", MethodType.Getter)]
	public static class DollRoomArtPatch
	{
		private const string NewArt = "res://AlecsAA/images/events/doll_room.png";

		private static void Postfix(EventModel __instance, ref string __result)
		{
			if (!AlecsAAConfig.Matryoshka && !AlecsAAConfig.DuVuDoll)
			{
				return;
			}
			
			if (__instance is DollRoom)
			{
				__result = NewArt;
			}
		}
	}
	
	[HarmonyPatch(typeof(DollRoom), "CanonicalVars", MethodType.Getter)]
	public static class DollCountVarPatch
	{
		static void Postfix(ref IEnumerable<DynamicVar> __result)
		{
			int dollCount = 3;

			if (AlecsAAConfig.Matryoshka)
			{
				dollCount++;
			}

			if (AlecsAAConfig.DuVuDoll)
			{
				dollCount++;
			}

			__result = __result.Append(new DynamicVar("DollCount", dollCount)).ToList();
		}
	}
}