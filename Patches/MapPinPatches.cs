using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x02000012 RID: 18
	[HarmonyPatch(typeof(MapPin))]
	internal class MapPinPatches
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00004DCD File Offset: 0x00002FCD
		[HarmonyPatch("AddPin")]
		[HarmonyPostfix]
		public static void AddPin_Postfix()
		{
		}
	}
}
