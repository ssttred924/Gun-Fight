using UnityEngine;
using UnityEngine.Serialization;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 命中時生成的物件特效（例如彈孔、碎屑）。
    /// </summary>
    [CreateAssetMenu(fileName = "SpawnObjectEffect", menuName = "GunFight/Impact System/Spawn Object Effect")]
    public class SpawnObjectEffect : ScriptableObject
    {
        [SerializeField] private GameObject _prefab;

        [SerializeField] private float _probability = 1f;

        [SerializeField] private bool _randomizeRotation;

        [Tooltip("Zero values will lock the rotation on that axis. Values up to 360 are sensible for each X,Y,Z")]
        [SerializeField] private Vector3 _randomizedRotationMultiplier = Vector3.zero;

        [Tooltip("生成後幾秒回收。")]
        [SerializeField, Min(0f)] private float _lifetime = 10f;

        /// <summary>要生成的 Prefab；為 null 時略過。</summary>
        public GameObject Prefab => _prefab;

        /// <summary>生成機率（0～1）。</summary>
        public float Probability => _probability;

        /// <summary>是否隨機旋轉。</summary>
        public bool RandomizeRotation => _randomizeRotation;

        /// <summary>各軸隨機旋轉的倍率，0 代表該軸不旋轉。</summary>
        public Vector3 RandomizedRotationMultiplier => _randomizedRotationMultiplier;

        /// <summary>生成後幾秒回收。</summary>
        public float Lifetime => _lifetime;
    }
}
