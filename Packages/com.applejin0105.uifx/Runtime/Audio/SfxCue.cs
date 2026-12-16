using System;
using UnityEngine;

namespace Applejin0105.UIFx.Audio
{
    [Serializable]
    public struct SfxCue
    {
        [Tooltip("비워 두면 소리를 내지 않아요")]
        public AudioClip clip;

        [Tooltip("0이면 1.0으로 재생해요")]
        [Range(0f, 1f)] public float volume;
    }
}
