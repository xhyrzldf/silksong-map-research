using System;
using HarmonyLib;
using TeamCherry.Localization;

namespace SkongMinimap.Patches
{
	// Token: 0x0200000A RID: 10
	[HarmonyPatch(typeof(DialogueBox))]
	internal class DialogueBoxPatches
	{
		// Token: 0x06000037 RID: 55 RVA: 0x000049E1 File Offset: 0x00002BE1
		[HarmonyPatch("StartConversation", new Type[]
		{
			typeof(LocalisedString),
			typeof(NPCControlBase),
			typeof(bool)
		})]
		[HarmonyPostfix]
		public static void StartConversation_Postfix()
		{
			SkongMinimapPlugin.Log.LogWarning("Conversation started 1");
			SkongMinimapPlugin.PauseMinimap(0.25f);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000049FF File Offset: 0x00002BFF
		[HarmonyPatch("StartConversation", new Type[]
		{
			typeof(LocalisedString),
			typeof(NPCControlBase),
			typeof(bool),
			typeof(DialogueBox.DisplayOptions),
			typeof(Action)
		})]
		[HarmonyPostfix]
		public static void StartConversation_Postfix2()
		{
			SkongMinimapPlugin.Log.LogWarning("Conversation started 2");
			SkongMinimapPlugin.PauseMinimap(0.25f);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004A1D File Offset: 0x00002C1D
		[HarmonyPatch("StartConversation", new Type[]
		{
			typeof(string),
			typeof(NPCControlBase),
			typeof(bool),
			typeof(DialogueBox.DisplayOptions),
			typeof(Action),
			typeof(Action)
		})]
		[HarmonyPostfix]
		public static void StartConversation_Postfix3()
		{
			SkongMinimapPlugin.PauseMinimap(0.25f);
		}
	}
}
