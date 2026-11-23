using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace StockpileStackLimitPatch;

public class SSLMod : Mod
{
	private const int MaxPresets = 12;

	private static string addPresetBuffer = "10";

	private static int addPresetValue = 10;

	public static SSLMod Instance { get; private set; }

	public SSLSettings Settings { get; private set; }

	public SSLMod(ModContentPack content)
		: base(content)
	{
		Instance = this;
		Settings = ((Mod)this).GetSettings<SSLSettings>();
		if (Settings.NeedsRewrite())
		{
			((ModSettings)Settings).Write();
		}
	}

	public override string SettingsCategory()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return TaggedString.op_Implicit(Translator.Translate("SSL.SettingsCategory"));
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		Listing_Standard val = new Listing_Standard();
		((Listing)val).Begin(inRect);
		val.Label(Translator.Translate("SSL.PresetHeader"), -1f, (string)null);
		List<int> presets = Settings.Presets;
		int num = -1;
		for (int i = 0; i < presets.Count; i++)
		{
			int num2 = presets[i];
			bool flag = num2 == 0;
			string text = (flag ? TaggedString.op_Implicit(Translator.Translate("SSL.PresetDefault")) : num2.ToString());
			Rect rect = ((Listing)val).GetRect(30f, 1f);
			Widgets.Label(new Rect(rect.x, rect.y, rect.width - 80f, 30f), text);
			if (!flag)
			{
				if (Widgets.ButtonText(new Rect(rect.xMax - 80f, rect.y, 80f, 30f), TaggedString.op_Implicit(Translator.Translate("SSL.Remove")), true, true, true, (Nullable)null))
				{
					num = i;
				}
			}
			else
			{
				GUI.color = Color.grey;
				Widgets.Label(new Rect(rect.xMax - 80f, rect.y, 80f, 30f), Translator.Translate("SSL.Fixed"));
				GUI.color = Color.white;
			}
		}
		((Listing)val).Gap(6f);
		if (num >= 0 && presets.Count > 1)
		{
			presets.RemoveAt(num);
			((ModSettings)Settings).Write();
		}
		if (presets.Count < 12)
		{
			Rect rect2 = ((Listing)val).GetRect(30f, 1f);
			Widgets.TextFieldNumeric<int>(new Rect(rect2.x, rect2.y, 120f, 30f), ref addPresetValue, ref addPresetBuffer, 1f, 99999f);
			if (Widgets.ButtonText(new Rect(rect2.x + 130f, rect2.y, 100f, 30f), TaggedString.op_Implicit(Translator.Translate("SSL.Add")), true, true, true, (Nullable)null) && !presets.Contains(addPresetValue))
			{
				List<int> list = presets.ToList();
				list.Add(addPresetValue);
				list.Sort((int a, int b) =>
				{
					int num3 = ((a == 0) ? (-1) : a);
					int value = ((b == 0) ? (-1) : b);
					return num3.CompareTo(value);
				});
				Settings.Presets = list;
				((ModSettings)Settings).Write();
			}
		}
		else
		{
			val.Label(Translator.Translate("SSL.PresetCapReached"), -1f, (string)null);
		}
		((Listing)val).GapLine(12f);
		val.Label(Translator.Translate("SSL.PriorityBehavior"), -1f, (string)null);
		int priorityBehavior = Settings.PriorityBehavior;
		if (val.RadioButton(TaggedString.op_Implicit(Translator.Translate("SSL.PriorityCritical")), priorityBehavior == 0, 30f, (string)null, (float?)null))
		{
			Settings.PriorityBehavior = 0;
		}
		if (val.RadioButton(TaggedString.op_Implicit(Translator.Translate("SSL.PriorityPlusOne")), priorityBehavior == 1, 30f, (string)null, (float?)null))
		{
			Settings.PriorityBehavior = 1;
		}
		if (GUI.changed)
		{
			((ModSettings)Settings).Write();
		}
		((Listing)val).End();
	}
}
