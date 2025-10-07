using System;
using SkongMinimap.Utils;
using UnityEngine;

namespace SkongMinimap.MonoBehaviours
{
	// Token: 0x02000014 RID: 20
	internal class CocoonCompassComponent : MonoBehaviour
	{
		// Token: 0x06000059 RID: 89 RVA: 0x00004E04 File Offset: 0x00003004
		public void LateUpdate()
		{
			bool flag = !SkongMinimapPlugin.IsInGame;
			if (!flag)
			{
				Vector2 playerMapPosition = MinimapPlayerPositionHandler.GetPlayerMapPosition();
				Vector2 normalized = (GameManager.instance.gameMap.GetCorpsePosition() - playerMapPosition).normalized;
				float num = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
				base.transform.localRotation = Quaternion.Euler(0f, 0f, num - 90f);
			}
		}
	}
}
