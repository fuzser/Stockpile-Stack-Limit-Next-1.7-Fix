using HarmonyLib;
using RimWorld;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(StorageSettingsClipboard), "Copy")]
public static class StorageSettingsClipboard_Copy
{
	private static void Postfix(StorageSettings s)
	{
		Limits.HasCopiedLimit = true;
		Limits.CopiedLimit = Limits.GetLimit(s);
	}
}
