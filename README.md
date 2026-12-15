# Stockpile Stack Limit Next — RimWorld 1.7 Fix

An independent RimWorld 1.7 compatibility fix for **Stockpile Stack Limit Next**.

Set a stack limit per cell in each stockpile zone. In RimWorld 1.6 and 1.7, a limit of `0` blocks storage in that zone. Disable the stack limit for the zone to restore vanilla storage behavior.

- In-game title: **Stockpile Stack Limit Next - 1.7 Fix (Continued)**
- Package ID: `worldleader.stockpilestacklimitnext`
- Maintainer: **WorldLeader**

## Fix

RimWorld may ask `GenPlace.PlaceSpotQualityAt` to evaluate cells outside the map when a transport pod opens near a map edge. The original Harmony prefix queried the haul destination grid before validating the cell, causing repeated `IndexOutOfRangeException` errors.

The 1.7 assembly now returns control to the base game for out-of-bounds cells before accessing map grids.

## Installation

Copy the repository folder into the RimWorld `Mods` directory and enable this mod together with Harmony. Do not enable another Stockpile Stack Limit variant at the same time.

If you also use Pick Up And Haul, load Stockpile Stack Limit Next after it.

## Development

- Runtime assembly: `1.7/Assemblies/StockpileStackLimitPatch.dll`
- Decompiled reference source: `Source/`
- Reproducible IL patcher: `BuildSupport/StockpileDllPatcher/`
- Target: RimWorld 1.7 / .NET 10

The patcher accepts the original mod DLL, RimWorld's `Assembly-CSharp.dll`, and an output path. The original DLL is not stored in the development backup directory in Git; the distributable patched DLL is included under `1.7`.

## Credits and licensing

Original work and later maintenance are credited in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). The applicable upstream MIT license texts are preserved in `Licenses/`. No claim is made over third-party assets beyond the rights granted by their respective authors.

---

这是 **Stockpile Stack Limit Next** 的 RimWorld 1.7 独立修复版。修复运输舱在地图边缘打开时，Mod 补丁访问越界网格导致的重复 `IndexOutOfRangeException`。请勿与其他 Stockpile Stack Limit 版本同时启用。

可以为各储存区设置每格堆叠数量上限。在 RimWorld 1.6 和 1.7 中，上限设为 `0` 会禁止该储存区存放物品。关闭该区的堆叠限制即可恢复原版行为。

需要 Harmony。同时使用 Pick Up And Haul 时，请把 Stockpile Stack Limit Next 排在其后。
