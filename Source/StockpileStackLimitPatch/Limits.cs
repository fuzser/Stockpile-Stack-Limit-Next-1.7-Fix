using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace StockpileStackLimitPatch;

public static class Limits
{
	private static readonly Dictionary<StorageSettings, int> limits = new Dictionary<StorageSettings, int>();

	private static readonly Dictionary<StorageSettings, StoragePriority> originalPriorities = new Dictionary<StorageSettings, StoragePriority>();

	public static int PriorityBehavior = 0;

	internal static bool HasCopiedLimit { get; set; }

	internal static int CopiedLimit { get; set; } = -1;

	public static int GetLimit(StorageSettings settings)
	{
		if (settings == null)
		{
			return -1;
		}
		if (limits.TryGetValue(settings, out var value))
		{
			return value;
		}
		return -1;
	}

	public static void SetLimit(StorageSettings settings, int limit)
	{
		SetLimitIfChanged(settings, limit);
	}

	internal static bool SetLimitIfChanged(StorageSettings settings, int limit)
	{
		if (settings == null)
		{
			return false;
		}
		int limit2 = GetLimit(settings);
		int num = ((limit < 0) ? (-1) : limit);
		if (limit2 == num)
		{
			return false;
		}
		if (num < 0)
		{
			limits.Remove(settings);
		}
		else
		{
			limits[settings] = num;
		}
		return true;
	}

	public static bool HasLimit(StorageSettings settings)
	{
		if (settings == null)
		{
			return false;
		}
		if (limits.TryGetValue(settings, out var value))
		{
			return value >= 0;
		}
		return false;
	}

	public static void ForceCritical(StorageSettings settings)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected I4, but got Unknown
		if (settings == null)
		{
			return;
		}
		try
		{
			SSLSettings sSLSettings = SSLMod.Instance?.Settings;
			if (sSLSettings != null)
			{
				PriorityBehavior = sSLSettings.PriorityBehavior;
			}
		}
		catch
		{
		}
		if (!originalPriorities.ContainsKey(settings))
		{
			originalPriorities[settings] = settings.Priority;
		}
		if (PriorityBehavior == 1)
		{
			int num = originalPriorities[settings] + 1;
			if (num > 5)
			{
				num = 5;
			}
			settings.Priority = (StoragePriority)(byte)num;
		}
		else
		{
			settings.Priority = (StoragePriority)5;
		}
	}

	public static void RestorePriority(StorageSettings settings)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (settings != null && originalPriorities.TryGetValue(settings, out var value))
		{
			settings.Priority = value;
			originalPriorities.Remove(settings);
		}
	}

	public static bool TryGetOriginalPriority(StorageSettings settings, out StoragePriority priority)
	{
		priority = (StoragePriority)0;
		if (settings == null)
		{
			return false;
		}
		return originalPriorities.TryGetValue(settings, out priority);
	}

	public static void SetOriginalPriority(StorageSettings settings, StoragePriority priority)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (settings != null)
		{
			originalPriorities[settings] = priority;
		}
	}

	public static bool HasStackLimit(Thing t)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!t.Spawned)
		{
			return false;
		}
		SlotGroup val = t.Map.haulDestinationManager.SlotGroupAt(t.Position);
		if (val == null)
		{
			return false;
		}
		return HasLimit(val.Settings);
	}

	public static bool HasStackLimit(SlotGroup slotGroup)
	{
		if (slotGroup == null)
		{
			return false;
		}
		return HasLimit(slotGroup.Settings);
	}

	public static bool Applies(ThingDef def)
	{
		if (def != null && def.stackLimit > 1)
		{
			return def.EverStorable(false);
		}
		return false;
	}

	internal static bool Applies(ThingDef def, StorageSettings settings)
	{
		int limit = GetLimit(settings);
		return Applies(def, limit);
	}

	private static bool Applies(ThingDef def, int configuredLimit)
	{
		if (def == null || configuredLimit < 0 || !def.EverStorable(false))
		{
			return false;
		}
		if (configuredLimit != 0)
		{
			return def.stackLimit > 1;
		}
		return true;
	}

	public static int CalculateStackLimit(Thing t)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (!t.Spawned)
		{
			return t.def.stackLimit;
		}
		SlotGroup val = t.Map.haulDestinationManager.SlotGroupAt(t.Position);
		if (val == null)
		{
			return t.def.stackLimit;
		}
		int limit = GetLimit(val.Settings);
		if (!Applies(t.def, limit))
		{
			return t.def.stackLimit;
		}
		if (limit == 0)
		{
			return 0;
		}
		return Mathf.Min(limit, t.def.stackLimit);
	}

	public static int CalculateStackLimit(Thing t, out SlotGroup slotGroup)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		slotGroup = null;
		if (!t.Spawned)
		{
			return t.def.stackLimit;
		}
		slotGroup = t.Map.haulDestinationManager.SlotGroupAt(t.Position);
		if (slotGroup == null)
		{
			return t.def.stackLimit;
		}
		int limit = GetLimit(slotGroup.Settings);
		if (!Applies(t.def, limit))
		{
			return t.def.stackLimit;
		}
		if (limit == 0)
		{
			return 0;
		}
		return Mathf.Min(limit, t.def.stackLimit);
	}

	public static int CalculateStackLimit(SlotGroup slotGroup)
	{
		if (slotGroup == null)
		{
			return 99999;
		}
		int limit = GetLimit(slotGroup.Settings);
		if (limit < 0)
		{
			return 99999;
		}
		if (limit == 0)
		{
			return 0;
		}
		return limit;
	}

	public static int CalculateStackLimit(StorageSettings settings)
	{
		if (settings == null)
		{
			return 99999;
		}
		int limit = GetLimit(settings);
		if (limit < 0)
		{
			return 99999;
		}
		if (limit == 0)
		{
			return 0;
		}
		return limit;
	}

	public static int EffectiveLimit(ThingDef def, SlotGroup slotGroup)
	{
		if (slotGroup == null)
		{
			return -1;
		}
		int limit = GetLimit(slotGroup.Settings);
		if (!Applies(def, limit))
		{
			return -1;
		}
		if (limit == 0)
		{
			return 0;
		}
		return Mathf.Min(limit, def.stackLimit);
	}

	public static int EffectiveLimit(ThingDef def, StorageSettings settings)
	{
		if (settings == null)
		{
			return -1;
		}
		int limit = GetLimit(settings);
		if (!Applies(def, limit))
		{
			return -1;
		}
		if (limit == 0)
		{
			return 0;
		}
		return Mathf.Min(limit, def.stackLimit);
	}

	internal static int SameDefTotalInCell(IntVec3 cell, Map map, ThingDef def, Thing excludedThing = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		List<Thing> thingList = GridsUtility.GetThingList(cell, map);
		for (int i = 0; i < thingList.Count; i++)
		{
			Thing val = thingList[i];
			if (val != excludedThing && val.def == def)
			{
				num += val.stackCount;
			}
		}
		return num;
	}

	public static int SpaceLeftInCell(IntVec3 cell, Map map, ThingDef def)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SpaceLeftInCell(cell, map, def, null);
	}

	internal static int SpaceLeftInCell(IntVec3 cell, Map map, ThingDef def, Thing excludedThing)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (map == null || def == null)
		{
			return 0;
		}
		SlotGroup slotGroup = map.haulDestinationManager.SlotGroupAt(cell);
		int num = EffectiveLimit(def, slotGroup);
		if (num < 0)
		{
			return def.stackLimit;
		}
		if (num == 0)
		{
			return 0;
		}
		int num2 = SameDefTotalInCell(cell, map, def, excludedThing);
		return Mathf.Max(0, num - num2);
	}

	internal static int ExcessCountFor(Thing thing)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (thing == null || !thing.Spawned)
		{
			return 0;
		}
		SlotGroup slotGroup = thing.Map.haulDestinationManager.SlotGroupAt(thing.Position);
		int num = EffectiveLimit(thing.def, slotGroup);
		if (num < 0)
		{
			return 0;
		}
		if (num == 0)
		{
			return thing.stackCount;
		}
		int num2 = 0;
		List<Thing> thingList = GridsUtility.GetThingList(thing.Position, thing.Map);
		for (int i = 0; i < thingList.Count; i++)
		{
			Thing val = thingList[i];
			if (val != thing && val.def == thing.def && val.thingIDNumber < thing.thingIDNumber)
			{
				num2 += val.stackCount;
			}
		}
		int num3 = Mathf.Min(thing.stackCount, Mathf.Max(0, num - num2));
		return thing.stackCount - num3;
	}

	internal static void NotifyStorageChanged(StorageSettings settings)
	{
		IStoreSettingsParent obj = settings?.owner;
		ISlotGroupParent val = (ISlotGroupParent)(object)((obj is ISlotGroupParent) ? obj : null);
		if (val != null)
		{
			SlotGroup slotGroup = val.GetSlotGroup();
			Map val2 = ((slotGroup != null) ? slotGroup.Map : null);
			if (val2 != null)
			{
				val2.listerHaulables.Notify_SlotGroupChanged(slotGroup);
				val2.listerMergeables.Notify_SlotGroupChanged(slotGroup);
			}
		}
	}
}
