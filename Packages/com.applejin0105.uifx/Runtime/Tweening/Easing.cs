using UnityEngine;

namespace Applejin0105.UIFx.Tweening
{
    public enum EaseType
    {
        Linear,
        InQuad, OutQuad, InOutQuad,
        InCubic, OutCubic, InOutCubic,
        InSine, OutSine, InOutSine
    }

    public static class Easing
    {
        public static float Evaluate(EaseType type, float t)
        {
            t = Mathf.Clamp01(t);
            return type switch
            {
                EaseType.InQuad => t * t,
                EaseType.OutQuad => 1f - (1f - t) * (1f - t),
                EaseType.InOutQuad => t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f,
                EaseType.InCubic => t * t * t,
                EaseType.OutCubic => 1f - Mathf.Pow(1f - t, 3f),
                EaseType.InOutCubic => t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f,
                EaseType.InSine => 1f - Mathf.Cos(t * Mathf.PI / 2f),
                EaseType.OutSine => Mathf.Sin(t * Mathf.PI / 2f),
                EaseType.InOutSine => -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f,
                _ => t
            };
        }
    }
}