using System;
using System.Collections;
using Applejin0105.UIFx.Attributes;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using UnityEngine;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    public enum UIBounceEffectType
    {
        Overshoot = 0,
        Jelly = 1
    }

    [Serializable]
    public struct BounceConfig
    {
        public Vector3 startScale;
        public Vector3 endScale;
        public UIBounceEffectType bounceEffectType;
        [ShowIf("bounceEffectType == Jelly")]
        public float frequency;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    public class UIBounceEffect : UIConfigurableEffect<BounceConfig>
    {
        [Header("Config")]
        [SerializeField] private BounceConfig defaultConfig;

        private readonly Func<float, float, float> _jellyCalc = (f, progress) =>
            1 - Mathf.Cos(progress * Mathf.PI * f) * (1 - progress);

        private readonly Func<float, float, float> _overshootCalc = (_, progress) =>
        {
            var pMinus1 = progress - 1f;
            return 1f + 2.70158f * (pMinus1 * pMinus1 * pMinus1) + 1.70158f * (pMinus1 * pMinus1);
        };

        private Vector3 _endScale;

        private BounceConfig? _overrideConfig;

        public BounceConfig DefaultConfig => defaultConfig;

        protected override void Awake()
        {
            base.Awake();
            _endScale = defaultConfig.endScale;
        }

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(BounceConfig configData, float? customDuration = null)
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

            _endScale = configToUse.endScale;

            UISfx.Play(configToUse.sound);

            yield return BounceRoutine(configToUse, durationToUse);
        }

        private IEnumerator BounceRoutine(BounceConfig configToUse, float durationToUse)
        {
            var currentCalc = configToUse.bounceEffectType switch
            {
                UIBounceEffectType.Overshoot => _overshootCalc,
                UIBounceEffectType.Jelly => _jellyCalc,
                _ => throw new ArgumentOutOfRangeException()
            };

            var originalScale = configToUse.startScale;

            targetRectTransform.localScale = originalScale;

            var elapsed = 0f;

            while (elapsed < durationToUse)
            {
                elapsed += Time.deltaTime;

                var progress = elapsed / durationToUse;

                var scale = currentCalc(configToUse.frequency, progress);

                targetRectTransform.localScale = Vector3.LerpUnclamped(originalScale, configToUse.endScale, scale);

                yield return null;
            }

            targetRectTransform.localScale = configToUse.endScale;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (snapToEnd && targetRectTransform != null) targetRectTransform.localScale = _endScale;
        }
    }
}
