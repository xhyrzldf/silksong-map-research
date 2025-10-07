using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x0200000F RID: 15
	[HarmonyPatch(typeof(HeroTalkAnimation))]
	internal class HeroTalkAnimationPatches
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00004D2F File Offset: 0x00002F2F
		[HarmonyPatch("EnterConversation")]
		[HarmonyPostfix]
		public static void EnterConversation_Postfix(NPCControlBase sourceNpc)
		{
			SkongMinimapPlugin.IsInConversation = true;
			SkongMinimapPlugin.CurrentConversingNPC = sourceNpc;
			SkongMinimapPlugin.Log.LogInfo("STARTED CONVERSATION WITH: " + sourceNpc.name);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00004D59 File Offset: 0x00002F59
		[HarmonyPatch("ExitConversation")]
		[HarmonyPostfix]
		public static void ExitConversation_Postfix()
		{
			SkongMinimapPlugin.ResumeMinimap(0.25f, 0f);
			SkongMinimapPlugin.IsInConversation = false;
		}
	}
}
