using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace SkongMinimap.Utils
{
	// Token: 0x02000006 RID: 6
	public class IMG2Sprite
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00003B7C File Offset: 0x00001D7C
		public static Sprite Tex2DToSprite(Texture2D tex, float PixelsPerUnit = 100f)
		{
			return Sprite.Create(tex, new Rect(0f, 0f, (float)tex.width, (float)tex.height), new Vector2(0f, 0f), PixelsPerUnit);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003BC4 File Offset: 0x00001DC4
		public static Sprite LoadSprite(string name)
		{
			Sprite sprite;
			try
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				Texture2D texture2D = IMG2Sprite.LoadTexture("sprites", name, "png");
				sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), Vector2.one * 0.5f);
			}
			catch (Exception ex)
			{
				SkongMinimapPlugin.Log.LogError("Failed loading sprite: " + ex.Message);
				sprite = null;
			}
			return sprite;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003C5C File Offset: 0x00001E5C
		public static Texture2D LoadTexture(string subfolder, string name, string extension)
		{
			Texture2D texture2D = null;
			try
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				string text = string.Concat(new string[]
				{
					executingAssembly.GetName().Name,
					".",
					subfolder,
					".",
					name,
					".",
					extension
				});
				SkongMinimapPlugin.Log.LogInfo("Trying to load: " + text);
				Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(text);
				bool flag = manifestResourceStream != null;
				if (flag)
				{
					byte[] array = new byte[manifestResourceStream.Length];
					manifestResourceStream.Read(array, 0, array.Length);
					Texture2D texture2D2 = new Texture2D(2, 2);
					ImageConversion.LoadImage(texture2D2, array);
					texture2D = texture2D2;
					SkongMinimapPlugin.Log.LogInfo("Loaded: " + text);
				}
			}
			catch (Exception ex)
			{
				SkongMinimapPlugin.Log.LogError("Failed loading texture: " + ex.Message);
				texture2D = null;
			}
			return texture2D;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003D64 File Offset: 0x00001F64
		public static Texture2D LoadTextureFromBundle(string textureName)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			string directoryName = SkongMinimapPlugin.directoryName;
			string text = Path.Combine(directoryName, "maptextures");
			AssetBundle assetBundle = AssetBundle.LoadFromFile(text);
			bool flag = assetBundle == null;
			Texture2D texture2D;
			if (flag)
			{
				SkongMinimapPlugin.Log.LogError("Failed to load AssetBundle!");
				texture2D = null;
			}
			else
			{
				SkongMinimapPlugin.Log.LogInfo("Loading area map: " + text + "." + textureName);
				Texture2D texture2D2 = assetBundle.LoadAsset<Texture2D>(textureName);
				assetBundle.Unload(false);
				stopwatch.Stop();
				SkongMinimapPlugin.Log.LogWarning(string.Format("Loaded {0} map in {1} ms", textureName, stopwatch.ElapsedMilliseconds));
				texture2D = texture2D2;
			}
			return texture2D;
		}
	}
}
