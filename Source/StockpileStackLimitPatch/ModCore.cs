using HarmonyLib;
using Verse;

namespace StockpileStackLimitPatch;

[StaticConstructorOnStartup]
public static class ModCore
{
	public const string Name = "Stockpile Stack Limit Patch";

	public static bool DebugLogging;

	public static void Debug(string msg)
	{
		if (DebugLogging)
		{
			Log.Message("[SSL] " + msg);
		}
	}

	static ModCore()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		new Harmony("StockpileStackLimitPatch").PatchAll();
		Log.Message("[Stockpile Stack Limit Patch] Loaded");
	}
}
