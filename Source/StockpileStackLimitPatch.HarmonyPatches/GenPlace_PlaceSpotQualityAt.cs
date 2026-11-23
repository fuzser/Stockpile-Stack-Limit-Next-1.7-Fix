using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch]
public static class GenPlace_PlaceSpotQualityAt
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(typeof(GenPlace), "PlaceSpotQualityAt", (Type[])null, (Type[])null);
	}

	private static bool Prefix(IntVec3 c, Map map, Thing thing)
	{
		// GenPlace probes cells outside the map while opening transport pods near
		// an edge. Let vanilla reject those cells before querying map grids.
		if (map == null || !c.InBounds(map))
		{
			return true;
		}

		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SlotGroup val = map.haulDestinationManager.SlotGroupAt(c);
		if (val == null)
		{
			return true;
		}
		if (Limits.EffectiveLimit(thing.def, val.Settings) < 0)
		{
			return true;
		}
		return Limits.SpaceLeftInCell(c, map, thing.def, thing) > 0;
	}
}
