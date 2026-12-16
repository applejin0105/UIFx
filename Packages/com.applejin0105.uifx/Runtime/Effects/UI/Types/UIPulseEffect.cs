using System;
using System.Collections;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using Applejin0105.UIFx.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    [Serializable]
    public struct PulseConfig
    {
        public bool isLoop;

        public float scaleMin;
        public float scaleMax;

        public float pulseDuration;

        [Header("First Effect Sound (Scale Up)")]
        public SfxCue firstSound;

        [Header("Second Effect Sound (Scale Down)")]
        public SfxCue secondSound;
    }

    public class UIPulseEffect : UIConfigurableEffect<PulseConfig>
    {
        [Header("Config")]
        [SerializeField] private PulseConfig defaultConfig;
        private bool _isPulsing;

        private Vector3 _originalScale;
        private PulseConfig? _overrideConfig;

        public PulseConfig DefaultConfig => defaultConfig;

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(PulseConfig configData, float? customDuration = null)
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

            if (!_isPulsing)
            {
                _originalScale = targetRectTransform.localScale;
                _isPulsing = true;
            }

            yield return PulseRoutine(configToUse, durationToUse);

            if (_isPulsing && targetRectTransform != null)
            {
                targetRectTransform.localScale = _originalScale;
                _isPulsing = false;
            }
        }

        private IEnumerator PulseRoutine(PulseConfig configToUse, float durationToUse)
        {
            var fullCycleTime = configToUse.pulseDuration * 2f;
            var calculatedCycles = Mathf.RoundToInt(durationToUse / fullCycleTime);
            if (calculatedCycles <= 0) calculatedCycles = 1;
            var exactTotalTime = calculatedCycles * fullCycleTime;

            var elapsed = 0f;
            var targetScaleMultiplier = Random.Range(configToUse.scaleMin, configToUse.scaleMax);

            var lastPlayedHalfCycle = -1;

            while (configToUse.isLoop || elapsed < exactTotalTime)
            {
                // halfCycleTime(pulseDuration) 기준으로 현재 주기를 계산
                var currentHalfCycle = Mathf.FloorToInt(elapsed / configToUse.pulseDuration);

                if (currentHalfCycle > lastPlayedHalfCycle)
                {
                    var isScalingUp = currentHalfCycle % 2 == 0;

                    UISfx.Play(isScalingUp ? configToUse.firstSound : configToUse.secondSound);

                    lastPlayedHalfCycle = currentHalfCycle;
                }

                var t = Mathf.PingPong(elapsed, configToUse.pulseDuration) / configToUse.pulseDuration;
                t = Easing.Evaluate(EaseType.InOutSine, t);
                targetRectTransform.localScale = _originalScale * Mathf.Lerp(1f, targetScaleMultiplier, t);

                elapsed += Time.deltaTime;
                yield return null;
            }

            targetRectTransform.localScale = _originalScale;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (_isPulsing && snapToEnd && targetRectTransform != null) targetRectTransform.localScale = _originalScale;

            _isPulsing = false;
        }
    }
}
