using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x02000010 RID: 16
	[HarmonyPatch(typeof(InventoryMapManager))]
	internal class InventoryMapManagerPatches
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00004D7B File Offset: 0x00002F7B
		[HarmonyPatch("OnPaneStart")]
		[HarmonyPostfix]
		public static void OnPaneStart_Postfix()
		{
			SkongMinimapPlugin.PauseMinimap(0.1f);
		}
	}
}
