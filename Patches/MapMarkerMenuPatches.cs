using System;
using HarmonyLib;

namespace SkongMinimap.Patches
{
	// Token: 0x02000011 RID: 17
	[HarmonyPatch(typeof(MapMarkerMenu))]
	internal class MapMarkerMenuPatches
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00004D92 File Offset: 0x00002F92
		[HarmonyPatch("PlaceMarker")]
		[HarmonyPostfix]
		public static void PlaceMarker_Postfix()
		{
			SkongMinimapPlugin.UpdateCustomMarkers();
			SkongMinimapPlugin.Log.LogWarning("Placed a custom marker");
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004DAB File Offset: 0x00002FAB
		[HarmonyPatch("RemoveMarker")]
		[HarmonyPostfix]
		public static void RemoveMarker_Postfix()
		{
			SkongMinimapPlugin.UpdateCustomMarkers();
			SkongMinimapPlugin.Log.LogWarning("Removed a custom marker");
		}
	}
}
