using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(GridsUtility), "GetItemStackSpaceLeftFor")]
public static class GridsUtility_GetItemStackSpaceLeftFor
{
	private static void Postfix(IntVec3 c, Map map, ThingDef itemDef, ref int __result)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SlotGroup val = map.haulDestinationManager.SlotGroupAt(c);
		if (val != null && Limits.EffectiveLimit(itemDef, val.Settings) >= 0)
		{
			int num = Limits.SpaceLeftInCell(c, map, itemDef);
			if (num < __result)
			{
				__result = num;
			}
		}
	}
}
