using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 一組表面特效：命中時要生成的物件與要播放的音效。
    /// </summary>
    [CreateAssetMenu(fileName = "SurfaceEffect", menuName = "GunFight/Impact System/Surface Effect")]
    public class SurfaceEffect : ScriptableObject
    {
        [SerializeField] private List<SpawnObjectEffect> _spawnObjectEffects = new List<SpawnObjectEffect>();

        [SerializeField] private List<PlayAudioEffect> _playAudioEffects = new List<PlayAudioEffect>();

        /// <summary>要生成的物件特效。</summary>
        public IReadOnlyList<SpawnObjectEffect> SpawnObjectEffects => _spawnObjectEffects;

        /// <summary>要播放的音效。</summary>
        public IReadOnlyList<PlayAudioEffect> PlayAudioEffects => _playAudioEffects;
    }
}
