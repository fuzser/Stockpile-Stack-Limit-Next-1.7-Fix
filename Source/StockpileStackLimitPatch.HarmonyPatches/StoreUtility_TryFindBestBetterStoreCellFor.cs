using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(StoreUtility), "TryFindBestBetterStoreCellFor")]
public static class StoreUtility_TryFindBestBetterStoreCellFor
{
	private static void Prefix(Thing t, ref StoragePriority currentPriority)
	{
		if (t != null && t.Spawned && Limits.ExcessCountFor(t) > 0)
		{
			currentPriority = (StoragePriority)0;
		}
	}
}
