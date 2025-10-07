using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using GlobalEnums;
using SkongMinimap.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace SkongMinimap.MonoBehaviours
{
	// Token: 0x02000015 RID: 21
	public class MinimapViewportComponent : MonoBehaviour
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00004E88 File Offset: 0x00003088
		private void LoadSprites()
		{
			this.squareFillSprite = IMG2Sprite.LoadSprite("fill");
			this.circleFillSprite = IMG2Sprite.LoadSprite("fill-circle");
			this.defaultFrameSprite = IMG2Sprite.LoadSprite("frames-default");
			this.defaultFrameAllSprite = IMG2Sprite.LoadSprite("frames-default-allcorners");
			this.variantFrameSprite = IMG2Sprite.LoadSprite("frames-variant");
			this.variantFrameAllSprite = IMG2Sprite.LoadSprite("frames-variant-allcorners");
			this.radarDotSprite = IMG2Sprite.LoadSprite("radar-dot");
			this.redMarkerSprite = IMG2Sprite.LoadSprite("marker-red");
			this.yellowMarkerSprite = IMG2Sprite.LoadSprite("marker-yellow");
			this.silverMarkerSprite = IMG2Sprite.LoadSprite("marker-silver");
			this.blackMarkerSprite = IMG2Sprite.LoadSprite("marker-black");
			this.brownMarkerSprite = IMG2Sprite.LoadSprite("marker-brown");
			this.cocoonSprite = IMG2Sprite.LoadSprite("marker-cocoon");
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004F68 File Offset: 0x00003168
		public void Start()
		{
			this.radar = base.GetComponent<RadarManagerComponent>();
			this.viewportImage = base.GetComponent<Image>();
			this.LoadSprites();
			this.shape = SkongMinimapPlugin.MinimapFillShape.Value;
			this.useOutline = SkongMinimapPlugin.MinimapUseOutline.Value;
			this.viewportImage.sprite = ((this.shape == MinimapShape.Square) ? this.squareFillSprite : this.circleFillSprite);
			this.minimapCG = base.gameObject.AddComponent<CanvasGroup>();
			this.currentOpacity = SkongMinimapPlugin.MinimapOpacity.Value;
			this.UpdateOpacity();
			this.location = Assembly.GetExecutingAssembly().Location;
			this.directoryName = Path.GetDirectoryName(this.location);
			this.mask = base.gameObject.AddComponent<Mask>();
			this.InitOutline();
			this.InitFullMap();
			this.InitPlayerIcon();
			this.InitPosDisplay();
			this.InitFrames();
			this.InitCurrentMarkers();
			SkongMinimapPlugin.areaNameRect.SetAsLastSibling();
			SkongMinimapPlugin.compassScalerRect.SetAsLastSibling();
			SkongMinimapPlugin.compassScalerRect.gameObject.SetActive(false);
			SkongMinimapPlugin.UpdateAreaNameValue();
			SkongMinimapPlugin.UpdateMinimapScale();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005090 File Offset: 0x00003290
		private void InitCurrentMarkers()
		{
			WrappedVector2List[] placedMarkers = GameManager.instance.playerData.placedMarkers;
			this.lastPlacedMarkerCount = 0;
			for (int i = 0; i < placedMarkers.Length; i++)
			{
				foreach (Vector2 vector in placedMarkers[i].List)
				{
					this.CreateMarkerObject(vector, i);
					this.lastPlacedMarkerCount++;
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005128 File Offset: 0x00003328
		public void UpdateMarkers()
		{
			foreach (RectTransform rectTransform in this.markerRects)
			{
				bool flag = rectTransform != null;
				if (flag)
				{
					Object.Destroy(rectTransform.gameObject);
				}
			}
			this.markerRects.Clear();
			this.markerImages.Clear();
			this.InitCurrentMarkers();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000051B4 File Offset: 0x000033B4
		public void CreateMarkerObject(Vector2 pos, MapMarkerMenu.MarkerTypes markerType)
		{
			SkongMinimapPlugin.Log.LogWarning(string.Format("Added {0} marker at {1}!", markerType, pos));
			GameObject gameObject = new GameObject("Marker " + markerType.ToString());
			gameObject.transform.SetParent(this.mapRect.transform);
			Image image = gameObject.AddComponent<Image>();
			this.markerImages.Add(image);
			RectTransform rectTransform = image.rectTransform;
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.sizeDelta = new Vector2(32f, 32f);
			rectTransform.anchoredPosition = MinimapViewportComponent.WorldToMinimapPos(pos);
			image.color = Color.white;
			image.maskable = true;
			image.sprite = this.GetMarkerSprite(markerType);
			this.markerRects.Add(rectTransform);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000052C8 File Offset: 0x000034C8
		public void DeleteCocoonObject()
		{
			bool flag = MinimapViewportComponent.cocoonObject != null;
			if (flag)
			{
				Object.Destroy(MinimapViewportComponent.cocoonObject);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000052F4 File Offset: 0x000034F4
		public void CreateCocoonObject(Vector2 pos)
		{
			SkongMinimapPlugin.Log.LogWarning(string.Format("Added Cocoon marker at {0}!", pos));
			MinimapViewportComponent.cocoonObject = new GameObject("Cocoon Marker");
			MinimapViewportComponent.cocoonObject.transform.SetParent(this.mapRect.transform);
			Image image = MinimapViewportComponent.cocoonObject.AddComponent<Image>();
			RectTransform rectTransform = image.rectTransform;
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.sizeDelta = new Vector2(48f, 48f);
			rectTransform.anchoredPosition = MinimapViewportComponent.WorldToMinimapPos(pos);
			image.color = Color.white;
			image.maskable = true;
			image.sprite = this.cocoonSprite;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000053E0 File Offset: 0x000035E0
		private Sprite GetMarkerSprite(MapMarkerMenu.MarkerTypes markerType)
		{
			Sprite sprite = null;
			switch (markerType)
			{
			case 0:
				sprite = this.yellowMarkerSprite;
				break;
			case 1:
				sprite = this.silverMarkerSprite;
				break;
			case 2:
				sprite = this.redMarkerSprite;
				break;
			case 3:
				sprite = this.blackMarkerSprite;
				break;
			case 4:
				sprite = this.brownMarkerSprite;
				break;
			}
			return sprite;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005444 File Offset: 0x00003644
		public void UpdateRadarDots()
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005454 File Offset: 0x00003654
		private void InitRadarDot()
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005464 File Offset: 0x00003664
		private void InitOutline()
		{
			GameObject gameObject = new GameObject("Minimap Outline");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.transform.SetParent(base.transform);
			this.outlineImage = gameObject.AddComponent<Image>();
			this.outlineImage.maskable = false;
			this.outlineRect = this.outlineImage.rectTransform;
			this.outlineRect.anchorMin = new Vector2(0.5f, 0.5f);
			this.outlineRect.anchorMax = new Vector2(0.5f, 0.5f);
			this.outlineRect.pivot = new Vector2(0.5f, 0.5f);
			this.outlineRect.sizeDelta = new Vector2(260f, 260f);
			this.outlineRect.anchoredPosition = Vector2.zero;
			this.outlineSquareSprite = IMG2Sprite.LoadSprite("outline");
			this.outlineCircleSprite = IMG2Sprite.LoadSprite("outline-circle");
			this.outlineSquareDottedSprite = IMG2Sprite.LoadSprite("outline-dotted");
			this.outlineCircleDottedSprite = IMG2Sprite.LoadSprite("outline-circle-dotted");
			this.UpdateShape();
			this.UpdateOutlineSprite();
			this.UpdateOutlineColor();
			this.outlineImage.enabled = this.useOutline;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000055A4 File Offset: 0x000037A4
		private void InitFrames()
		{
			GameObject gameObject = new GameObject("Minimap Frames");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.SetAsLastSibling();
			this.framesImage = gameObject.AddComponent<Image>();
			this.framesImage.maskable = false;
			this.framesRect = this.framesImage.rectTransform;
			this.framesRect.anchorMin = new Vector2(0.5f, 0.5f);
			this.framesRect.anchorMax = new Vector2(0.5f, 0.5f);
			this.framesRect.pivot = new Vector2(0.5f, 0.5f);
			this.framesRect.sizeDelta = new Vector2(280f, 280f);
			this.framesRect.anchoredPosition = Vector2.zero;
			this.framesImage.color = Color.white;
			this.UpdateFrameSprite();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000056A4 File Offset: 0x000038A4
		public void UpdateOutlineColor()
		{
			bool flag = !this.outlineImage;
			if (!flag)
			{
				this.outlineImage.color = SkongMinimapPlugin.MinimapOutlineColor.Value;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000056DC File Offset: 0x000038DC
		public void UpdateOutlineSprite()
		{
			bool flag = this.shape == MinimapShape.Square;
			if (flag)
			{
				this.outlineImage.sprite = ((this.outlineType == MinimapOutline.Line) ? this.outlineSquareSprite : this.outlineSquareDottedSprite);
			}
			else
			{
				this.outlineImage.sprite = ((this.outlineType == MinimapOutline.Line) ? this.outlineCircleSprite : this.outlineCircleDottedSprite);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005744 File Offset: 0x00003944
		public void UpdateFrameSprite()
		{
			bool flag = this.framesImage == null;
			if (!flag)
			{
				switch (SkongMinimapPlugin.MinimapFrameType.Value)
				{
				case MinimapFrame.Default:
					this.framesImage.sprite = this.defaultFrameSprite;
					break;
				case MinimapFrame.Default4x:
					this.framesImage.sprite = this.defaultFrameAllSprite;
					break;
				case MinimapFrame.Variant:
					this.framesImage.sprite = this.variantFrameSprite;
					break;
				case MinimapFrame.Variant4x:
					this.framesImage.sprite = this.variantFrameAllSprite;
					break;
				case MinimapFrame.None:
					this.framesImage.sprite = null;
					this.framesImage.enabled = false;
					return;
				}
				this.framesImage.enabled = SkongMinimapPlugin.MinimapFillShape.Value == MinimapShape.Square;
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005815 File Offset: 0x00003A15
		public void ChangeUseOutline(bool useOutline)
		{
			this.useOutline = useOutline;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000581F File Offset: 0x00003A1F
		public void ChangeShape(MinimapShape shape)
		{
			this.shape = shape;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000582C File Offset: 0x00003A2C
		private void InitPosDisplay()
		{
			GameObject gameObject = new GameObject("Player Position Display");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.SetAsLastSibling();
			this.posDisplay = gameObject.AddComponent<Text>();
			this.posDisplay.maskable = false;
			this.posRect = this.posDisplay.rectTransform;
			this.posRect.anchorMin = new Vector2(0.5f, 0.5f);
			this.posRect.anchorMax = new Vector2(0.5f, 0.5f);
			this.posRect.pivot = new Vector2(0.5f, 0.5f);
			this.posRect.sizeDelta = new Vector2(256f, 256f);
			this.posRect.anchoredPosition = Vector2.zero;
			this.posDisplay.alignment = 6;
			this.posDisplay.text = "X: 0  Y: 0";
			this.posDisplay.fontSize = 16;
			this.posDisplay.color = Color.white;
			this.posDisplay.font = (SkongMinimapPlugin.UseFallbackFont.Value ? SkongMinimapPlugin.fallbackFont : SkongMinimapPlugin.silksongFont);
			SkongMinimapPlugin.UpdatePosDisplayDebug();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005978 File Offset: 0x00003B78
		public void UpdateUseOutline()
		{
			bool flag = this.outlineImage != null;
			if (flag)
			{
				this.outlineImage.enabled = this.useOutline;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000059AC File Offset: 0x00003BAC
		public void UpdateShape()
		{
			bool flag = this.viewportImage != null;
			if (flag)
			{
				bool flag2 = this.shape == MinimapShape.Square;
				if (flag2)
				{
					this.viewportImage.sprite = this.squareFillSprite;
					this.UpdateOutlineSprite();
					this.UpdateFrameSprite();
				}
				else
				{
					this.viewportImage.sprite = this.circleFillSprite;
					this.UpdateOutlineSprite();
					this.UpdateFrameSprite();
				}
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00005A1F File Offset: 0x00003C1F
		public void ChangeOutlineType(MinimapOutline outlineType)
		{
			this.outlineType = outlineType;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005A29 File Offset: 0x00003C29
		public void ChangeShowBG(bool value)
		{
			this.showBG = value;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00005A34 File Offset: 0x00003C34
		public void UpdateShowBG()
		{
			bool flag = this.mask;
			if (flag)
			{
				this.mask.showMaskGraphic = this.showBG;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00005A65 File Offset: 0x00003C65
		public void ChangeZoom(float mult)
		{
			MinimapViewportComponent.currentZoomMult = mult;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00005A6E File Offset: 0x00003C6E
		public void ChangeOpacity(float value)
		{
			this.currentOpacity = value;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005A78 File Offset: 0x00003C78
		public void UpdateZoom()
		{
			bool flag = this.mapRect;
			if (flag)
			{
				this.mapRect.sizeDelta = Vector2.one * (MinimapViewportComponent.currentZoomMult * 8000f);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00005AB8 File Offset: 0x00003CB8
		public void UpdateOpacity()
		{
			bool flag = this.minimapCG;
			if (flag)
			{
				this.minimapCG.alpha = this.currentOpacity;
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00005AEC File Offset: 0x00003CEC
		public void InitFullMap()
		{
			GameObject gameObject = new GameObject("Full Map");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.transform.SetParent(base.transform);
			this.mapImage = gameObject.AddComponent<RawImage>();
			this.mapImage.maskable = true;
			this.mapRect = this.mapImage.rectTransform;
			this.mapRect.anchorMin = new Vector2(0.5f, 0.5f);
			this.mapRect.anchorMax = new Vector2(0.5f, 0.5f);
			this.mapRect.pivot = new Vector2(0.5f, 0.5f);
			this.mapRect.sizeDelta = new Vector2(1600f, 1600f);
			this.mapRect.anchoredPosition = Vector2.zero;
			this.mapImage.color = Color.black;
			SkongMinimapPlugin.Log.LogInfo("Map viewport initiated");
			this.UpdateZoom();
			SkongMinimapPlugin.UpdateAreaNameValue();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00005BF4 File Offset: 0x00003DF4
		public void InitPlayerIcon()
		{
			GameObject gameObject = new GameObject("Player Icon");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.transform.SetParent(base.transform);
			this.playerIconImage = gameObject.AddComponent<Image>();
			gameObject.transform.SetAsLastSibling();
			this.playerIconRect = this.playerIconImage.rectTransform;
			this.playerIconRect.anchorMin = new Vector2(0.5f, 0.5f);
			this.playerIconRect.anchorMax = new Vector2(0.5f, 0.5f);
			this.playerIconRect.pivot = new Vector2(0.5f, 0.5f);
			this.playerIconRect.sizeDelta = new Vector2(48f, 48f);
			this.playerIconRect.anchoredPosition = Vector2.zero;
			this.noMapIcon = IMG2Sprite.LoadSprite("nomap");
			this.playerIcon = IMG2Sprite.LoadSprite("player");
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00005CEC File Offset: 0x00003EEC
		public void PauseMinimap(float duration)
		{
			base.StopAllCoroutines();
			try
			{
				this.minimapRoutine = base.StartCoroutine(TweenHelper.TweenFloatRoutine(() => this.minimapCG.alpha, delegate(float x)
				{
					this.minimapCG.alpha = x;
				}, 0f, duration));
			}
			catch (Exception ex)
			{
				SkongMinimapPlugin.Log.LogError("Error when pausing minimap: " + ex.Message);
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00005D64 File Offset: 0x00003F64
		public void ResumeMinimap(float duration, float delay)
		{
			try
			{
				bool flag = !this.minimapCG;
				if (!flag)
				{
					base.StopAllCoroutines();
					this.minimapCG.alpha = 0f;
					bool flag2 = !GameManager.instance.playerData.HasAnyMap;
					if (flag2)
					{
						this.minimapCG.alpha = 0f;
					}
					else
					{
						base.StartCoroutine(TweenHelper.TweenFloatRoutineWithDelay(() => this.minimapCG.alpha, delegate(float x)
						{
							this.minimapCG.alpha = x;
						}, this.currentOpacity, duration, delay));
					}
				}
			}
			catch (Exception ex)
			{
				SkongMinimapPlugin.Log.LogError("Error when resuming minimap: " + ex.Message);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005E2C File Offset: 0x0000402C
		public void LateUpdate()
		{
			bool flag = SkongMinimapPlugin.IsInGame && GameManager.instance.gameMap != null;
			if (flag)
			{
				Vector2 playerMapPosition = MinimapPlayerPositionHandler.GetPlayerMapPosition();
				this.posDisplay.text = " X: " + playerMapPosition.x.ToString("F1") + "  Y: " + playerMapPosition.y.ToString("F1");
				this.MoveMap(playerMapPosition.x * (MinimapViewportComponent.currentZoomMult * 150f) + MinimapViewportComponent.currentZoomMult * -390f, playerMapPosition.y * (MinimapViewportComponent.currentZoomMult * 150f) + MinimapViewportComponent.currentZoomMult * 345f);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005EE4 File Offset: 0x000040E4
		public void ChangeZone(bool hasCurrentMap, string areaName, string sceneName, MapZone zone)
		{
			GameManager instance = GameManager.instance;
			bool flag = this.mapImage == null || !instance;
			if (!flag)
			{
				if (hasCurrentMap)
				{
					Texture2D mapTextureByZone = SkongMinimapPlugin.textureBank.GetMapTextureByZone(areaName, sceneName, zone);
					bool flag2 = mapTextureByZone != null;
					if (flag2)
					{
						this.mapImage.texture = mapTextureByZone;
						this.mapImage.color = Color.white;
						ManualLogSource log = SkongMinimapPlugin.Log;
						string text = "Area map texture applied ";
						Texture2D texture2D = mapTextureByZone;
						log.LogInfo(text + ((texture2D != null) ? texture2D.ToString() : null));
					}
					else
					{
						this.mapImage.color = Color.black;
						ManualLogSource log2 = SkongMinimapPlugin.Log;
						string text2 = "Area map texture is null ";
						Texture2D texture2D2 = mapTextureByZone;
						log2.LogWarning(text2 + ((texture2D2 != null) ? texture2D2.ToString() : null));
					}
					bool flag3 = this.playerIconRect != null;
					if (flag3)
					{
						this.playerIconRect.sizeDelta = new Vector2(48f, 48f);
						this.playerIconImage.sprite = this.playerIcon;
						this.mapImage.enabled = true;
					}
				}
				else
				{
					this.mapImage.texture = null;
					bool flag4 = this.playerIconRect != null;
					if (flag4)
					{
						this.playerIconRect.sizeDelta = new Vector2(64f, 64f);
						this.playerIconImage.sprite = this.noMapIcon;
						this.mapImage.enabled = false;
					}
				}
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00006067 File Offset: 0x00004267
		public void ChangeCoefficient(float value)
		{
			this.coefficient = value;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00006071 File Offset: 0x00004271
		public void ChangeOffset(float x, float y)
		{
			this.xOffset = x;
			this.yOffset = y;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00006082 File Offset: 0x00004282
		public void MoveMap(float x, float y)
		{
			this.mapRect.anchoredPosition = new Vector2(-x, -y);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000609C File Offset: 0x0000429C
		public void MoveDot(int i)
		{
			bool isDead = this.radar.enemies[i].isDead;
			if (!isDead)
			{
				Vector2 mapPosition = MinimapPlayerPositionHandler.GetMapPosition(this.radar.enemies[i].transform.position);
				this.MoveDot(mapPosition.x * (MinimapViewportComponent.currentZoomMult * 150f) + MinimapViewportComponent.currentZoomMult * -390f, mapPosition.y * (MinimapViewportComponent.currentZoomMult * 151f) + MinimapViewportComponent.currentZoomMult * 346f, i);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006130 File Offset: 0x00004330
		public void MoveDot(float x, float y, int i)
		{
			this.dotRects[i].anchoredPosition = new Vector2(x, y);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000614C File Offset: 0x0000434C
		public static Vector2 WorldToMinimapPos(Vector2 world)
		{
			return new Vector2(world.x * (MinimapViewportComponent.currentZoomMult * 150f) + MinimapViewportComponent.currentZoomMult * -390f, world.y * (MinimapViewportComponent.currentZoomMult * 151f) + MinimapViewportComponent.currentZoomMult * 346f);
		}

		// Token: 0x04000089 RID: 137
		private Image viewportImage;

		// Token: 0x0400008A RID: 138
		private Sprite playerIcon;

		// Token: 0x0400008B RID: 139
		private Sprite noMapIcon;

		// Token: 0x0400008C RID: 140
		private Texture2D fullMapTex;

		// Token: 0x0400008D RID: 141
		private string location;

		// Token: 0x0400008E RID: 142
		private string directoryName;

		// Token: 0x0400008F RID: 143
		private CanvasGroup minimapCG;

		// Token: 0x04000090 RID: 144
		private Sprite squareFillSprite;

		// Token: 0x04000091 RID: 145
		private Sprite circleFillSprite;

		// Token: 0x04000092 RID: 146
		private Sprite defaultFrameSprite;

		// Token: 0x04000093 RID: 147
		private Sprite defaultFrameAllSprite;

		// Token: 0x04000094 RID: 148
		private Sprite variantFrameSprite;

		// Token: 0x04000095 RID: 149
		private Sprite variantFrameAllSprite;

		// Token: 0x04000096 RID: 150
		private Sprite redMarkerSprite;

		// Token: 0x04000097 RID: 151
		private Sprite yellowMarkerSprite;

		// Token: 0x04000098 RID: 152
		private Sprite silverMarkerSprite;

		// Token: 0x04000099 RID: 153
		private Sprite blackMarkerSprite;

		// Token: 0x0400009A RID: 154
		private Sprite brownMarkerSprite;

		// Token: 0x0400009B RID: 155
		private Sprite cocoonSprite;

		// Token: 0x0400009C RID: 156
		private RadarManagerComponent radar;

		// Token: 0x0400009D RID: 157
		private int lastPlacedMarkerCount = 0;

		// Token: 0x0400009E RID: 158
		private List<Image> markerImages = new List<Image>();

		// Token: 0x0400009F RID: 159
		private List<RectTransform> markerRects = new List<RectTransform>();

		// Token: 0x040000A0 RID: 160
		private static GameObject cocoonObject;

		// Token: 0x040000A1 RID: 161
		private List<Image> dotImages = new List<Image>();

		// Token: 0x040000A2 RID: 162
		private List<RectTransform> dotRects = new List<RectTransform>();

		// Token: 0x040000A3 RID: 163
		private Image outlineImage;

		// Token: 0x040000A4 RID: 164
		private RectTransform outlineRect;

		// Token: 0x040000A5 RID: 165
		private Sprite outlineSquareSprite;

		// Token: 0x040000A6 RID: 166
		private Sprite outlineSquareDottedSprite;

		// Token: 0x040000A7 RID: 167
		private Sprite outlineCircleSprite;

		// Token: 0x040000A8 RID: 168
		private Sprite outlineCircleDottedSprite;

		// Token: 0x040000A9 RID: 169
		private Sprite radarDotSprite;

		// Token: 0x040000AA RID: 170
		private Image framesImage;

		// Token: 0x040000AB RID: 171
		private RectTransform framesRect;

		// Token: 0x040000AC RID: 172
		private MinimapShape shape;

		// Token: 0x040000AD RID: 173
		private bool useOutline;

		// Token: 0x040000AE RID: 174
		public Text posDisplay;

		// Token: 0x040000AF RID: 175
		private RectTransform posRect;

		// Token: 0x040000B0 RID: 176
		private Mask mask;

		// Token: 0x040000B1 RID: 177
		private bool showBG = false;

		// Token: 0x040000B2 RID: 178
		private MinimapOutline outlineType;

		// Token: 0x040000B3 RID: 179
		private RawImage mapImage;

		// Token: 0x040000B4 RID: 180
		private RectTransform mapRect;

		// Token: 0x040000B5 RID: 181
		private Image playerIconImage;

		// Token: 0x040000B6 RID: 182
		private RectTransform playerIconRect;

		// Token: 0x040000B7 RID: 183
		private static float currentZoomMult = 1f;

		// Token: 0x040000B8 RID: 184
		private float currentOpacity = 1f;

		// Token: 0x040000B9 RID: 185
		private Coroutine minimapRoutine;

		// Token: 0x040000BA RID: 186
		private const float POS_COEFFICIENT = 150f;

		// Token: 0x040000BB RID: 187
		private const float OFFSET_X_COEFFICIENT = -390f;

		// Token: 0x040000BC RID: 188
		private const float OFFSET_Y_COEFFICIENT = 345f;

		// Token: 0x040000BD RID: 189
		private float coefficient = 1f;

		// Token: 0x040000BE RID: 190
		private float xOffset;

		// Token: 0x040000BF RID: 191
		private float yOffset;
	}
}
