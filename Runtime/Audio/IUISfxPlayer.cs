using UnityEngine;

namespace Applejin0105.UIFx.Audio
{
    public interface IUISfxPlayer
    {
        void Play(AudioClip clip, float volume);
        void StopAll();
    }
}
