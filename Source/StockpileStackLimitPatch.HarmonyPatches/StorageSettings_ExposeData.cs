using System.Xml;
using HarmonyLib;
using RimWorld;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(StorageSettings), "ExposeData")]
public static class StorageSettings_ExposeData
{
	private static void Postfix(StorageSettings __instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected I4, but got Unknown
		if ((int)Scribe.mode == 1)
		{
			int limit = Limits.GetLimit(__instance);
			if (limit >= 0)
			{
				Scribe.saver.WriteElement("stacklimit", limit.ToString());
			}
			if (Limits.TryGetOriginalPriority(__instance, out var priority))
			{
				Scribe.saver.WriteElement("originalPriority", ((int)priority).ToString());
			}
		}
		else
		{
			if ((int)Scribe.mode != 2)
			{
				return;
			}
			int num = ScribeExtractor.ValueFromNode<int>((XmlNode)Scribe.loader.curXmlParent["stacklimit"], -1);
			Limits.SetLimit(__instance, num);
			if (num >= 0)
			{
				int num2 = ScribeExtractor.ValueFromNode<int>((XmlNode)Scribe.loader.curXmlParent["originalPriority"], -1);
				if (num2 >= 0)
				{
					Limits.SetOriginalPriority(__instance, (StoragePriority)(byte)num2);
				}
			}
		}
	}
}
