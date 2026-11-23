using System;
using HarmonyLib;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(Pawn_CarryTracker))]
public static class Pawn_CarryTracker_TryStartCarry
{
	[HarmonyPrefix]
	[HarmonyPatch("TryStartCarry", new Type[] { typeof(Thing) })]
	private static bool Prefix_NoCount(Pawn_CarryTracker __instance, Thing item, ref bool __result)
	{
		int num = Limits.ExcessCountFor(item);
		if (num <= 0)
		{
			return true;
		}
		ModCore.Debug($"TryStartCarry(Thing) pickup excess {num} from {item} stack={item.stackCount}");
		__result = __instance.TryStartCarry(item, num, true) > 0;
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch("TryStartCarry", new Type[]
	{
		typeof(Thing),
		typeof(int),
		typeof(bool)
	})]
	private static bool Prefix_WithCount(Pawn_CarryTracker __instance, Thing item, ref int count)
	{
		int num = Limits.ExcessCountFor(item);
		if (num > 0 && count > num)
		{
			ModCore.Debug($"TryStartCarry(Thing,int,bool) clamp pickup of {item} from {count} to excess {num}");
			count = num;
		}
		return true;
	}
}
