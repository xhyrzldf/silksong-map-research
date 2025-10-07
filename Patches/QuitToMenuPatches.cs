using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x02000013 RID: 19
	[HarmonyPatch(typeof(QuitToMenu))]
	internal class QuitToMenuPatches
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00004DD9 File Offset: 0x00002FD9
		[HarmonyPatch("Start")]
		[HarmonyPostfix]
		public static void Start_Postfix()
		{
			SkongMinimapPlugin.Log.LogInfo("Minimap hidden");
			SkongMinimapPlugin.IsInGame = false;
			SkongMinimapPlugin.SetMinimapVisible(false);
		}
	}
}
