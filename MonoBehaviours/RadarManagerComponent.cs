using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SkongMinimap.MonoBehaviours
{
	// Token: 0x02000016 RID: 22
	internal class RadarManagerComponent : MonoBehaviour
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00006248 File Offset: 0x00004448
		public void Start()
		{
			this.minimapViewport = base.GetComponent<MinimapViewportComponent>();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00006257 File Offset: 0x00004457
		public void UpdateSceneEnemyList()
		{
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000625C File Offset: 0x0000445C
		private IEnumerator UpdateEnemyListRoutine()
		{
			yield return null;
			yield return null;
			yield return null;
			this.enemies.AddRange(Object.FindObjectsByType<HealthManager>(0, 0));
			yield return null;
			yield return null;
			yield return null;
			this.minimapViewport.UpdateRadarDots();
			yield break;
		}

		// Token: 0x040000C0 RID: 192
		public List<HealthManager> enemies = new List<HealthManager>();

		// Token: 0x040000C1 RID: 193
		private MinimapViewportComponent minimapViewport;
	}
}
