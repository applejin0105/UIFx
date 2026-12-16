using UnityEngine;
using UnityEngine.Audio;

namespace Applejin0105.UIFx.Audio
{
    // 전용 빈 오브젝트에 붙이세요. 중복이면 오브젝트째 파괴돼요 (Cultist SoundManager와 같은 정책)
    [DisallowMultipleComponent]
    public sealed class UISfxPlayer : MonoBehaviour, IUISfxPlayer
    {
        [Tooltip("SFX를 보낼 AudioMixer 그룹. 비워 두면 믹서를 거치지 않아요")]
        [SerializeField] private AudioMixerGroup outputGroup;

        [Tooltip("동시에 겹쳐 재생할 수 있는 채널 수")]
        [SerializeField, Min(1)] private int voiceCount = 8;

        private AudioSource[] _sources;
        private int _nextIndex;

        private void Awake()
        {
            // 먼저 등록된 플레이어가 살아 있으면 그쪽을 유지해요
            if (UISfx.HasPlayer && !ReferenceEquals(UISfx.Player, this))
            {
                Destroy(gameObject);
                return;
            }

            UISfx.Player = this;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);
            BuildSources();
        }

        private void BuildSources()
        {
            _sources = new AudioSource[voiceCount];
            for (var i = 0; i < voiceCount; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0f; // 2D
                source.outputAudioMixerGroup = outputGroup;
                _sources[i] = source;
            }
        }

        public void Play(AudioClip clip, float volume)
        {
            if (clip == null || _sources == null) return;

            _sources[_nextIndex].PlayOneShot(clip, volume);
            _nextIndex = (_nextIndex + 1) % _sources.Length;
        }

        public void StopAll()
        {
            if (_sources == null) return;
            foreach (var source in _sources) source.Stop();
        }

        // 씬에 배치한 플레이어가 없을 때 UISfx가 호출하는 기본 생성기예요
        internal static UISfxPlayer CreateDefault()
        {
            var go = new GameObject("[UISfxPlayer]");
            return go.AddComponent<UISfxPlayer>(); // AddComponent 즉시 Awake가 돌면서 등록돼요
        }
    }
}
