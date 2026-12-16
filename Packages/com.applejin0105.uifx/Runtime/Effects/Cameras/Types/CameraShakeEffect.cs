using System;
using System.Collections;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.Cameras.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Applejin0105.UIFx.Effects.Cameras.Types
{
    [Serializable]
    public struct CameraShakeConfig
    {
        public Vector3 power;
        public int frequency;

        [Tooltip("0 = 규칙적인 사인파, 1 = 불규칙한 Perlin 노이즈. 사이 값은 둘을 섞음")]
        [Range(0f, 1f)] public float randomness;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    public class CameraShakeEffect : CameraConfigurableEffect<CameraShakeConfig>
    {
        [Header("Config")]
        [SerializeField] private CameraShakeConfig defaultConfig;
        public CameraShakeConfig DefaultConfig => defaultConfig;

        private Vector3 _originPos;
        private CameraShakeConfig? _overrideConfig;
        private bool _isShaking;

        public override void ClearProperty() => _overrideConfig = null;

        public override void SetProperty(CameraShakeConfig configData, float? customDuration = null)
        {
            _overrideConfig = configData;
            if (customDuration.HasValue) OverrideDuration = customDuration.Value;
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
            float durationToUse = ActualDuration;
            OverrideDuration = null;
            CameraShakeConfig configToUse = _overrideConfig ?? defaultConfig;

            if (!_isShaking) _originPos = TargetTransform.localPosition;
            _isShaking = true;

            UISfx.Play(configToUse.sound);

            yield return ShakeRoutine(configToUse, durationToUse);

            if (_isShaking && TargetTransform != null)
            {
                TargetTransform.localPosition = _originPos;
                _isShaking = false;
            }
        }

        private IEnumerator ShakeRoutine(CameraShakeConfig configToUse, float durationToUse)
        {
            float elapsed = 0f;
            float blend = Mathf.Clamp01(configToUse.randomness);

            // 재생할 때마다 노이즈 샘플 위치를 바꿔서 매번 다른 흔들림이 나오게 해요
            float seed = Random.Range(0f, 100f);

            while (elapsed < durationToUse)
            {
                elapsed += Time.deltaTime;
                float progress = elapsed / durationToUse;
                float damper = 1f - Mathf.Clamp01(progress);

                float phase = elapsed * configToUse.frequency;

                // 규칙적인 사인파 (-1 ~ 1)
                var wave = new Vector3(
                    Mathf.Sin(phase * Mathf.PI * 2f),
                    Mathf.Cos(phase * Mathf.PI * 2f),
                    Mathf.Sin(phase * Mathf.PI * 3f));

                // 불규칙한 Perlin 노이즈 (0 ~ 1 → -1 ~ 1). 축마다 다른 줄을 샘플링해요
                var noise = new Vector3(
                    Mathf.PerlinNoise(seed, phase) * 2f - 1f,
                    Mathf.PerlinNoise(seed + 10f, phase) * 2f - 1f,
                    Mathf.PerlinNoise(seed + 20f, phase) * 2f - 1f);

                var offset = Vector3.Lerp(wave, noise, blend);

                TargetTransform.localPosition = _originPos + Vector3.Scale(offset, configToUse.power) * damper;
                yield return null;
            }

            TargetTransform.localPosition = _originPos;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (_isShaking && snapToEnd && TargetTransform != null)
            {
                TargetTransform.localPosition = _originPos;
            }

            _isShaking = false;
        }
    }
}
