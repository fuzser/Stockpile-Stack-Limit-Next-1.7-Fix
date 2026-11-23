using HarmonyLib;
using RimWorld;
using Verse.AI;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(HaulAIUtility), "HaulToCellStorageJob")]
public static class HaulAIUtility_HaulToCellStorageJob
{
	[HarmonyPriority(0)]
	private static void Postfix(ref Job __result)
	{
		if (__result?.def == JobDefOf.HaulToCell && __result.count <= 0)
		{
			__result = null;
		}
	}
}
