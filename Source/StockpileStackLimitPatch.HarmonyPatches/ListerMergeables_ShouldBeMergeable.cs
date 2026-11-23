using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(ListerMergeables), "ShouldBeMergeable")]
public static class ListerMergeables_ShouldBeMergeable
{
	private static void Postfix(Thing t, ref bool __result)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (__result && t.Spawned)
		{
			SlotGroup val = t.Map.haulDestinationManager.SlotGroupAt(t.Position);
			if (val != null && Limits.EffectiveLimit(t.def, val.Settings) >= 0 && Limits.SpaceLeftInCell(t.Position, t.Map, t.def) <= 0)
			{
				__result = false;
			}
		}
	}
}
