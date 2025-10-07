using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x0200000E RID: 14
	[HarmonyPatch(typeof(HeroController))]
	internal class HeroControllerPatches
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00004CF7 File Offset: 0x00002EF7
		[HarmonyPatch("CocoonBroken", new Type[]
		{
			typeof(bool),
			typeof(bool)
		})]
		[HarmonyPostfix]
		public static void CocoonBroken_Postfix()
		{
			SkongMinimapPlugin.Log.LogWarning("Cocoon broken!");
			SkongMinimapPlugin.compassScalerRect.gameObject.SetActive(false);
			SkongMinimapPlugin.minimapViewport.DeleteCocoonObject();
		}
	}
}
