using System;
using GlobalEnums;
using UnityEngine;

namespace SkongMinimap.Utils
{
	// Token: 0x02000007 RID: 7
	public class MapTextureBank
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00003F0C File Offset: 0x0000210C
		public Texture2D GetMapTextureByZone(string areaName, string sceneName, MapZone zone)
		{
			SkongMinimapPlugin.Log.LogInfo("Trying to find which map to load: " + areaName + " - " + sceneName);
			Texture2D texture2D;
			switch (zone)
			{
			case 2:
			{
				bool flag = this.map_TheMarrow == null;
				if (flag)
				{
					this.map_TheMarrow = IMG2Sprite.LoadTextureFromBundle("themarrow");
				}
				texture2D = this.map_TheMarrow;
				goto IL_0699;
			}
			case 3:
			{
				bool flag2 = this.map_Greymoor == null;
				if (flag2)
				{
					this.map_Greymoor = IMG2Sprite.LoadTextureFromBundle("greymoor");
				}
				texture2D = this.map_Greymoor;
				goto IL_0699;
			}
			case 4:
			{
				bool flag3 = this.map_Shellwood == null;
				if (flag3)
				{
					this.map_Shellwood = IMG2Sprite.LoadTextureFromBundle("shellwood");
				}
				texture2D = this.map_Shellwood;
				goto IL_0699;
			}
			case 5:
			{
				bool flag4 = this.map_SandsOfKarak == null;
				if (flag4)
				{
					this.map_SandsOfKarak = IMG2Sprite.LoadTextureFromBundle("sandsofkarak");
				}
				texture2D = this.map_SandsOfKarak;
				goto IL_0699;
			}
			case 6:
			{
				bool flag5 = this.map_TheCitadel == null;
				if (flag5)
				{
					this.map_TheCitadel = IMG2Sprite.LoadTextureFromBundle("thecitadel");
				}
				texture2D = this.map_TheCitadel;
				goto IL_0699;
			}
			case 7:
			{
				bool flag6 = this.map_TheSlab == null;
				if (flag6)
				{
					this.map_TheSlab = IMG2Sprite.LoadTextureFromBundle("theslab");
				}
				texture2D = this.map_TheSlab;
				goto IL_0699;
			}
			case 9:
			{
				bool flag7 = this.map_SinnersRoad == null;
				if (flag7)
				{
					this.map_SinnersRoad = IMG2Sprite.LoadTextureFromBundle("sinnersroad");
				}
				texture2D = this.map_SinnersRoad;
				goto IL_0699;
			}
			case 10:
			{
				bool flag8 = this.map_Bellhart == null;
				if (flag8)
				{
					this.map_Bellhart = IMG2Sprite.LoadTextureFromBundle("bellhart");
				}
				texture2D = this.map_Bellhart;
				goto IL_0699;
			}
			case 11:
			{
				bool flag9 = this.map_HuntersMarch == null;
				if (flag9)
				{
					this.map_HuntersMarch = IMG2Sprite.LoadTextureFromBundle("huntersmarch");
				}
				texture2D = this.map_HuntersMarch;
				goto IL_0699;
			}
			case 12:
			{
				bool flag10 = this.map_BoneBottom == null;
				if (flag10)
				{
					this.map_BoneBottom = IMG2Sprite.LoadTextureFromBundle("bonebottom");
				}
				texture2D = this.map_BoneBottom;
				goto IL_0699;
			}
			case 13:
			{
				bool flag11 = this.map_MossGrotto == null;
				if (flag11)
				{
					this.map_MossGrotto = IMG2Sprite.LoadTextureFromBundle("mossgrotto");
				}
				texture2D = this.map_MossGrotto;
				goto IL_0699;
			}
			case 15:
			{
				bool flag12 = this.map_DeepDocks == null;
				if (flag12)
				{
					this.map_DeepDocks = IMG2Sprite.LoadTextureFromBundle("deepdocks");
				}
				texture2D = this.map_DeepDocks;
				goto IL_0699;
			}
			case 16:
			{
				bool flag13 = this.map_FarFields == null;
				if (flag13)
				{
					this.map_FarFields = IMG2Sprite.LoadTextureFromBundle("farfields");
				}
				texture2D = this.map_FarFields;
				goto IL_0699;
			}
			case 17:
			{
				bool flag14 = this.map_WeavenestAtla == null;
				if (flag14)
				{
					this.map_WeavenestAtla = IMG2Sprite.LoadTextureFromBundle("weavenestatla");
				}
				texture2D = this.map_WeavenestAtla;
				goto IL_0699;
			}
			case 20:
			{
				bool flag15 = this.map_WhisperingVaults == null;
				if (flag15)
				{
					this.map_WhisperingVaults = IMG2Sprite.LoadTextureFromBundle("whisperingvaults");
				}
				texture2D = ((sceneName.ToLower() == "library_02") ? this.map_TheCitadel : this.map_WhisperingVaults);
				goto IL_0699;
			}
			case 21:
			{
				bool flag16 = this.map_Verdania == null;
				if (flag16)
				{
					this.map_Verdania = IMG2Sprite.LoadTextureFromBundle("verdania");
				}
				texture2D = this.map_Verdania;
				goto IL_0699;
			}
			case 22:
			{
				bool flag17 = this.map_Underworks == null;
				if (flag17)
				{
					this.map_Underworks = IMG2Sprite.LoadTextureFromBundle("underworks");
				}
				texture2D = this.map_Underworks;
				goto IL_0699;
			}
			case 23:
			{
				bool flag18 = this.map_CogworkCore == null;
				if (flag18)
				{
					this.map_CogworkCore = IMG2Sprite.LoadTextureFromBundle("cogwork");
				}
				texture2D = this.map_CogworkCore;
				goto IL_0699;
			}
			case 24:
			{
				bool flag19 = this.map_MountFay == null;
				if (flag19)
				{
					this.map_MountFay = IMG2Sprite.LoadTextureFromBundle("mountfay");
				}
				texture2D = this.map_MountFay;
				goto IL_0699;
			}
			case 26:
			{
				bool flag20 = this.map_Whiteward == null;
				if (flag20)
				{
					this.map_Whiteward = IMG2Sprite.LoadTextureFromBundle("whiteward");
				}
				texture2D = this.map_Whiteward;
				goto IL_0699;
			}
			case 27:
			{
				bool flag21 = this.map_HighHalls == null;
				if (flag21)
				{
					this.map_HighHalls = IMG2Sprite.LoadTextureFromBundle("highhalls");
				}
				texture2D = this.map_HighHalls;
				goto IL_0699;
			}
			case 28:
			{
				bool flag22 = this.map_Memorium == null;
				if (flag22)
				{
					this.map_Memorium = IMG2Sprite.LoadTextureFromBundle("memorium");
				}
				texture2D = this.map_Memorium;
				goto IL_0699;
			}
			case 29:
			{
				bool flag23 = this.map_TheCradle == null;
				if (flag23)
				{
					this.map_TheCradle = IMG2Sprite.LoadTextureFromBundle("thecradle");
				}
				texture2D = this.map_TheCradle;
				goto IL_0699;
			}
			case 32:
			{
				bool flag24 = this.map_BlastedSteps == null;
				if (flag24)
				{
					this.map_BlastedSteps = IMG2Sprite.LoadTextureFromBundle("blastedsteps");
				}
				texture2D = this.map_BlastedSteps;
				goto IL_0699;
			}
			case 34:
			{
				bool flag25 = this.map_Wormways == null;
				if (flag25)
				{
					this.map_Wormways = IMG2Sprite.LoadTextureFromBundle("wormways");
				}
				texture2D = this.map_Wormways;
				goto IL_0699;
			}
			case 35:
			{
				bool flag26 = this.map_WispThicket == null;
				if (flag26)
				{
					this.map_WispThicket = IMG2Sprite.LoadTextureFromBundle("wispthicket");
				}
				texture2D = this.map_WispThicket;
				goto IL_0699;
			}
			case 36:
			{
				bool flag27 = this.map_Bilewater == null;
				if (flag27)
				{
					this.map_Bilewater = IMG2Sprite.LoadTextureFromBundle("bilewater");
				}
				texture2D = this.map_Bilewater;
				goto IL_0699;
			}
			case 37:
			{
				bool flag28 = this.map_TheAbyss == null;
				if (flag28)
				{
					this.map_TheAbyss = IMG2Sprite.LoadTextureFromBundle("theabyss");
				}
				texture2D = this.map_TheAbyss;
				goto IL_0699;
			}
			case 38:
			{
				bool flag29 = this.map_PutrifiedDucts == null;
				if (flag29)
				{
					this.map_PutrifiedDucts = IMG2Sprite.LoadTextureFromBundle("putrifiedducts");
				}
				texture2D = this.map_PutrifiedDucts;
				goto IL_0699;
			}
			case 40:
			{
				bool flag30 = this.map_GrandGate == null;
				if (flag30)
				{
					this.map_GrandGate = IMG2Sprite.LoadTextureFromBundle("grandgate");
				}
				texture2D = this.map_GrandGate;
				goto IL_0699;
			}
			}
			SkongMinimapPlugin.Log.LogInfo("Can't find area map: " + areaName + " - " + sceneName);
			texture2D = null;
			IL_0699:
			SkongMinimapPlugin.Log.LogInfo("Returning area map: " + areaName + " - " + sceneName);
			return texture2D;
		}

		// Token: 0x04000064 RID: 100
		public Texture2D map_MossGrotto = null;

		// Token: 0x04000065 RID: 101
		public Texture2D map_BoneBottom = null;

		// Token: 0x04000066 RID: 102
		public Texture2D map_Wormways = null;

		// Token: 0x04000067 RID: 103
		public Texture2D map_TheMarrow = null;

		// Token: 0x04000068 RID: 104
		public Texture2D map_DeepDocks = null;

		// Token: 0x04000069 RID: 105
		public Texture2D map_HuntersMarch = null;

		// Token: 0x0400006A RID: 106
		public Texture2D map_FarFields = null;

		// Token: 0x0400006B RID: 107
		public Texture2D map_Shellwood = null;

		// Token: 0x0400006C RID: 108
		public Texture2D map_Bellhart = null;

		// Token: 0x0400006D RID: 109
		public Texture2D map_SinnersRoad = null;

		// Token: 0x0400006E RID: 110
		public Texture2D map_WispThicket = null;

		// Token: 0x0400006F RID: 111
		public Texture2D map_BlastedSteps = null;

		// Token: 0x04000070 RID: 112
		public Texture2D map_PutrifiedDucts = null;

		// Token: 0x04000071 RID: 113
		public Texture2D map_GrandGate = null;

		// Token: 0x04000072 RID: 114
		public Texture2D map_Underworks = null;

		// Token: 0x04000073 RID: 115
		public Texture2D map_Bilewater = null;

		// Token: 0x04000074 RID: 116
		public Texture2D map_TheCitadel = null;

		// Token: 0x04000075 RID: 117
		public Texture2D map_WhisperingVaults = null;

		// Token: 0x04000076 RID: 118
		public Texture2D map_TheSlab = null;

		// Token: 0x04000077 RID: 119
		public Texture2D map_MountFay = null;

		// Token: 0x04000078 RID: 120
		public Texture2D map_HighHalls = null;

		// Token: 0x04000079 RID: 121
		public Texture2D map_CogworkCore = null;

		// Token: 0x0400007A RID: 122
		public Texture2D map_SandsOfKarak = null;

		// Token: 0x0400007B RID: 123
		public Texture2D map_Memorium = null;

		// Token: 0x0400007C RID: 124
		public Texture2D map_TheCradle = null;

		// Token: 0x0400007D RID: 125
		public Texture2D map_Whiteward = null;

		// Token: 0x0400007E RID: 126
		public Texture2D map_WeavenestAtla = null;

		// Token: 0x0400007F RID: 127
		public Texture2D map_TheAbyss = null;

		// Token: 0x04000080 RID: 128
		public Texture2D map_Verdania = null;

		// Token: 0x04000081 RID: 129
		public Texture2D map_Greymoor = null;
	}
}
