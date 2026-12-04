using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 命中時播放的 3D 音效設定。
    /// </summary>
    [CreateAssetMenu(fileName = "PlayAudioEffect", menuName = "GunFight/Impact System/Play Audio Effect")]
    public class PlayAudioEffect : ScriptableObject
    { 
        [SerializeField] private AudioSource _audioSourcePrefab;

        [SerializeField] private List<AudioClip> _audioClips = new List<AudioClip>();

        [Tooltip("Values are clamped to 0-1")]
        [SerializeField] private Vector2 _volumeRange = new Vector2(0f, 1f);

        [Tooltip("幾公尺內最大聲")]
        [SerializeField] private float _audioMinDistance;

        [Tooltip("超過幾公尺後完全聽不到")]
        [SerializeField] private float _audioMaxDistance;

        // 決定音量下降曲線
        [Tooltip("音量下降曲線")]
        [SerializeField] private AnimationCurve _rolloffCurve;

        /// <summary>AudioSource 範本（目前未被使用）。</summary>
        public AudioSource AudioSourcePrefab => _audioSourcePrefab;

        /// <summary>隨機挑選播放的音效。</summary>
        public IReadOnlyList<AudioClip> AudioClips => _audioClips;

        /// <summary>音量隨機範圍（0～1）。</summary>
        public Vector2 VolumeRange => _volumeRange;

        /// <summary>幾公尺內最大聲。</summary>
        public float AudioMinDistance => _audioMinDistance;

        /// <summary>超過幾公尺後完全聽不到。</summary>
        public float AudioMaxDistance => _audioMaxDistance;

        /// <summary>音量下降曲線。</summary>
        public AnimationCurve RolloffCurve => _rolloffCurve;
    }
}
