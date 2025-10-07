using System;
using GlobalEnums;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x0200000C RID: 12
	[HarmonyPatch(typeof(GameManager))]
	internal class GameManagerPatches
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00004A8A File Offset: 0x00002C8A
		[HarmonyPatch("Awake")]
		[HarmonyPostfix]
		public static void Awake_Postfix(GameManager __instance)
		{
			SkongMinimapPlugin.Log.LogInfo("Minimap initiated");
			SkongMinimapPlugin.InitMinimap();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004AA4 File Offset: 0x00002CA4
		[HarmonyPatch("LoadGameFromUI", new Type[]
		{
			typeof(int),
			typeof(SaveGameData)
		})]
		[HarmonyPostfix]
		public static void LoadGameFromUI_Postfix(int saveSlot, SaveGameData saveGameData)
		{
			GameManagerPatches.isNewGame = false;
			float playTime = saveGameData.playerData.playTime;
			SkongMinimapPlugin.IsInGame = true;
			SkongMinimapPlugin.UpdateAreaNameValue();
			SkongMinimapPlugin.SetMinimapVisible(false);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004AD7 File Offset: 0x00002CD7
		[HarmonyPatch("StartNewGame")]
		[HarmonyPostfix]
		public static void StartNewGame_Postfix()
		{
			GameManagerPatches.isNewGame = true;
			SkongMinimapPlugin.IsInGame = true;
			SkongMinimapPlugin.UpdateAreaNameValue();
			SkongMinimapPlugin.SetMinimapVisible(false);
			SkongMinimapPlugin.PauseMinimap(0f);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004B00 File Offset: 0x00002D00
		[HarmonyPatch("SetPausedState")]
		[HarmonyPostfix]
		public static void SetPausedState_Postfix(bool value)
		{
			if (value)
			{
				SkongMinimapPlugin.PauseMinimap(0.25f);
			}
			else
			{
				SkongMinimapPlugin.ResumeMinimap(0.25f, 0f);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004B34 File Offset: 0x00002D34
		[HarmonyPatch("SetState")]
		[HarmonyPostfix]
		public static void SetState_Postfix(GameState newState)
		{
			if (newState != 6)
			{
				if (newState == 7)
				{
					SkongMinimapPlugin.PauseMinimap(0.25f);
				}
			}
			else
			{
				SkongMinimapPlugin.PauseMinimap(0.25f);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004B6C File Offset: 0x00002D6C
		[HarmonyPatch("PlayerDead")]
		[HarmonyPostfix]
		public static void PlayerDead_Postfix()
		{
			SkongMinimapPlugin.PauseMinimap(0.25f);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004B7C File Offset: 0x00002D7C
		[HarmonyPatch("OnNextLevelReady")]
		[HarmonyPostfix]
		public static void OnNextLevelReady_Postfix()
		{
			SkongMinimapPlugin.UpdateEnemyList();
			bool flag = !SkongMinimapPlugin.IsInGame || GameManager.instance.GameState == 7 || GameManager.instance.sceneName == "Cinematic_Stag_Travel";
			if (!flag)
			{
				bool flag2 = GameManagerPatches.isNewGame && GameManager.instance.lastSceneName == "Opening_Sequence";
				if (flag2)
				{
					GameManagerPatches.isNewGame = false;
				}
				else
				{
					bool isInCutscene = SkongMinimapPlugin.IsInCutscene;
					if (isInCutscene)
					{
						SkongMinimapPlugin.UpdateAreaNameValue();
					}
					else
					{
						SkongMinimapPlugin.SetMinimapVisible(true);
						SkongMinimapPlugin.ResumeMinimap(0.25f, 0.25f);
						SkongMinimapPlugin.UpdateAreaNameValue();
					}
				}
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004C1C File Offset: 0x00002E1C
		[HarmonyPatch("DoShopCloseGameMapUpdate")]
		[HarmonyPrefix]
		public static void DoShopCloseGameMapUpdate_Prefix()
		{
			bool didPurchaseMap = GameManager.instance.DidPurchaseMap;
			if (didPurchaseMap)
			{
				SkongMinimapPlugin.UpdateAreaNameValue();
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004C40 File Offset: 0x00002E40
		[HarmonyPatch("CheckMapAchievements")]
		[HarmonyPrefix]
		public static void CheckMapAchievements_Prefix()
		{
			SkongMinimapPlugin.UpdateAreaNameValue();
			bool flag = SkongMinimapPlugin.CurrentConversingNPC != null && SkongMinimapPlugin.CurrentConversingNPC.name.Contains("Map Machine");
			if (flag)
			{
				SkongMinimapPlugin.Log.LogWarning("Interacted with a Map Machine");
				SkongMinimapPlugin.ResumeMinimap(0.25f, 0.25f);
			}
		}

		// Token: 0x04000088 RID: 136
		private static bool isNewGame;
	}
}
