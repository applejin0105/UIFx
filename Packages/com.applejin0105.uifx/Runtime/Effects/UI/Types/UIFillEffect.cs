using System;
using System.Collections;
using Applejin0105.UIFx.Attributes;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    [Serializable]
    public struct FillConfig
    {
        public Image.FillMethod fillMethod;
        [DynamicFillOrigin("fillMethod")]
        public int fillOrigin;
        public float startFillAmount;
        public float endFillAmount;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    [RequireComponent(typeof(Image))]
    public class UIFillEffect : UIConfigurableEffect<FillConfig>
    {
        [Header("Target Components")]
        [SerializeField] private Image targetImage;

        [Header("Config")]
        [SerializeField] private FillConfig defaultConfig;

        private float _endFillAmount;

        private FillConfig? _overrideConfig;

        public FillConfig DefaultConfig => defaultConfig;

        protected override void Awake()
        {
            base.Awake();
            if (targetImage == null) targetImage = GetComponent<Image>();

            targetImage.type = Image.Type.Filled;
            targetImage.fillMethod = defaultConfig.fillMethod;
            targetImage.fillOrigin = defaultConfig.fillOrigin;
            _endFillAmount = defaultConfig.endFillAmount;
        }

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(FillConfig configData, float? customDuration = null)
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

            _endFillAmount = configToUse.endFillAmount;

            targetImage.type = Image.Type.Filled;
            targetImage.fillMethod = configToUse.fillMethod;
            targetImage.fillOrigin = configToUse.fillOrigin;

            targetImage.fillAmount = configToUse.startFillAmount;

            UISfx.Play(configToUse.sound);

            yield return FillRoutine(configToUse, durationToUse);
        }

        private IEnumerator FillRoutine(FillConfig configToUse, float durationToUse)
        {
            var elapsed = 0f;
            while (elapsed < durationToUse)
            {
                elapsed += Time.deltaTime;
                var progress = elapsed / durationToUse;
                targetImage.fillAmount =
                    Mathf.Lerp(configToUse.startFillAmount, configToUse.endFillAmount, progress);
                yield return null;
            }

            targetImage.fillAmount = configToUse.endFillAmount;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (snapToEnd && targetImage != null) targetImage.fillAmount = _endFillAmount;
        }
    }
}
