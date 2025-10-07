using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x0200000D RID: 13
	[HarmonyPatch(typeof(GameMap))]
	internal class GameMapPatches
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00004CA7 File Offset: 0x00002EA7
		[HarmonyPatch("TryOpenQuickMap")]
		[HarmonyPostfix]
		public static void TryOpenQuickMap_Postfix()
		{
			SkongMinimapPlugin.PauseMinimap(0.25f);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004CB8 File Offset: 0x00002EB8
		[HarmonyPatch("CloseQuickMap")]
		[HarmonyPostfix]
		public static void CloseQuickMap_Postfix()
		{
			bool flag = !GameManager.instance.playerData.isInventoryOpen;
			if (flag)
			{
				SkongMinimapPlugin.ResumeMinimap(0.25f, 0.1f);
			}
		}
	}
}
