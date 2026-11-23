using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch]
public static class PickUpAndHaul_CapacityAt
{
	private static bool Prepare()
	{
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				if (assemblies[i].GetType("PickUpAndHaul.WorkGiver_HaulToInventory") != null)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static MethodBase TargetMethod()
	{
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				Type type = assemblies[i].GetType("PickUpAndHaul.WorkGiver_HaulToInventory");
				if (type == null)
				{
					continue;
				}
				MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
				foreach (MethodInfo methodInfo in methods)
				{
					if (methodInfo.Name == "CapacityAt")
					{
						ParameterInfo[] parameters = methodInfo.GetParameters();
						if (parameters.Length == 3 && parameters[0].ParameterType == typeof(Thing))
						{
							return methodInfo;
						}
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static void Postfix(Thing thing, IntVec3 storeCell, Map map, ref int __result)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SlotGroup val = map.haulDestinationManager.SlotGroupAt(storeCell);
		if (val != null && Limits.EffectiveLimit(thing.def, val.Settings) >= 0)
		{
			int num = Limits.SpaceLeftInCell(storeCell, map, thing.def);
			if (num < __result)
			{
				__result = num;
			}
		}
	}
}
