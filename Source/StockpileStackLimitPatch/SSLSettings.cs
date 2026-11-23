using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace StockpileStackLimitPatch;

public class SSLSettings : ModSettings
{
	public List<int> Presets = new List<int> { 0, 1, 3, 5, 10, 75, 250 };

	public int PriorityBehavior;

	private static readonly int[] DefaultPresets = new int[7] { 0, 1, 3, 5, 10, 75, 250 };

	private int settingsVersion = 1;

	private bool rewritePending;

	public override void ExposeData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		if ((int)Scribe.mode == 1)
		{
			Migrate();
		}
		((ModSettings)this).ExposeData();
		Scribe_Values.Look<int>(ref settingsVersion, "settingsVersion", 0, false);
		Scribe_Collections.Look<int>(ref Presets, "presets", (LookMode)1, Array.Empty<object>());
		Scribe_Values.Look<int>(ref PriorityBehavior, "priorityBehavior", 0, false);
		if ((int)Scribe.mode != 1)
		{
			Migrate();
		}
	}

	public void Migrate()
	{
		if (Presets == null)
		{
			Presets = DefaultPresets.ToList();
			settingsVersion = 1;
			rewritePending = true;
		}
		if (settingsVersion < 1)
		{
			int[] defaultPresets = DefaultPresets;
			foreach (int item in defaultPresets)
			{
				if (!Presets.Contains(item))
				{
					Presets.Add(item);
					rewritePending = true;
				}
			}
			settingsVersion = 1;
			rewritePending = true;
		}
		if (GenCollection.Any<int>(Presets, (Predicate<int>)((int v) => v > 99999)))
		{
			Presets = Presets.Select((int v) => (v <= 99999) ? v : 99999).ToList();
			rewritePending = true;
		}
		if (GenCollection.Any<int>(Presets, (Predicate<int>)((int v) => v < 0)))
		{
			Presets = Presets.Where((int v) => v >= 0).ToList();
			rewritePending = true;
		}
		if (!Presets.Contains(0))
		{
			Presets.Insert(0, 0);
			rewritePending = true;
		}
		else if (Presets.IndexOf(0) != 0)
		{
			Presets.Remove(0);
			Presets.Insert(0, 0);
			rewritePending = true;
		}
		HashSet<int> hashSet = new HashSet<int>();
		List<int> list = new List<int>();
		foreach (int preset in Presets)
		{
			if (hashSet.Add(preset))
			{
				list.Add(preset);
			}
		}
		if (list.Count != Presets.Count)
		{
			Presets = list;
			rewritePending = true;
		}
		else
		{
			Presets = list;
		}
		List<int> list2 = Presets.OrderBy((int v) => (v != 0) ? v : (-1)).ToList();
		if (!list2.SequenceEqual(Presets))
		{
			Presets = list2;
			rewritePending = true;
		}
		else
		{
			Presets = list2;
		}
		if (Presets.Count > 12)
		{
			Presets = Presets.Take(12).ToList();
			rewritePending = true;
		}
		if (PriorityBehavior != 0 && PriorityBehavior != 1)
		{
			PriorityBehavior = 0;
			rewritePending = true;
		}
	}

	public bool NeedsRewrite()
	{
		return rewritePending;
	}
}
