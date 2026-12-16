using System;
using System.Collections;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using UnityEngine;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    [Serializable]
    public struct FadeCanvasGroupConfig
    {
        public float endAlpha;

        [Header("Raycast Settings")]
        public bool blockRaycasts;

        [Tooltip("최종 알파값이 이 수치 미만이면 강제로 blockRaycasts를 해제(false).")]
        public float disableRaycastAlphaThreshold;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    [RequireComponent(typeof(CanvasGroup))]
    public class UIFadeCanvasGroupEffect : UIConfigurableEffect<FadeCanvasGroupConfig>
    {
        #region Unity Lifecycle

        protected override void Awake()
        {
            base.Awake();
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
            _endAlpha = defaultConfig.endAlpha;
            _blockRaycasts = defaultConfig.blockRaycasts;
            _disableRaycastAlphaThreshold = defaultConfig.disableRaycastAlphaThreshold;
        }

        #endregion

        #region Fields & Properties

        [Header("Target Components")]
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Config")]
        [SerializeField] private FadeCanvasGroupConfig defaultConfig;

        public FadeCanvasGroupConfig DefaultConfig => defaultConfig;

        private bool _blockRaycasts;
        private float _endAlpha;
        private float _disableRaycastAlphaThreshold;
        private FadeCanvasGroupConfig? _overrideConfig;

        #endregion

        #region Public API (Config & Control)

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(FadeCanvasGroupConfig configData, float? customDuration = null)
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

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (snapToEnd && canvasGroup != null)
            {
                canvasGroup.alpha = _endAlpha;

                var configToApply = _overrideConfig ?? defaultConfig;
                ApplyFinalRaycastState(configToApply);
            }
        }

        #endregion

        #region Core Effect Routines

        protected override IEnumerator ExecuteEffect()
        {
            var durationToUse = ActualDuration;
            OverrideDuration = null;
            var configToUse = _overrideConfig ?? defaultConfig;

            _endAlpha = configToUse.endAlpha;
            _blockRaycasts = configToUse.blockRaycasts;
            _disableRaycastAlphaThreshold = configToUse.disableRaycastAlphaThreshold;

            UISfx.Play(configToUse.sound);

            ApplyInitialRaycastState(configToUse);

            yield return FadeRoutine(configToUse, durationToUse);
        }

        private IEnumerator FadeRoutine(FadeCanvasGroupConfig configToUse, float durationToUse)
        {
            var startAlpha = canvasGroup.alpha;
            var elapsed = 0f;

            while (elapsed < durationToUse)
            {
                elapsed += Time.deltaTime;

                var progress = elapsed / durationToUse;
                var currentAlpha = Mathf.Lerp(startAlpha, configToUse.endAlpha, progress);
                canvasGroup.alpha = currentAlpha;
                yield return null;
            }

            canvasGroup.alpha = configToUse.endAlpha;
            ApplyFinalRaycastState(configToUse);
        }

        #endregion

        #region Helper Methods (Raycast)

        private void ApplyInitialRaycastState(FadeCanvasGroupConfig config)
        {
            if (canvasGroup == null) return;

            if (config.endAlpha < config.disableRaycastAlphaThreshold)
                canvasGroup.blocksRaycasts = false;
            else if (config.blockRaycasts) canvasGroup.blocksRaycasts = true;
        }

        private void ApplyFinalRaycastState(FadeCanvasGroupConfig config)
        {
            if (canvasGroup == null) return;

            if (config.endAlpha < config.disableRaycastAlphaThreshold)
                canvasGroup.blocksRaycasts = false;
            else
                canvasGroup.blocksRaycasts = config.blockRaycasts;
        }

        #endregion
    }
}
