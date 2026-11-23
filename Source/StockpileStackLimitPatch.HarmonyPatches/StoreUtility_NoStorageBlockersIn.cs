using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(StoreUtility), "NoStorageBlockersIn")]
public static class StoreUtility_NoStorageBlockersIn
{
	private static void Postfix(ref bool __result, IntVec3 c, Map map, Thing thing)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (__result)
		{
			SlotGroup val = map.haulDestinationManager.SlotGroupAt(c);
			if (val != null && Limits.EffectiveLimit(thing.def, val.Settings) >= 0 && Limits.SpaceLeftInCell(c, map, thing.def) <= 0)
			{
				__result = false;
			}
		}
	}
}
