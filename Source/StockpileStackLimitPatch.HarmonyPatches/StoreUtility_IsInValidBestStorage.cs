using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(StoreUtility), "IsInValidBestStorage")]
public static class StoreUtility_IsInValidBestStorage
{
	private static bool Prefix(Thing t, ref bool __result)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (t == null || !t.Spawned)
		{
			return true;
		}
		SlotGroup val = t.Map.haulDestinationManager.SlotGroupAt(t.Position);
		if (val == null || !((IHaulDestination)val.parent).Accepts(t))
		{
			return true;
		}
		if (Limits.ExcessCountFor(t) > 0)
		{
			__result = false;
			return false;
		}
		return true;
	}
}
