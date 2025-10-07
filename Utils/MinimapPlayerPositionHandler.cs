using System;
using System.Reflection;
using UnityEngine;

namespace SkongMinimap.Utils
{
	// Token: 0x02000008 RID: 8
	internal class MinimapPlayerPositionHandler
	{
		// Token: 0x0600002D RID: 45 RVA: 0x000045D8 File Offset: 0x000027D8
		public static void UpdatePrivateFieldsFromGameMap()
		{
			bool flag = MinimapPlayerPositionHandler.GameMap_GetMapPosition == null;
			if (flag)
			{
				Type typeFromHandle = typeof(GameMap);
				BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic;
				MinimapPlayerPositionHandler.GameMap_GetMapPosition = typeFromHandle.GetMethod("GetMapPosition", bindingFlags, null, new Type[]
				{
					typeof(Vector2),
					typeof(GameMapScene),
					typeof(GameObject),
					typeof(Vector2),
					typeof(Vector2)
				}, null);
				MinimapPlayerPositionHandler.GameMap_CurrentScene = typeFromHandle.GetField("currentScene", bindingFlags);
				MinimapPlayerPositionHandler.GameMap_CurrentScenePos = typeFromHandle.GetField("currentScenePos", bindingFlags);
				MinimapPlayerPositionHandler.GameMap_CurrentSceneObj = typeFromHandle.GetField("currentSceneObj", bindingFlags);
				MinimapPlayerPositionHandler.GameMap_CurrentSceneSize = typeFromHandle.GetField("currentSceneSize", bindingFlags);
				MinimapPlayerPositionHandler.GameMap_MapZoneInfo = typeFromHandle.GetField("mapZoneInfo", bindingFlags);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000046B8 File Offset: 0x000028B8
		public static Vector2 GetPlayerMapPosition()
		{
			MinimapPlayerPositionHandler.UpdatePrivateFieldsFromGameMap();
			bool flag = SkongMinimapPlugin.IsInGame && MinimapPlayerPositionHandler.GameMap_GetMapPosition != null && MinimapPlayerPositionHandler.GameMap_CurrentScene != null && MinimapPlayerPositionHandler.GameMap_CurrentScenePos != null && MinimapPlayerPositionHandler.GameMap_CurrentSceneObj != null && MinimapPlayerPositionHandler.GameMap_CurrentSceneSize != null;
			Vector2 vector;
			if (flag)
			{
				GameMap gameMap = GameManager.instance.gameMap;
				gameMap.UpdateCurrentScene();
				vector = (Vector2)MinimapPlayerPositionHandler.GameMap_GetMapPosition.Invoke(gameMap, new object[]
				{
					HeroController.instance.transform.position,
					MinimapPlayerPositionHandler.GameMap_CurrentScene.GetValue(gameMap),
					(GameObject)MinimapPlayerPositionHandler.GameMap_CurrentSceneObj.GetValue(gameMap),
					(Vector2)MinimapPlayerPositionHandler.GameMap_CurrentScenePos.GetValue(gameMap),
					(Vector2)MinimapPlayerPositionHandler.GameMap_CurrentSceneSize.GetValue(gameMap)
				});
			}
			else
			{
				vector = Vector2.zero;
			}
			return vector;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000047C0 File Offset: 0x000029C0
		public static Vector2 GetMapPosition(Vector2 pos)
		{
			MinimapPlayerPositionHandler.UpdatePrivateFieldsFromGameMap();
			bool flag = SkongMinimapPlugin.IsInGame && MinimapPlayerPositionHandler.GameMap_GetMapPosition != null && MinimapPlayerPositionHandler.GameMap_CurrentScene != null && MinimapPlayerPositionHandler.GameMap_CurrentScenePos != null && MinimapPlayerPositionHandler.GameMap_CurrentSceneObj != null && MinimapPlayerPositionHandler.GameMap_CurrentSceneSize != null;
			Vector2 vector;
			if (flag)
			{
				GameMap gameMap = GameManager.instance.gameMap;
				gameMap.UpdateCurrentScene();
				vector = (Vector2)MinimapPlayerPositionHandler.GameMap_GetMapPosition.Invoke(gameMap, new object[]
				{
					pos,
					MinimapPlayerPositionHandler.GameMap_CurrentScene.GetValue(gameMap),
					(GameObject)MinimapPlayerPositionHandler.GameMap_CurrentSceneObj.GetValue(gameMap),
					(Vector2)MinimapPlayerPositionHandler.GameMap_CurrentScenePos.GetValue(gameMap),
					(Vector2)MinimapPlayerPositionHandler.GameMap_CurrentSceneSize.GetValue(gameMap)
				});
			}
			else
			{
				vector = Vector2.zero;
			}
			return vector;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000048B4 File Offset: 0x00002AB4
		public static Vector2 GetBoundSize()
		{
			Vector2 vector;
			try
			{
				GameMap gameMap = GameManager.instance.gameMap;
				GameMapScene gameMapScene = (GameMapScene)MinimapPlayerPositionHandler.GameMap_CurrentScene.GetValue(gameMap);
				vector = gameMapScene.BoundsSprite.bounds.size * gameMapScene.transform.localScale;
			}
			catch (Exception)
			{
				vector = Vector2.zero;
			}
			return vector;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000492C File Offset: 0x00002B2C
		public static Vector2 WorldToMinimap(Vector2 worldPos)
		{
			float num = worldPos.x * -196.2f - 222.3f;
			float num2 = worldPos.y * -155.75f - 416.5f;
			return new Vector2(num, num2);
		}

		// Token: 0x04000082 RID: 130
		private static MethodInfo GameMap_GetMapPosition;

		// Token: 0x04000083 RID: 131
		private static FieldInfo GameMap_CurrentScene;

		// Token: 0x04000084 RID: 132
		private static FieldInfo GameMap_CurrentSceneObj;

		// Token: 0x04000085 RID: 133
		private static FieldInfo GameMap_CurrentScenePos;

		// Token: 0x04000086 RID: 134
		private static FieldInfo GameMap_CurrentSceneSize;

		// Token: 0x04000087 RID: 135
		private static FieldInfo GameMap_MapZoneInfo;
	}
}
