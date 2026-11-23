using HarmonyLib;
using RimWorld;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch(typeof(StorageSettingsClipboard), "PasteInto")]
public static class StorageSettingsClipboard_PasteInto
{
	private struct PasteState
	{
		public int Limit;

		public StoragePriority Priority;
	}

	private static void Prefix(StorageSettings s, out PasteState __state)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		__state = new PasteState
		{
			Limit = Limits.GetLimit(s),
			Priority = (StoragePriority)((s != null) ? ((int)s.Priority) : 0)
		};
	}

	private static void Postfix(StorageSettings s, PasteState __state)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!Limits.HasCopiedLimit || s == null)
		{
			return;
		}
		int copiedLimit = Limits.CopiedLimit;
		bool flag = Limits.SetLimitIfChanged(s, copiedLimit);
		if (copiedLimit >= 0)
		{
			if (__state.Limit < 0)
			{
				Limits.SetOriginalPriority(s, __state.Priority);
			}
			Limits.ForceCritical(s);
		}
		else if (__state.Limit >= 0)
		{
			Limits.RestorePriority(s);
		}
		if (flag)
		{
			Limits.NotifyStorageChanged(s);
		}
	}
}
