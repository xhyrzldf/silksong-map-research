using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x0200000B RID: 11
	[HarmonyPatch(typeof(GameCameras))]
	internal class GameCamerasPatches
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00004A34 File Offset: 0x00002C34
		[HarmonyPatch("OnCinematicBegin")]
		[HarmonyPostfix]
		public static void OnCinematicBegin_Postfix()
		{
			SkongMinimapPlugin.Log.LogInfo("Cinematic Started");
			SkongMinimapPlugin.IsInCutscene = true;
			SkongMinimapPlugin.PauseMinimap(0.25f);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004A58 File Offset: 0x00002C58
		[HarmonyPatch("OnCinematicEnd")]
		[HarmonyPostfix]
		public static void OnCinematicEnd_Postfix()
		{
			SkongMinimapPlugin.IsInCutscene = false;
			SkongMinimapPlugin.ResumeMinimap(0.25f, 0f);
			SkongMinimapPlugin.Log.LogInfo("Cinematic Ended");
		}
	}
}
