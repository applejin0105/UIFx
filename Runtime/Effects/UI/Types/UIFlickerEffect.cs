using System;
using System.Collections;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using Applejin0105.UIFx.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    [Serializable]
    public struct FlickerConfig
    {
        public bool isLoop;

        public Color baseColor;

        public Color dimColor;

        public float flickerDuration;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    [RequireComponent(typeof(Graphic))]
    public class UIFlickerEffect : UIConfigurableEffect<FlickerConfig>
    {
        [Header("Target Components")]
        [SerializeField] private Graphic targetGraphic;

        [Header("Config")]
        [SerializeField] private FlickerConfig defaultConfig;

        private Color _baseColor;

        private FlickerConfig? _overrideConfig;

        public FlickerConfig DefaultConfig => defaultConfig;

        protected override void Awake()
        {
            base.Awake();
            if (targetGraphic == null) targetGraphic = GetComponent<Graphic>();
            _baseColor = defaultConfig.baseColor;
        }

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(FlickerConfig configData, float? customDuration = null)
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

            _baseColor = configToUse.baseColor;

            UISfx.Play(configToUse.sound);

            yield return FlickerRoutine(configToUse, durationToUse);
        }

        private IEnumerator FlickerRoutine(FlickerConfig configToUse, float durationToUse)
        {
            var fullCycleTime = configToUse.flickerDuration * 2f;

            var calculatedCycles = Mathf.RoundToInt(durationToUse / fullCycleTime);
            if (calculatedCycles <= 0) calculatedCycles = 1;

            var exactTotalTime = calculatedCycles * fullCycleTime;

            var elapsed = 0f;

            targetGraphic.color = configToUse.baseColor;

            while (configToUse.isLoop || elapsed < exactTotalTime)
            {
                elapsed += Time.deltaTime;

                var t = Mathf.PingPong(elapsed, configToUse.flickerDuration) / configToUse.flickerDuration;
                t = Easing.Evaluate(EaseType.InOutSine, t);
                targetGraphic.color = Color.Lerp(configToUse.baseColor, configToUse.dimColor, t);

                yield return null;
            }

            targetGraphic.color = _baseColor;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (snapToEnd && targetGraphic != null) targetGraphic.color = _baseColor;
        }
    }
}
