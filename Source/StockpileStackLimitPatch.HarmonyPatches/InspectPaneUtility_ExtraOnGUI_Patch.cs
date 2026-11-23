using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace StockpileStackLimitPatch.HarmonyPatches;

[HarmonyPatch]
public static class InspectPaneUtility_ExtraOnGUI_Patch
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(typeof(InspectPaneUtility), "ExtraOnGUI", (Type[])null, (Type[])null);
	}

	[HarmonyPostfix]
	public static void Postfix(IInspectPane pane)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Invalid comparison between Unknown and I4
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Invalid comparison between Unknown and I4
		try
		{
			if (!pane.AnythingSelected)
			{
				return;
			}
			object firstSelectedObject = Find.Selector.FirstSelectedObject;
			IStoreSettingsParent val = (IStoreSettingsParent)((firstSelectedObject is IStoreSettingsParent) ? firstSelectedObject : null);
			if (val == null || Find.Selector.NumSelected != 1)
			{
				return;
			}
			bool flag = false;
			if (pane.CurTabs != null)
			{
				foreach (InspectTabBase curTab in pane.CurTabs)
				{
					if (curTab is ITab_Storage && curTab.IsVisible)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			StorageSettings storeSettings = val.GetStoreSettings();
			if (storeSettings == null)
			{
				return;
			}
			int num = Limits.GetLimit(storeSettings);
			bool flag2 = num >= 0;
			bool flag3 = flag2;
			float num2 = 30f;
			float num3 = pane.PaneTopY - 30f;
			float num4 = 4f;
			Text.Font = (GameFont)1;
			TaggedString val2 = Translator.Translate("SSL.TotalLimit");
			float x = Text.CalcSize(val2.Resolve()).x;
			float num5 = 24f;
			float num6 = 6f;
			float num7 = 10f;
			float num8 = 80f;
			float num9 = x + num6 + num5 + num7 + num8;
			float num10 = (num2 - num5) / 2f;
			Rect val3 = new Rect(num4, num3, num9, num2);
			Widgets.BeginGroup(val3);
			Text.Anchor = (TextAnchor)5;
			Widgets.Label(new Rect(0f, 0f, x, num2), Translator.Translate("SSL.TotalLimit"));
			Text.Anchor = (TextAnchor)0;
			Widgets.Checkbox(x + num6, num10, ref flag3, num5, false, false, (Texture2D)null, (Texture2D)null);
			if (flag3)
			{
				if (!flag2)
				{
					num = 0;
				}
				Rect val4 = new Rect(x + num6 + num5 + num7, 0f, num8, num2);
				string text = ((num == 0) ? TaggedString.op_Implicit(Translator.Translate("SSL.PresetDefault")) : num.ToString());
				if (Widgets.ButtonText(val4, text, true, true, true, (Nullable)null))
				{
					OpenPresetMenu(storeSettings);
				}
			}
			Widgets.EndGroup();
			if (flag3 != flag2)
			{
				ApplyLimit(storeSettings, (!flag3) ? (-1) : 0);
			}
			if (Mouse.IsOver(val3) && ((int)Event.current.type == 0 || (int)Event.current.type == 1 || (int)Event.current.type == 6))
			{
				Event.current.Use();
			}
		}
		catch (Exception ex)
		{
			Log.Error("[Stockpile Stack Limit] ExtraOnGUI Postfix error: " + ex);
		}
	}

	private static void OpenPresetMenu(StorageSettings settings)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		List<int> list = SSLMod.Instance?.Settings?.Presets;
		if (list == null || list.Count == 0)
		{
			return;
		}
		int limit = Limits.GetLimit(settings);
		List<FloatMenuOption> list2 = new List<FloatMenuOption>();
		foreach (int item in list)
		{
			int capture = item;
			string text = ((item == 0) ? TaggedString.op_Implicit(Translator.Translate("SSL.PresetDefault")) : item.ToString());
			list2.Add(new FloatMenuOption(text, (Action)(() =>
			{
				ApplyLimit(settings, capture);
			}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		}
		if (limit > 0 && !list.Contains(limit))
		{
			int capture2 = limit;
			list2.Add(new FloatMenuOption($"{Translator.Translate("SSL.Other")}: {limit}", (Action)(() =>
			{
				ApplyLimit(settings, capture2);
			}), (MenuOptionPriority)4, (Action<Rect>)null, (Thing)null, 0f, (Func<Rect, bool>)null, (WorldObject)null, true, 0));
		}
		Find.WindowStack.Add((Window)new FloatMenu(list2));
	}

	private static void ApplyLimit(StorageSettings settings, int newLimit)
	{
		int limit = Limits.GetLimit(settings);
		if (Limits.SetLimitIfChanged(settings, newLimit))
		{
			if (newLimit >= 0)
			{
				Limits.ForceCritical(settings);
			}
			else if (limit >= 0 && newLimit < 0)
			{
				Limits.RestorePriority(settings);
			}
			Limits.NotifyStorageChanged(settings);
		}
	}
}
