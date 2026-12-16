using System;
using System.Collections;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using Applejin0105.UIFx.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    [Serializable]
    public struct FadeConfig
    {
        public float endAlpha;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    [RequireComponent(typeof(Graphic))]
    public class UIFadeEffect : UIConfigurableEffect<FadeConfig>
    {
        [Header("Target Components")]
        [SerializeField] private Graphic targetGraphic;

        [Header("Config")]
        [SerializeField] private FadeConfig defaultConfig;

        private float _endAlpha;

        private FadeConfig? _overrideConfig;

        public FadeConfig DefaultConfig => defaultConfig;

        protected override void Awake()
        {
            base.Awake();
            if (targetGraphic == null) targetGraphic = GetComponent<Graphic>();
            _endAlpha = defaultConfig.endAlpha;
        }

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(FadeConfig configData, float? customDuration = null)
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

            _endAlpha = configToUse.endAlpha;

            UISfx.Play(configToUse.sound);

            yield return FadeRoutine(configToUse, durationToUse);
        }

        private IEnumerator FadeRoutine(FadeConfig configToUse, float durationToUse)
        {
            var startAlpha = targetGraphic.color.a;
            targetGraphic.raycastTarget = configToUse.endAlpha > 0f;

            var elapsed = 0f;

            while (elapsed < durationToUse)
            {
                elapsed += Time.deltaTime;

                var progress = elapsed / durationToUse;
                var currentAlpha = Mathf.Lerp(startAlpha, configToUse.endAlpha, progress);
                targetGraphic.SetAlpha(currentAlpha);
                yield return null;
            }

            targetGraphic.SetAlpha(configToUse.endAlpha);
            targetGraphic.raycastTarget = configToUse.endAlpha > 0f;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (snapToEnd && targetGraphic != null)
            {
                targetGraphic.SetAlpha(_endAlpha);
                targetGraphic.raycastTarget = _endAlpha > 0f;
            }
        }
    }
}
