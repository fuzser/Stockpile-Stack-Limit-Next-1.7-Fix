using HarmonyLib;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(ThingUtility), "TryAbsorbStackNumToTake")]
public static class Thing_TryAbsorbStack
{
	public static void Postfix(Thing thing, Thing other, ref int __result)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (__result > 0 && thing != null && thing.Spawned)
		{
			Thing excludedThing = ((other != null && other.Spawned && other.Map == thing.Map && other.Position == thing.Position) ? other : null);
			int num = Limits.SpaceLeftInCell(thing.Position, thing.Map, thing.def, excludedThing);
			if (num < __result)
			{
				__result = num;
			}
		}
	}
}
