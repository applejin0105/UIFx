using UnityEngine;

namespace Applejin0105.UIFx.Audio
{
    public static class UISfx
    {
        private static IUISfxPlayer _player;

        // 파괴된 MonoBehaviour는 C# 기준으로 null이 아니라서 Unity 방식 null 검사를 따로 해요
        public static bool HasPlayer =>
            _player != null && !(_player is Object unityObject && unityObject == null);

        public static IUISfxPlayer Player
        {
            get
            {
                if (!HasPlayer) _player = UISfxPlayer.CreateDefault();
                return _player;
            }
            set => _player = value;
        }

        public static void Play(in SfxCue cue)
        {
            if (cue.clip == null) return;
            Player.Play(cue.clip, cue.volume <= 0f ? 1f : cue.volume);
        }

        public static void StopAll()
        {
            if (HasPlayer) _player.StopAll(); // 플레이어가 없으면 멈출 것도 없어요
        }

        // Domain Reload를 끈 상태(Enter Play Mode Options)에서 이전 플레이의 값이 남지 않게 초기화해요
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _player = null;
    }
}
