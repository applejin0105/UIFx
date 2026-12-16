using System;
using System.Collections;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using UnityEngine;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    [Serializable]
    public struct ShakeConfig
    {
        public float power;
        public int frequency;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    [RequireComponent(typeof(RectTransform))]
    public class UIShakeEffect : UIConfigurableEffect<ShakeConfig>
    {
        [Header("Config")]
        [SerializeField] private ShakeConfig defaultConfig;

        private bool _isShaking;

        private Vector2 _originPos;

        private ShakeConfig? _overrideConfig;

        public ShakeConfig DefaultConfig => defaultConfig;

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(ShakeConfig configData, float? customDuration = null)
        {
            _overrideConfig = configData;

            if (customDuration.HasValue)
                OverrideDuration = customDuration.Value;
        }

        public override void PlayOverrideEffect()
        {
            StopCoroutine(nameof(ExecuteEffect));
            StartCoroutine(ExecuteEffect());
        }

        public override IEnumerator PlayWaitableEffect()
        {
            StopCoroutine(nameof(ExecuteEffect));
            yield return StartCoroutine(ExecuteEffect());
        }

        protected override IEnumerator ExecuteEffect()
        {
            var durationToUse = ActualDuration;

            OverrideDuration = null;

            var configToUse = _overrideConfig ?? defaultConfig;

            if (!_isShaking) _originPos = targetRectTransform.anchoredPosition;

            _isShaking = true;

            yield return null;

            UISfx.Play(configToUse.sound);

            yield return ShakeRoutine(configToUse, durationToUse);

            if (_isShaking && targetRectTransform != null)
            {
                targetRectTransform.anchoredPosition = _originPos;
                _isShaking = false;
            }
        }

        private IEnumerator ShakeRoutine(ShakeConfig configToUse, float durationToUse)
        {
            var elapsed = 0f;

            while (elapsed < durationToUse)
            {
                elapsed += Time.deltaTime;

                var progress = elapsed / durationToUse;
                var damper = 1f - Mathf.Clamp01(progress);

                var x = Mathf.Sin(elapsed * configToUse.frequency * Mathf.PI * 2f) * configToUse.power * damper;

                targetRectTransform.anchoredPosition = _originPos + new Vector2(x, 0);

                yield return null;
            }

            targetRectTransform.anchoredPosition = _originPos;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (_isShaking && snapToEnd && targetRectTransform != null)
                targetRectTransform.anchoredPosition = _originPos;

            _isShaking = false;
        }
    }
}
