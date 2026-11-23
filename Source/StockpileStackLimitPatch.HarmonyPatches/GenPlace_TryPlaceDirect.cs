using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch]
public static class GenPlace_TryPlaceDirect
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(typeof(GenPlace), "TryPlaceDirect", (Type[])null, (Type[])null);
	}

	private static bool Prefix(Thing thing, IntVec3 loc, Map map)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (thing == null || map == null || (int)thing.def.category != 2)
		{
			return true;
		}
		SlotGroup val = map.haulDestinationManager.SlotGroupAt(loc);
		if (val == null)
		{
			return true;
		}
		if (Limits.EffectiveLimit(thing.def, val.Settings) < 0)
		{
			return true;
		}
		int num = Limits.SpaceLeftInCell(loc, map, thing.def, thing);
		bool flag = thing.stackCount <= num;
		if (!flag)
		{
			ModCore.Debug($"TryPlaceDirect BLOCK: {thing.def} x{thing.stackCount} at {loc}, space={num}");
		}
		return flag;
	}
}
