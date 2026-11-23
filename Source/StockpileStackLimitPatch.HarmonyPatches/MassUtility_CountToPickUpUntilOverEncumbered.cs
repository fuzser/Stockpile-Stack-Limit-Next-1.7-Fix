using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(MassUtility), "CountToPickUpUntilOverEncumbered")]
public static class MassUtility_CountToPickUpUntilOverEncumbered
{
	private static void Postfix(Thing thing, ref int __result)
	{
		int num = Limits.ExcessCountFor(thing);
		if (num > 0 && num < __result)
		{
			__result = num;
		}
	}
}
