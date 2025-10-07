using System;
using System.Collections;
using UnityEngine;

namespace SkongMinimap.Utils
{
	// Token: 0x02000009 RID: 9
	internal class TweenHelper
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00004974 File Offset: 0x00002B74
		public static void TweenFloat(MonoBehaviour caller, Func<float> getter, Action<float> setter, float endValue, float duration)
		{
			caller.StartCoroutine(TweenHelper.TweenFloatRoutine(getter, setter, endValue, duration));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004988 File Offset: 0x00002B88
		public static IEnumerator TweenFloatRoutine(Func<float> getter, Action<float> setter, float endValue, float duration)
		{
			float t = 0f;
			float startValue = getter();
			int iteration = 0;
			while (t < duration && iteration < 1000)
			{
				setter(Mathf.Lerp(startValue, endValue, t / duration));
				t += Time.unscaledDeltaTime;
				int num = iteration;
				iteration = num + 1;
				bool flag = iteration >= 1000;
				if (flag)
				{
					SkongMinimapPlugin.Log.LogError("TWEEN TIMEOUT");
					setter(endValue);
				}
				yield return null;
			}
			setter(endValue);
			yield return null;
			yield break;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000049AC File Offset: 0x00002BAC
		public static IEnumerator TweenFloatRoutineWithDelay(Func<float> getter, Action<float> setter, float endValue, float duration, float delay)
		{
			int iteration = 0;
			yield return new WaitForSecondsRealtime(delay);
			float t = 0f;
			float startValue = getter();
			while (t < duration && iteration < 1000)
			{
				setter(Mathf.Lerp(startValue, endValue, t / duration));
				t += Time.unscaledDeltaTime;
				int num = iteration;
				iteration = num + 1;
				bool flag = iteration >= 1000;
				if (flag)
				{
					SkongMinimapPlugin.Log.LogError("TWEEN TIMEOUT");
					setter(endValue);
				}
				yield return null;
			}
			setter(endValue);
			yield return null;
			yield break;
		}
	}
}
