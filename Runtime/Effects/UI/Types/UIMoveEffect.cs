using System;
using System.Collections;
using Applejin0105.UIFx.Audio;
using Applejin0105.UIFx.Effects.UI.Core;
using UnityEngine;

namespace Applejin0105.UIFx.Effects.UI.Types
{
    [Serializable]
    public struct Range
    {
        public Vector3 start;
        public Vector3 end;
    }

    [Serializable]
    public struct MoveConfig
    {
        [Header("Position")]
        public Range position;
        [Header("Rotation")]
        public Range rotation;
        [Header("Scale")]
        public Range scale;

        [Header("Effect Sound")]
        public SfxCue sound;
    }

    public class UIMoveEffect : UIConfigurableEffect<MoveConfig>
    {
        [Header("Config")]
        [SerializeField] private MoveConfig defaultConfig;

        private MoveConfig? _overrideConfig;

        private Vector3 _positionEnd;
        private Vector3 _rotationEnd;
        private Vector3 _scaleEnd;

        // 인스펙터 값에서 안전하게 값 복사를 위한 장치.
        // 이게 없으면 할때마다 모든 scale, rotation 값을 config로 명시해줘야함.
        // 이게 있으면, 인스펙터에서 안전하게 값 복사 가능
        public MoveConfig DefaultConfig => defaultConfig;

        protected override void Awake()
        {
            base.Awake();

            if (targetRectTransform != null)
            {
                targetRectTransform.anchoredPosition = defaultConfig.position.start;
                targetRectTransform.localRotation = Quaternion.Euler(defaultConfig.rotation.start);
                targetRectTransform.localScale = defaultConfig.scale.start;

                _positionEnd = defaultConfig.position.end;
                _rotationEnd = defaultConfig.rotation.end;
                _scaleEnd = defaultConfig.scale.end;
            }
        }

        public override void ClearProperty()
        {
            _overrideConfig = null;
        }

        public override void SetProperty(MoveConfig configData, float? customDuration = null)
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

            targetRectTransform.anchoredPosition = configToUse.position.start;
            targetRectTransform.localRotation = Quaternion.Euler(configToUse.rotation.start);
            targetRectTransform.localScale = configToUse.scale.start;

            _positionEnd = configToUse.position.end;
            _rotationEnd = configToUse.rotation.end;
            _scaleEnd = configToUse.scale.end;

            UISfx.Play(configToUse.sound);

            yield return MoveRoutine(configToUse, durationToUse);
        }

        // Linear 보간: 시간에 대해 속도가 일정한 보간 방식. 즉, 시간에 대해 선형 증가하는 easing 방식
        // Lerp 보간: 선형 보간 함수

        private IEnumerator MoveRoutine(MoveConfig configToUse, float durationToUse)
        {
            targetRectTransform.anchoredPosition = configToUse.position.start;
            targetRectTransform.localRotation = Quaternion.Euler(configToUse.rotation.start);
            targetRectTransform.localScale = configToUse.scale.start;

            var elapsed = 0f;

            var startRot = Quaternion.Euler(configToUse.rotation.start);
            var endRot = Quaternion.Euler(configToUse.rotation.end);

            while (elapsed < durationToUse)
            {
                elapsed += Time.deltaTime;

                var progress = Mathf.Clamp01(elapsed / durationToUse);

                var ease = 1f - Mathf.Pow(1f - progress, 3f);

                targetRectTransform.anchoredPosition = Vector3.Lerp(configToUse.position.start,
                    configToUse.position.end,
                    ease);

                // 짐벌락 방지 (주석은 기존코드, 짐벌랑 발생 가능)
                /*
                 * targetRectTransform.localRotation = Quaternion.Euler(Vector3.Lerp(configToUse.rotation.start,
                 *  configToUse.rotation.end,
                 *  ease));
                 */
                targetRectTransform.localRotation = Quaternion.Lerp(startRot, endRot, ease);
                targetRectTransform.localScale =
                    Vector3.Lerp(configToUse.scale.start, configToUse.scale.end, ease);

                yield return null;
            }

            targetRectTransform.anchoredPosition = configToUse.position.end;
            targetRectTransform.localRotation = Quaternion.Euler(configToUse.rotation.end);
            targetRectTransform.localScale = configToUse.scale.end;
        }

        public override void Stop(bool snapToEnd = true)
        {
            base.Stop(snapToEnd);

            if (snapToEnd && targetRectTransform != null)
            {
                targetRectTransform.anchoredPosition = _positionEnd;
                targetRectTransform.localRotation = Quaternion.Euler(_rotationEnd);
                targetRectTransform.localScale = _scaleEnd;
            }
        }
    }
}
