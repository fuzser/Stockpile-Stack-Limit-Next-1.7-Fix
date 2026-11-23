using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch]
public static class Pawn_CarryTracker_TryDropCarriedThing
{
	private enum PuahReturnResult
	{
		NotAvailable,
		ReturnedToInventory,
		ResidualDropped,
		ResidualRetained
	}

	private static Type _compHauledType;

	private static MethodInfo _getHashSetMethod;

	private static bool _puahChecked;

	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(typeof(Pawn_CarryTracker), "TryDropCarriedThing", new Type[4]
		{
			typeof(IntVec3),
			typeof(ThingPlaceMode),
			typeof(Thing).MakeByRefType(),
			typeof(Action<Thing, int>)
		}, (Type[])null);
	}

	[HarmonyPriority(800)]
	private static bool Prefix(Pawn_CarryTracker __instance, IntVec3 dropLoc, ThingPlaceMode mode, ref Thing resultingThing, ref bool __result, Action<Thing, int> placedAction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)mode != 0)
		{
			return true;
		}
		Thing carriedThing = __instance.CarriedThing;
		if (carriedThing == null)
		{
			return true;
		}
		Map mapHeld = ((Thing)__instance.pawn).MapHeld;
		if (mapHeld == null)
		{
			return true;
		}
		SlotGroup val = mapHeld.haulDestinationManager.SlotGroupAt(dropLoc);
		if (val == null)
		{
			return true;
		}
		if (Limits.EffectiveLimit(carriedThing.def, val.Settings) < 0)
		{
			return true;
		}
		int num = Limits.SpaceLeftInCell(dropLoc, mapHeld, carriedThing.def, carriedThing);
		if (num <= 0)
		{
			ModCore.Debug($"TryDropCarriedThing FULL: {carriedThing.def} x{carriedThing.stackCount} at {dropLoc} (re-target)");
			resultingThing = null;
			__result = false;
			return false;
		}
		if (carriedThing.stackCount <= num)
		{
			return true;
		}
		int num2 = num;
		ModCore.Debug($"TryDropCarriedThing SPLIT: {carriedThing.def} x{carriedThing.stackCount} at {dropLoc} -> place {num2}, excess {carriedThing.stackCount - num2}");
		Thing dropped;
		switch (TryPuahReturnFlow(__instance, dropLoc, mode, num2, placedAction, out dropped))
		{
		case PuahReturnResult.ReturnedToInventory:
		case PuahReturnResult.ResidualDropped:
			resultingThing = dropped;
			__result = true;
			return false;
		case PuahReturnResult.ResidualRetained:
			resultingThing = dropped;
			__result = false;
			return false;
		default:
		{
			int num3 = carriedThing.stackCount - num2;
			Thing val2 = carriedThing.SplitOff(num3);
			Thing val3 = default;
			if (val2 != null && val2.stackCount > 0 && !GenDrop.TryDropSpawn(val2, dropLoc, mapHeld, (ThingPlaceMode)1, ref val3, (Action<Thing, int>)null, NonSslCellValidator(mapHeld), false))
			{
				carriedThing.TryAbsorbStack(val2, false);
				Log.Error($"[Stockpile Stack Limit] Could not safely place {num3} excess {carriedThing.def} near {dropLoc}; the full stack remains carried.");
				resultingThing = null;
				__result = false;
				return false;
			}
			return true;
		}
		}
	}

	private static void EnsurePuahTypes()
	{
		if (_puahChecked)
		{
			return;
		}
		_puahChecked = true;
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type type = assemblies[i].GetType("PickUpAndHaul.CompHauledToInventory");
				if (!(type == null))
				{
					_compHauledType = type;
					_getHashSetMethod = type.GetMethod("GetHashSet", Type.EmptyTypes);
					break;
				}
			}
		}
		catch
		{
		}
	}

	private static ThingOwner GetInventoryContainer(Pawn pawn)
	{
		return (ThingOwner)(object)pawn.inventory?.innerContainer;
	}

	private static HashSet<Thing> GetPuahCarriedSet(Pawn pawn)
	{
		if (_compHauledType == null)
		{
			return null;
		}
		ThingComp val = null;
		foreach (ThingComp allComp in ((ThingWithComps)pawn).AllComps)
		{
			if (_compHauledType.IsInstanceOfType(allComp))
			{
				val = allComp;
				break;
			}
		}
		if (val == null)
		{
			return null;
		}
		try
		{
			return _getHashSetMethod?.Invoke(val, null) as HashSet<Thing>;
		}
		catch
		{
			return null;
		}
	}

	private static PuahReturnResult TryPuahReturnFlow(Pawn_CarryTracker carry, IntVec3 dropLoc, ThingPlaceMode mode, int fits, Action<Thing, int> placedAction, out Thing dropped)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		dropped = null;
		EnsurePuahTypes();
		if (_compHauledType == null)
		{
			return PuahReturnResult.NotAvailable;
		}
		Pawn pawn = carry.pawn;
		ThingOwner inventoryContainer = GetInventoryContainer(pawn);
		HashSet<Thing> puahCarriedSet = GetPuahCarriedSet(pawn);
		if (inventoryContainer == null || puahCarriedSet == null)
		{
			return PuahReturnResult.NotAvailable;
		}
		if (!carry.TryDropCarriedThing(dropLoc, fits, mode, ref dropped, placedAction))
		{
			return PuahReturnResult.NotAvailable;
		}
		Thing carriedThing = carry.CarriedThing;
		if (carriedThing == null || carriedThing.stackCount <= 0)
		{
			return PuahReturnResult.ReturnedToInventory;
		}
		int stackCount = carriedThing.stackCount;
		Dictionary<Thing, int> inventoryBefore = SnapshotDefStacks(inventoryContainer, carriedThing.def);
		int num = inventoryContainer.TotalStackCountOfDef(carriedThing.def);
		Thing transferred = null;
		try
		{
			carry.innerContainer.TryTransferToContainer(carriedThing, inventoryContainer, stackCount, ref transferred, true);
		}
		catch (Exception value)
		{
			Log.Error($"[Stockpile Stack Limit] PUAH inventory return failed for {pawn}: {value}");
		}
		int num2 = inventoryContainer.TotalStackCountOfDef(carriedThing.def) - num;
		Thing val = FindTransferredThing(inventoryContainer, transferred, carriedThing.def, inventoryBefore);
		if (num2 > 0 && val != null)
		{
			puahCarriedSet.Add(val);
		}
		if (num2 == stackCount && carry.CarriedThing == null && val != null && puahCarriedSet.Contains(val))
		{
			return PuahReturnResult.ReturnedToInventory;
		}
		Log.Error($"[Stockpile Stack Limit] PUAH returned only {num2}/{stackCount} {carriedThing.def} to {pawn}'s inventory after a partial SSL drop.");
		Thing carriedThing2 = carry.CarriedThing;
		if (carriedThing2 == null || carriedThing2.stackCount <= 0)
		{
			return PuahReturnResult.ResidualDropped;
		}
		Map mapHeld = ((Thing)pawn).MapHeld;
		Thing val2 = default;
		if (mapHeld != null && carry.innerContainer.TryDrop(carriedThing2, dropLoc, mapHeld, (ThingPlaceMode)1, ref val2, (Action<Thing, int>)null, NonSslCellValidator(mapHeld)))
		{
			return PuahReturnResult.ResidualDropped;
		}
		Log.Error($"[Stockpile Stack Limit] Could not return or safely drop the remaining {carriedThing2.stackCount} {carriedThing2.def}; it stays in {pawn}'s carry container and the drop reports failure.");
		return PuahReturnResult.ResidualRetained;
	}

	private static Dictionary<Thing, int> SnapshotDefStacks(ThingOwner backpack, ThingDef def)
	{
		Dictionary<Thing, int> dictionary = new Dictionary<Thing, int>();
		for (int i = 0; i < backpack.Count; i++)
		{
			Thing val = backpack[i];
			if (val != null && !val.Destroyed && val.def == def)
			{
				dictionary[val] = val.stackCount;
			}
		}
		return dictionary;
	}

	private static Thing FindTransferredThing(ThingOwner backpack, Thing transferred, ThingDef def, Dictionary<Thing, int> inventoryBefore)
	{
		if (transferred != null && !transferred.Destroyed && backpack.Contains(transferred))
		{
			return transferred;
		}
		for (int i = 0; i < backpack.Count; i++)
		{
			Thing val = backpack[i];
			if (val != null && !val.Destroyed && val.def == def && (!inventoryBefore.TryGetValue(val, out var value) || val.stackCount > value))
			{
				return val;
			}
		}
		return null;
	}

	private static Predicate<IntVec3> NonSslCellValidator(Map map)
	{
		return (IntVec3 cell) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			SlotGroup val = map.haulDestinationManager.SlotGroupAt(cell);
			return val == null || Limits.GetLimit(val.Settings) < 0;
		};
	}
}
