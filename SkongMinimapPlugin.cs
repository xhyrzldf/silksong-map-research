using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using GlobalEnums;
using HarmonyLib;
using SkongMinimap.MonoBehaviours;
using SkongMinimap.Utils;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace SkongMinimap
{
	// Token: 0x02000002 RID: 2
	[BepInPlugin("com.Wagyu.SkongMinimap", "SkongMinimap", "0.7.0")]
	public class SkongMinimapPlugin : BaseUnityPlugin
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void UpdateCustomMarkers()
		{
			bool flag = SkongMinimapPlugin.minimapViewport != null;
			if (flag)
			{
				SkongMinimapPlugin.minimapViewport.UpdateMarkers();
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000207C File Offset: 0x0000027C
		private void Awake()
		{
			SkongMinimapPlugin.location = Assembly.GetExecutingAssembly().Location;
			SkongMinimapPlugin.directoryName = Path.GetDirectoryName(SkongMinimapPlugin.location);
			SkongMinimapPlugin.Log = base.Logger;
			SkongMinimapPlugin.textureBank = new MapTextureBank();
			SkongMinimapPlugin.Active = base.Config.Bind<bool>("Core", SkongMinimapPlugin.ActiveKey, true, new ConfigDescription("Minimap UI active state", null, Array.Empty<object>()));
			SkongMinimapPlugin.ReloadConfigButton = base.Config.Bind<KeyCode>("Key Bindings", SkongMinimapPlugin.ReloadConfigButtonKey, 286, new ConfigDescription("Button to reload config file from disk", null, Array.Empty<object>()));
			SkongMinimapPlugin.ToggleMinimapButton = base.Config.Bind<KeyCode>("Key Bindings", SkongMinimapPlugin.ToggleMinimapButtonKey, 98, new ConfigDescription("Button to toggle the Minimap UI visibility", null, Array.Empty<object>()));
			SkongMinimapPlugin.AreaNameFontSize = base.Config.Bind<int>("Area Name Font", SkongMinimapPlugin.AreaNameFontSizeKey, 22, new ConfigDescription("Area Name Font Size", new AcceptableValueRange<int>(1, 128), Array.Empty<object>()));
			SkongMinimapPlugin.MinimapPositionX = base.Config.Bind<float>("Minimap Position", SkongMinimapPlugin.MinimapPositionXKey, 0.82f, new ConfigDescription("Minimap X Position", new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
			SkongMinimapPlugin.MinimapPositionY = base.Config.Bind<float>("Minimap Position", SkongMinimapPlugin.MinimapPositionYKey, 0.7f, new ConfigDescription("Minimap Y Position", new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
			SkongMinimapPlugin.AreaNameOffsetX = base.Config.Bind<float>("Area Name Offset", SkongMinimapPlugin.MinimapOffsetXKey, 0f, new ConfigDescription("Area Name X Offset", new AcceptableValueRange<float>(-300f, 300f), Array.Empty<object>()));
			SkongMinimapPlugin.AreaNameOffsetY = base.Config.Bind<float>("Area Name Offset", SkongMinimapPlugin.MinimapOffsetYKey, -155f, new ConfigDescription("Area Name Y Offset", new AcceptableValueRange<float>(-300f, 300f), Array.Empty<object>()));
			SkongMinimapPlugin.AreaNameDefaultColor = base.Config.Bind<Color>("Area Name Color", SkongMinimapPlugin.AreaNameDefaultColorKey, Color.white, new ConfigDescription("Area Name Default Color", null, Array.Empty<object>()));
			Color color;
			ColorUtility.TryParseHtmlString("#FFFFFFFF", ref color);
			SkongMinimapPlugin.MinimapOutlineColor = base.Config.Bind<Color>("Minimap Color", SkongMinimapPlugin.MinimapOutlineColorKey, color, new ConfigDescription("Minimap Outline Color", null, Array.Empty<object>()));
			Color color2;
			ColorUtility.TryParseHtmlString("#00000040", ref color2);
			SkongMinimapPlugin.MinimapBackgroundColor = base.Config.Bind<Color>("Minimap Color", SkongMinimapPlugin.MinimapBackgroundColorKey, color2, new ConfigDescription("Minimap Background Color", null, Array.Empty<object>()));
			SkongMinimapPlugin.UseFallbackFont = base.Config.Bind<bool>("Minimap Font", SkongMinimapPlugin.UseFallbackFontKey, false, new ConfigDescription("Use fallback font (Arial)", null, Array.Empty<object>()));
			SkongMinimapPlugin.AlwaysVisible = base.Config.Bind<bool>("Core", SkongMinimapPlugin.AlwaysVisibleKey, false, new ConfigDescription("Always show timer even on the Main Menu", null, Array.Empty<object>()));
			SkongMinimapPlugin.MinimapZoom = base.Config.Bind<float>("Minimap Zoom", SkongMinimapPlugin.MinimapZoomKey, 1f, new ConfigDescription("Minimap Zoom", new AcceptableValueRange<float>(0.1f, 1f), Array.Empty<object>()));
			SkongMinimapPlugin.MinimapOpacity = base.Config.Bind<float>("Minimap Opacity", SkongMinimapPlugin.MinimapOpacityKey, 0.95f, new ConfigDescription("Minimap Opacity", new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
			SkongMinimapPlugin.MinimapShowBG = base.Config.Bind<bool>("Minimap", SkongMinimapPlugin.MinimapShowBGKey, true, new ConfigDescription("Show Minimap Background", null, Array.Empty<object>()));
			SkongMinimapPlugin.MinimapUseOutline = base.Config.Bind<bool>("Style", SkongMinimapPlugin.MinimapUseOutlineKey, false, new ConfigDescription("Show minimap outline", null, Array.Empty<object>()));
			SkongMinimapPlugin.MinimapFillShape = base.Config.Bind<MinimapShape>("Style", SkongMinimapPlugin.MinimapFillShapeKey, MinimapShape.Square, new ConfigDescription("Choose minimap shape", null, Array.Empty<object>()));
			SkongMinimapPlugin.DebugShowPos = base.Config.Bind<bool>("Debug", SkongMinimapPlugin.DebugShowPosKey, false, new ConfigDescription("Show player position coords (Square map only)", null, Array.Empty<object>()));
			SkongMinimapPlugin.MinimapOutlineType = base.Config.Bind<MinimapOutline>("Style", SkongMinimapPlugin.MinimapOutlineTypeKey, MinimapOutline.Line, new ConfigDescription("Choose minimap outline type", null, Array.Empty<object>()));
			SkongMinimapPlugin.MinimapFrameType = base.Config.Bind<MinimapFrame>("Style", SkongMinimapPlugin.MinimapFrameTypeKey, MinimapFrame.Default, new ConfigDescription("Choose minimap frame type (Square map only)", null, Array.Empty<object>()));
			SkongMinimapPlugin.MinimapScale = base.Config.Bind<float>("Minimap Scale", SkongMinimapPlugin.MinimapScaleKey, 1f, new ConfigDescription("Minimap Scale", new AcceptableValueRange<float>(0.1f, 2f), Array.Empty<object>()));
			SkongMinimapPlugin.CocoonCompassOffsetX = base.Config.Bind<float>("Cocoon Compass", SkongMinimapPlugin.CocoonCompassOffsetXKey, 150f, new ConfigDescription("Cocoon Compass X", new AcceptableValueRange<float>(-300f, 300f), Array.Empty<object>()));
			SkongMinimapPlugin.CocoonCompassOffsetY = base.Config.Bind<float>("Cocoon Compass", SkongMinimapPlugin.CocoonCompassOffsetYKey, -32f, new ConfigDescription("Cocoon Compass Y Offset", new AcceptableValueRange<float>(-300f, 300f), Array.Empty<object>()));
			SkongMinimapPlugin.CocoonCompassRotationDebug = base.Config.Bind<float>("Cocoon Compass Debug", SkongMinimapPlugin.CocoonCompassRotationDebugKey, 0f, new ConfigDescription("Cocoon Compass Rotation Debug", new AcceptableValueRange<float>(0f, 360f), Array.Empty<object>()));
			SkongMinimapPlugin.CocoonCompassScale = base.Config.Bind<float>("Cocoon Compass", SkongMinimapPlugin.CocoonCompassScaleKey, 1f, new ConfigDescription("Cocoon Compass Scale", new AcceptableValueRange<float>(0.1f, 3f), Array.Empty<object>()));
			SkongMinimapPlugin.CocoonCompassOpacity = base.Config.Bind<float>("Cocoon Compass", SkongMinimapPlugin.CocoonCompassOpacityKey, 0.8f, new ConfigDescription("Cocoon Compass Opacity", new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
			SkongMinimapPlugin.Active.SettingChanged += this.ConfigSettingChanged;
			base.Config.ConfigReloaded += this.Config_ConfigReloaded;
			SkongMinimapPlugin.AreaNameFontSize.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapPositionX.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapPositionY.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.AreaNameOffsetX.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.AreaNameOffsetY.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.AreaNameDefaultColor.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapOutlineColor.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapBackgroundColor.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.UseFallbackFont.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.AlwaysVisible.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapOutlineColor.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapZoom.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapOpacity.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapShowBG.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapUseOutline.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapFillShape.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapOutlineType.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.DebugShowPos.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapFrameType.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.MinimapScale.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.CocoonCompassOffsetX.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.CocoonCompassOffsetY.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.CocoonCompassRotationDebug.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.CocoonCompassScale.SettingChanged += this.ConfigSettingChanged;
			SkongMinimapPlugin.CocoonCompassOpacity.SettingChanged += this.ConfigSettingChanged;
			base.Logger.LogInfo("SkongMinimap 0.7.0 is loading...");
			SkongMinimapPlugin.Harmony.PatchAll();
			base.Logger.LogInfo("SkongMinimap 0.7.0 is loaded.");
			this.InitCanvas();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000028F0 File Offset: 0x00000AF0
		private void InitCanvas()
		{
			GameObject gameObject = new GameObject("Skong Minimap Canvas");
			Object.DontDestroyOnLoad(gameObject);
			SkongMinimapPlugin.canvas = gameObject.AddComponent<Canvas>();
			CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
			canvasScaler.referenceResolution = new Vector2((float)Screen.width, (float)Screen.height);
			SkongMinimapPlugin.canvas.renderMode = 0;
			canvasScaler.uiScaleMode = 1;
			SkongMinimapPlugin.canvas.sortingOrder = 1000;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000295E File Offset: 0x00000B5E
		public static void UpdateEnemyList()
		{
			SkongMinimapPlugin.radar.UpdateSceneEnemyList();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000296C File Offset: 0x00000B6C
		public static void InitMinimap()
		{
			GameObject gameObject = new GameObject("Minimap Background");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.transform.SetParent(SkongMinimapPlugin.canvas.transform);
			SkongMinimapPlugin.backgroundImage = gameObject.AddComponent<Image>();
			SkongMinimapPlugin.backgroundRect = SkongMinimapPlugin.backgroundImage.rectTransform;
			SkongMinimapPlugin.backgroundRect.anchorMin = new Vector2(0f, 0f);
			SkongMinimapPlugin.backgroundRect.anchorMax = new Vector2(0f, 0f);
			SkongMinimapPlugin.backgroundRect.pivot = new Vector2(0f, 0f);
			SkongMinimapPlugin.backgroundRect.sizeDelta = new Vector2(256f, 256f);
			SkongMinimapPlugin.SetBackgroundColor(SkongMinimapPlugin.MinimapBackgroundColor.Value);
			SkongMinimapPlugin.radar = gameObject.AddComponent<RadarManagerComponent>();
			SkongMinimapPlugin.minimapViewport = gameObject.AddComponent<MinimapViewportComponent>();
			SkongMinimapPlugin.minimapViewport.ChangeZoom(SkongMinimapPlugin.MinimapZoom.Value);
			GameObject gameObject2 = new GameObject("Minimap");
			Object.DontDestroyOnLoad(gameObject2);
			gameObject2.transform.SetParent(SkongMinimapPlugin.backgroundRect.transform);
			SkongMinimapPlugin.areaNameDisplay = gameObject2.AddComponent<Text>();
			SkongMinimapPlugin.areaNameDisplay.maskable = false;
			SkongMinimapPlugin.areaNameRect = SkongMinimapPlugin.areaNameDisplay.rectTransform;
			SkongMinimapPlugin.areaNameRect.anchorMin = new Vector2(0f, 0f);
			SkongMinimapPlugin.areaNameRect.anchorMax = new Vector2(1f, 1f);
			SkongMinimapPlugin.areaNameRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.areaNameRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.UpdateAreaNameOffset();
			SkongMinimapPlugin.SetAreaNameColor(SkongMinimapPlugin.AreaNameDefaultColor.Value);
			SkongMinimapPlugin.silksongFont = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault((Font f) => f.name == "TrajanPro-Bold");
			SkongMinimapPlugin.fallbackFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
			SkongMinimapPlugin.UpdateFont();
			SkongMinimapPlugin.areaNameDisplay.fontStyle = 1;
			SkongMinimapPlugin.areaNameDisplay.alignment = 4;
			SkongMinimapPlugin.areaNameDisplay.horizontalOverflow = 1;
			SkongMinimapPlugin.areaNameDisplay.verticalOverflow = 1;
			Outline outline = gameObject2.AddComponent<Outline>();
			SkongMinimapPlugin.UpdateMinimapPosition();
			SkongMinimapPlugin.InitCocoonCompass();
			SkongMinimapPlugin.UpdateAreaNameFontSize(true);
			SkongMinimapPlugin.UpdateModVisible();
			SkongMinimapPlugin.SetMinimapVisible(false);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002BC8 File Offset: 0x00000DC8
		private static void InitCocoonCompass()
		{
			GameObject gameObject = new GameObject("Cocoon Compass Scaler");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.transform.SetParent(SkongMinimapPlugin.backgroundRect.transform);
			SkongMinimapPlugin.compassScalerRect = gameObject.AddComponent<RectTransform>();
			SkongMinimapPlugin.compassScalerRect.anchorMin = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassScalerRect.anchorMax = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassScalerRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassScalerRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassScalerRect.sizeDelta = new Vector2(128f, 128f);
			GameObject gameObject2 = new GameObject("Cocoon Compass Rotator");
			Object.DontDestroyOnLoad(gameObject2);
			gameObject2.transform.SetParent(gameObject.transform);
			SkongMinimapPlugin.compassRotatorRect = gameObject2.AddComponent<RectTransform>();
			SkongMinimapPlugin.compassRotatorRect.anchorMin = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRotatorRect.anchorMax = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRotatorRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRotatorRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRotatorRect.sizeDelta = new Vector2(128f, 128f);
			GameObject gameObject3 = new GameObject("Cocoon Compass BG");
			Object.DontDestroyOnLoad(gameObject3);
			gameObject3.transform.SetParent(gameObject2.transform);
			SkongMinimapPlugin.compassImage = gameObject3.AddComponent<Image>();
			SkongMinimapPlugin.compassImage.maskable = false;
			SkongMinimapPlugin.compassRect = SkongMinimapPlugin.compassImage.rectTransform;
			SkongMinimapPlugin.compassRect.anchorMin = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRect.anchorMax = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.compassRect.sizeDelta = new Vector2(128f, 128f);
			SkongMinimapPlugin.compassRect.anchoredPosition = new Vector2(0f, 13f);
			SkongMinimapPlugin.compassBGSprite = IMG2Sprite.LoadSprite("compass-bg");
			SkongMinimapPlugin.compassImage.sprite = SkongMinimapPlugin.compassBGSprite;
			SkongMinimapPlugin.compassCocoonSprite = IMG2Sprite.LoadSprite("compass-cocoon");
			GameObject gameObject4 = new GameObject("Cocoon Icon");
			Object.DontDestroyOnLoad(gameObject4);
			gameObject4.transform.SetParent(gameObject.transform);
			Image image = gameObject4.AddComponent<Image>();
			image.maskable = false;
			SkongMinimapPlugin.cocoonRect = image.rectTransform;
			SkongMinimapPlugin.cocoonRect.anchorMin = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.cocoonRect.anchorMax = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.cocoonRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.cocoonRect.pivot = new Vector2(0.5f, 0.5f);
			SkongMinimapPlugin.cocoonRect.sizeDelta = new Vector2(128f, 128f);
			SkongMinimapPlugin.cocoonRect.position = SkongMinimapPlugin.compassRect.position;
			SkongMinimapPlugin.compassCocoonSprite = IMG2Sprite.LoadSprite("compass-cocoon");
			image.sprite = SkongMinimapPlugin.compassCocoonSprite;
			SkongMinimapPlugin.UpdateCompassOffset();
			SkongMinimapPlugin.UpdateCompassRotation();
			SkongMinimapPlugin.UpdateCompassScale();
			SkongMinimapPlugin.compassCG = gameObject.AddComponent<CanvasGroup>();
			SkongMinimapPlugin.UpdateCompassOpacity();
			SkongMinimapPlugin.compassComponent = gameObject2.AddComponent<CocoonCompassComponent>();
			gameObject.SetActive(false);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002F7A File Offset: 0x0000117A
		public static void SetMinimapOutlineColor(Color color)
		{
			SkongMinimapPlugin.minimapViewport.UpdateOutlineColor();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002F88 File Offset: 0x00001188
		public static void SetMinimapOutlineDistance(Vector2 distance)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002F8B File Offset: 0x0000118B
		public static void UpdateFont()
		{
			SkongMinimapPlugin.areaNameDisplay.font = (SkongMinimapPlugin.UseFallbackFont.Value ? SkongMinimapPlugin.fallbackFont : SkongMinimapPlugin.silksongFont);
			SkongMinimapPlugin.UpdateAreaNameOffset();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002FB7 File Offset: 0x000011B7
		public static void UpdateMinimapPosition()
		{
			SkongMinimapPlugin.backgroundRect.anchoredPosition = new Vector2(SkongMinimapPlugin.MinimapPositionX.Value * (float)Screen.width, SkongMinimapPlugin.MinimapPositionY.Value * (float)Screen.height);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002FEC File Offset: 0x000011EC
		public static void UpdateAreaNameOffset()
		{
			SkongMinimapPlugin.areaNameRect.anchoredPosition = Vector3.up * SkongMinimapPlugin.AreaNameOffsetY.Value + Vector3.right * SkongMinimapPlugin.AreaNameOffsetX.Value + Vector3.down * (float)(SkongMinimapPlugin.UseFallbackFont.Value ? 0 : 3);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00003057 File Offset: 0x00001257
		public static void UpdateCompassOffset()
		{
			SkongMinimapPlugin.compassScalerRect.anchoredPosition = Vector3.up * SkongMinimapPlugin.CocoonCompassOffsetY.Value + Vector3.right * SkongMinimapPlugin.CocoonCompassOffsetX.Value;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003097 File Offset: 0x00001297
		public static void UpdateCompassScale()
		{
			SkongMinimapPlugin.compassScalerRect.localScale = Vector3.one * (SkongMinimapPlugin.CocoonCompassScale.Value / 2f);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000030BF File Offset: 0x000012BF
		public static void UpdateCompassRotation()
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000030C2 File Offset: 0x000012C2
		public static void UpdateAreaNameFontSize(bool updateText = false)
		{
			SkongMinimapPlugin.areaNameDisplay.fontSize = SkongMinimapPlugin.AreaNameFontSize.Value;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000030DA File Offset: 0x000012DA
		private static void ShowAreaName()
		{
			SkongMinimapPlugin.areaNameDisplay.enabled = true;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000030E9 File Offset: 0x000012E9
		private static void HideAreaName()
		{
			SkongMinimapPlugin.areaNameDisplay.enabled = false;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000030F8 File Offset: 0x000012F8
		private void Update()
		{
			bool keyDown = UnityInput.Current.GetKeyDown(SkongMinimapPlugin.ToggleMinimapButton.Value);
			if (keyDown)
			{
				SkongMinimapPlugin.Active.SetSerializedValue((!SkongMinimapPlugin.Active.Value).ToString());
			}
			bool isInGame = SkongMinimapPlugin.IsInGame;
			if (isInGame)
			{
				bool value = SkongMinimapPlugin.Active.Value;
				if (value)
				{
				}
			}
			bool keyDown2 = UnityInput.Current.GetKeyDown(SkongMinimapPlugin.ReloadConfigButton.Value);
			if (keyDown2)
			{
				base.Logger.LogInfo("Reloading config from disk...");
				base.Config.Reload();
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003194 File Offset: 0x00001394
		private void ConfigSettingChanged(object sender, EventArgs e)
		{
			SettingChangedEventArgs settingChangedEventArgs = e as SettingChangedEventArgs;
			bool flag = settingChangedEventArgs == null;
			if (!flag)
			{
				bool flag2 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.ActiveKey;
				if (flag2)
				{
					SkongMinimapPlugin.UpdateModVisible();
				}
				bool flag3 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.AreaNameFontSizeKey;
				if (flag3)
				{
					SkongMinimapPlugin.UpdateAreaNameFontSize(!SkongMinimapPlugin.IsInGame);
				}
				bool flag4 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapPositionXKey || settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapPositionYKey;
				if (flag4)
				{
					SkongMinimapPlugin.UpdateMinimapPosition();
				}
				bool flag5 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapOffsetXKey || settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapOffsetYKey;
				if (flag5)
				{
					SkongMinimapPlugin.UpdateAreaNameOffset();
				}
				bool flag6 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.AreaNameDefaultColorKey && !SkongMinimapPlugin.isPaused;
				if (flag6)
				{
					SkongMinimapPlugin.SetAreaNameColor(SkongMinimapPlugin.AreaNameDefaultColor.Value);
				}
				bool flag7 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapBackgroundColorKey;
				if (flag7)
				{
					SkongMinimapPlugin.SetBackgroundColor(SkongMinimapPlugin.MinimapBackgroundColor.Value);
				}
				bool flag8 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.UseFallbackFontKey;
				if (flag8)
				{
					SkongMinimapPlugin.UpdateFont();
				}
				bool flag9 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapFormatKey;
				if (flag9)
				{
					SkongMinimapPlugin.UpdateAreaNameFontSize(!SkongMinimapPlugin.IsInGame);
				}
				bool flag10 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapOutlineColorKey;
				if (flag10)
				{
					SkongMinimapPlugin.SetMinimapOutlineColor(SkongMinimapPlugin.MinimapOutlineColor.Value);
				}
				bool flag11 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapZoomKey;
				if (flag11)
				{
					this.UpdateMinimapZoom();
				}
				bool flag12 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapOpacityKey;
				if (flag12)
				{
					this.UpdateMinimapOpacity();
				}
				bool flag13 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapShowBGKey;
				if (flag13)
				{
					this.UpdateMinimapShowBG();
				}
				bool flag14 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapUseOutlineKey;
				if (flag14)
				{
					SkongMinimapPlugin.minimapViewport.ChangeUseOutline(SkongMinimapPlugin.MinimapUseOutline.Value);
					SkongMinimapPlugin.minimapViewport.UpdateUseOutline();
				}
				bool flag15 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapFillShapeKey;
				if (flag15)
				{
					SkongMinimapPlugin.minimapViewport.ChangeShape(SkongMinimapPlugin.MinimapFillShape.Value);
					SkongMinimapPlugin.minimapViewport.UpdateShape();
					SkongMinimapPlugin.UpdatePosDisplayDebug();
				}
				bool flag16 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.DebugShowPosKey;
				if (flag16)
				{
					SkongMinimapPlugin.UpdatePosDisplayDebug();
					SkongMinimapPlugin.UpdateAreaNameValue();
				}
				bool flag17 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapOutlineTypeKey;
				if (flag17)
				{
					SkongMinimapPlugin.UpdateMinimapOutlineType();
				}
				bool flag18 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapFrameTypeKey;
				if (flag18)
				{
					SkongMinimapPlugin.UpdateMinimapFrameType();
				}
				bool flag19 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.MinimapScaleKey;
				if (flag19)
				{
					SkongMinimapPlugin.UpdateMinimapScale();
				}
				bool flag20 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.CocoonCompassOffsetXKey || settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.CocoonCompassOffsetYKey;
				if (flag20)
				{
					SkongMinimapPlugin.UpdateCompassOffset();
				}
				bool flag21 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.CocoonCompassRotationDebugKey;
				if (flag21)
				{
					SkongMinimapPlugin.UpdateCompassRotation();
				}
				bool flag22 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.CocoonCompassScaleKey;
				if (flag22)
				{
					SkongMinimapPlugin.UpdateCompassScale();
				}
				bool flag23 = settingChangedEventArgs.ChangedSetting.Definition.Key == SkongMinimapPlugin.CocoonCompassOpacityKey;
				if (flag23)
				{
					SkongMinimapPlugin.UpdateCompassOpacity();
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003600 File Offset: 0x00001800
		public static void UpdateMinimapScale()
		{
			bool flag = SkongMinimapPlugin.backgroundRect != null;
			if (flag)
			{
				SkongMinimapPlugin.backgroundRect.transform.localScale = Vector2.one * SkongMinimapPlugin.MinimapScale.Value;
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003648 File Offset: 0x00001848
		public static void UpdateMinimapFrameType()
		{
			bool flag = SkongMinimapPlugin.minimapViewport != null;
			if (flag)
			{
				SkongMinimapPlugin.minimapViewport.UpdateShape();
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003672 File Offset: 0x00001872
		public static void UpdateMinimapOutlineType()
		{
			SkongMinimapPlugin.minimapViewport.ChangeOutlineType(SkongMinimapPlugin.MinimapOutlineType.Value);
			SkongMinimapPlugin.minimapViewport.UpdateOutlineSprite();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003698 File Offset: 0x00001898
		public static void UpdatePosDisplayDebug()
		{
			SkongMinimapPlugin.areaNameDisplay.lineSpacing = (SkongMinimapPlugin.DebugShowPos.Value ? 0.65f : 1f);
			SkongMinimapPlugin.minimapViewport.posDisplay.enabled = SkongMinimapPlugin.DebugShowPos.Value && SkongMinimapPlugin.MinimapFillShape.Value == MinimapShape.Square;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000036F5 File Offset: 0x000018F5
		private void UpdateMinimapShowBG()
		{
			SkongMinimapPlugin.minimapViewport.ChangeShowBG(SkongMinimapPlugin.MinimapShowBG.Value);
			SkongMinimapPlugin.minimapViewport.UpdateShowBG();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003718 File Offset: 0x00001918
		private void UpdateMinimapOpacity()
		{
			SkongMinimapPlugin.minimapViewport.ChangeOpacity(SkongMinimapPlugin.MinimapOpacity.Value);
			SkongMinimapPlugin.minimapViewport.UpdateOpacity();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000373B File Offset: 0x0000193B
		private void UpdateMinimapZoom()
		{
			SkongMinimapPlugin.minimapViewport.ChangeZoom(SkongMinimapPlugin.MinimapZoom.Value);
			SkongMinimapPlugin.minimapViewport.UpdateZoom();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000375E File Offset: 0x0000195E
		public static void UpdateModVisible()
		{
			SkongMinimapPlugin.canvas.gameObject.SetActive(SkongMinimapPlugin.Active.Value);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000377B File Offset: 0x0000197B
		public static void SetMinimapVisible(bool value)
		{
			SkongMinimapPlugin.backgroundRect.gameObject.SetActive(value || SkongMinimapPlugin.AlwaysVisible.Value);
			SkongMinimapPlugin.areaNameDisplay.enabled = value || SkongMinimapPlugin.AlwaysVisible.Value;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000037B9 File Offset: 0x000019B9
		private void Config_ConfigReloaded(object sender, EventArgs e)
		{
			base.Logger.LogInfo("Config reloaded from disk");
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000037CD File Offset: 0x000019CD
		public static void SetBackgroundColor(Color color)
		{
			SkongMinimapPlugin.backgroundImage.color = color;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000037DC File Offset: 0x000019DC
		public static void SetAreaNameColor(Color color)
		{
			SkongMinimapPlugin.areaNameDisplay.color = color;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000037EC File Offset: 0x000019EC
		public static void UpdateAreaNameValue()
		{
			GameMap gameMap = GameManager.instance.gameMap;
			bool flag = !gameMap;
			if (!flag)
			{
				MapZone currentMapZone = gameMap.GetCurrentMapZone();
				bool flag2 = gameMap.HasAnyMapForZone(currentMapZone);
				string text = Language.Get(currentMapZone.ToString(), "Map Zones").Replace("<br>", string.Empty);
				SkongMinimapPlugin.areaNameDisplay.text = (flag2 ? text : "");
				bool value = SkongMinimapPlugin.DebugShowPos.Value;
				if (value)
				{
					Text text2 = SkongMinimapPlugin.areaNameDisplay;
					text2.text += string.Format("\n <size={0}>{1}</size>", SkongMinimapPlugin.areaNameDisplay.fontSize / 2, currentMapZone.ToString());
				}
				SkongMinimapPlugin.minimapViewport.ChangeZone(flag2, text, GameManager.instance.sceneName, currentMapZone);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000038D0 File Offset: 0x00001AD0
		public static void PauseMinimap(float duration)
		{
			bool flag = SkongMinimapPlugin.minimapViewport;
			if (flag)
			{
				SkongMinimapPlugin.minimapViewport.PauseMinimap(duration);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000038FA File Offset: 0x00001AFA
		private static void UpdateCompassOpacity()
		{
			SkongMinimapPlugin.compassCG.alpha = SkongMinimapPlugin.CocoonCompassOpacity.Value;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003914 File Offset: 0x00001B14
		public static void ResumeMinimap(float duration, float delay)
		{
			bool flag = SkongMinimapPlugin.minimapViewport;
			if (flag)
			{
				SkongMinimapPlugin.minimapViewport.ResumeMinimap(duration, delay);
				PlayerData playerData = GameManager.instance.playerData;
				bool flag2 = playerData.HeroCorpseScene != string.Empty;
				if (flag2)
				{
					bool flag3 = !SkongMinimapPlugin.compassScalerRect.gameObject.activeInHierarchy;
					if (flag3)
					{
						ManualLogSource log = SkongMinimapPlugin.Log;
						string text = "FOUND COCOON AT ";
						Vector2 heroDeathScenePos = playerData.HeroDeathScenePos;
						log.LogWarning(text + heroDeathScenePos.ToString());
						SkongMinimapPlugin.compassScalerRect.gameObject.SetActive(true);
						bool flag4 = SkongMinimapPlugin.minimapViewport != null;
						if (flag4)
						{
							SkongMinimapPlugin.minimapViewport.CreateCocoonObject(GameManager.instance.gameMap.GetCorpsePosition());
						}
					}
				}
				else
				{
					SkongMinimapPlugin.Log.LogWarning("NO COCOON");
					SkongMinimapPlugin.compassScalerRect.gameObject.SetActive(false);
					SkongMinimapPlugin.minimapViewport.DeleteCocoonObject();
				}
			}
		}

		// Token: 0x04000001 RID: 1
		public static bool IsInCutscene = false;

		// Token: 0x04000002 RID: 2
		public static bool IsInConversation = false;

		// Token: 0x04000003 RID: 3
		public static NPCControlBase CurrentConversingNPC;

		// Token: 0x04000004 RID: 4
		private const string MyGUID = "com.Wagyu.SkongMinimap";

		// Token: 0x04000005 RID: 5
		private const string PluginName = "SkongMinimap";

		// Token: 0x04000006 RID: 6
		private const string VersionString = "0.7.0";

		// Token: 0x04000007 RID: 7
		public static string ActiveKey = "Is Minimap Active";

		// Token: 0x04000008 RID: 8
		public static string ToggleMinimapButtonKey = "Toggle Minimap Button";

		// Token: 0x04000009 RID: 9
		public static string ReloadConfigButtonKey = "Reload Config Button";

		// Token: 0x0400000A RID: 10
		public static string AreaNameFontSizeKey = "Minimap Font Size";

		// Token: 0x0400000B RID: 11
		public static string MinimapPositionXKey = "Minimap X Position";

		// Token: 0x0400000C RID: 12
		public static string MinimapPositionYKey = "Minimap Y Position";

		// Token: 0x0400000D RID: 13
		public static string MinimapOffsetXKey = "Area Name X Offset";

		// Token: 0x0400000E RID: 14
		public static string MinimapOffsetYKey = "Area Name Y Offset";

		// Token: 0x0400000F RID: 15
		public static string AreaNameDefaultColorKey = "Area Name Default Color";

		// Token: 0x04000010 RID: 16
		public static string MinimapOutlineColorKey = "Minimap Outline Color";

		// Token: 0x04000011 RID: 17
		public static string MinimapBackgroundColorKey = "Minimap Background Color";

		// Token: 0x04000012 RID: 18
		public static string UseFallbackFontKey = "Use Fallback Font";

		// Token: 0x04000013 RID: 19
		public static string AlwaysVisibleKey = "Always Visible";

		// Token: 0x04000014 RID: 20
		public static string MinimapFormatKey = "Minimap Format";

		// Token: 0x04000015 RID: 21
		public static string MinimapZoomKey = "Minimap Zoom";

		// Token: 0x04000016 RID: 22
		public static string MinimapOpacityKey = "Minimap Opacity";

		// Token: 0x04000017 RID: 23
		public static string MinimapShowBGKey = "Minimap Show Background";

		// Token: 0x04000018 RID: 24
		public static string MinimapUseOutlineKey = "Minimap Use Outline";

		// Token: 0x04000019 RID: 25
		public static string MinimapOutlineTypeKey = "Minimap Outline Type";

		// Token: 0x0400001A RID: 26
		public static string MinimapFillShapeKey = "Minimap Shape";

		// Token: 0x0400001B RID: 27
		public static string DebugShowPosKey = "Debug Show Pos";

		// Token: 0x0400001C RID: 28
		public static string MinimapFrameTypeKey = "Minimap Frame Type";

		// Token: 0x0400001D RID: 29
		public static string MinimapScaleKey = "Minimap Scale";

		// Token: 0x0400001E RID: 30
		public static string CocoonCompassOffsetXKey = "Cocoon Compass X Offset";

		// Token: 0x0400001F RID: 31
		public static string CocoonCompassOffsetYKey = "Cocoon Compass Y Offset";

		// Token: 0x04000020 RID: 32
		public static string CocoonCompassRotationDebugKey = "Cocoon Compass Rotation Debug";

		// Token: 0x04000021 RID: 33
		public static string CocoonCompassScaleKey = "Cocoon Compass Scale";

		// Token: 0x04000022 RID: 34
		public static string CocoonCompassOpacityKey = "Cocoon Compass Opacity";

		// Token: 0x04000023 RID: 35
		public static ConfigEntry<bool> Active;

		// Token: 0x04000024 RID: 36
		public static ConfigEntry<KeyCode> ToggleMinimapButton;

		// Token: 0x04000025 RID: 37
		public static ConfigEntry<KeyCode> ReloadConfigButton;

		// Token: 0x04000026 RID: 38
		public static ConfigEntry<int> AreaNameFontSize;

		// Token: 0x04000027 RID: 39
		public static ConfigEntry<float> MinimapPositionX;

		// Token: 0x04000028 RID: 40
		public static ConfigEntry<float> MinimapPositionY;

		// Token: 0x04000029 RID: 41
		public static ConfigEntry<float> AreaNameOffsetX;

		// Token: 0x0400002A RID: 42
		public static ConfigEntry<float> AreaNameOffsetY;

		// Token: 0x0400002B RID: 43
		public static ConfigEntry<Color> AreaNameDefaultColor;

		// Token: 0x0400002C RID: 44
		public static ConfigEntry<Color> MinimapOutlineColor;

		// Token: 0x0400002D RID: 45
		public static ConfigEntry<Color> MinimapBackgroundColor;

		// Token: 0x0400002E RID: 46
		public static ConfigEntry<bool> UseFallbackFont;

		// Token: 0x0400002F RID: 47
		public static ConfigEntry<bool> AlwaysVisible;

		// Token: 0x04000030 RID: 48
		public static ConfigEntry<float> MinimapZoom;

		// Token: 0x04000031 RID: 49
		public static ConfigEntry<float> MinimapOpacity;

		// Token: 0x04000032 RID: 50
		public static ConfigEntry<bool> MinimapShowBG;

		// Token: 0x04000033 RID: 51
		public static ConfigEntry<bool> MinimapUseOutline;

		// Token: 0x04000034 RID: 52
		public static ConfigEntry<MinimapShape> MinimapFillShape;

		// Token: 0x04000035 RID: 53
		public static ConfigEntry<MinimapOutline> MinimapOutlineType;

		// Token: 0x04000036 RID: 54
		public static ConfigEntry<bool> DebugShowPos;

		// Token: 0x04000037 RID: 55
		public static ConfigEntry<MinimapFrame> MinimapFrameType;

		// Token: 0x04000038 RID: 56
		public static ConfigEntry<float> MinimapScale;

		// Token: 0x04000039 RID: 57
		public static ConfigEntry<float> CocoonCompassOffsetX;

		// Token: 0x0400003A RID: 58
		public static ConfigEntry<float> CocoonCompassOffsetY;

		// Token: 0x0400003B RID: 59
		public static ConfigEntry<float> CocoonCompassRotationDebug;

		// Token: 0x0400003C RID: 60
		public static ConfigEntry<float> CocoonCompassScale;

		// Token: 0x0400003D RID: 61
		public static ConfigEntry<float> CocoonCompassOpacity;

		// Token: 0x0400003E RID: 62
		private static readonly Harmony Harmony = new Harmony("com.Wagyu.SkongMinimap");

		// Token: 0x0400003F RID: 63
		public static ManualLogSource Log = new ManualLogSource("SkongMinimap");

		// Token: 0x04000040 RID: 64
		private static Text areaNameDisplay;

		// Token: 0x04000041 RID: 65
		private static bool isPaused = false;

		// Token: 0x04000042 RID: 66
		public static Font silksongFont;

		// Token: 0x04000043 RID: 67
		public static Font fallbackFont;

		// Token: 0x04000044 RID: 68
		public static MapTextureBank textureBank;

		// Token: 0x04000045 RID: 69
		public static string location;

		// Token: 0x04000046 RID: 70
		public static string directoryName;

		// Token: 0x04000047 RID: 71
		private static Canvas canvas;

		// Token: 0x04000048 RID: 72
		private static RectTransform backgroundRect;

		// Token: 0x04000049 RID: 73
		private static Image backgroundImage;

		// Token: 0x0400004A RID: 74
		public static RectTransform areaNameRect;

		// Token: 0x0400004B RID: 75
		public static MinimapViewportComponent minimapViewport;

		// Token: 0x0400004C RID: 76
		private static RadarManagerComponent radar;

		// Token: 0x0400004D RID: 77
		private static CanvasGroup compassCG;

		// Token: 0x0400004E RID: 78
		private static RectTransform compassRotatorRect;

		// Token: 0x0400004F RID: 79
		public static RectTransform compassScalerRect;

		// Token: 0x04000050 RID: 80
		private static Image compassImage;

		// Token: 0x04000051 RID: 81
		private static RectTransform compassRect;

		// Token: 0x04000052 RID: 82
		private static RectTransform cocoonRect;

		// Token: 0x04000053 RID: 83
		private static Sprite compassBGSprite;

		// Token: 0x04000054 RID: 84
		private static Sprite compassCocoonSprite;

		// Token: 0x04000055 RID: 85
		private const float COMPASS_Y_OFFSET = 13f;

		// Token: 0x04000056 RID: 86
		private static CocoonCompassComponent compassComponent;

		// Token: 0x04000057 RID: 87
		public static bool IsInGame = false;
	}
}
