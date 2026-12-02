using UnityEngine;

namespace GunFight.Data
{
    /// <summary>
    /// 敵人的數值設定。
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData", menuName = "GunFight/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("生命")]
        [SerializeField, Min(1f)] private float _maxHealth = 100f;

        [Header("移動")]
        [SerializeField, Min(0f)] private float _patrolSpeed = 2f;
        [SerializeField, Min(0f)] private float _chaseSpeed = 4.5f;
        [SerializeField, Min(0f)] private float _patrolWaitTime = 2f;

        [Header("感知")]
        [SerializeField, Min(0f)] private float _viewDistance = 20f;
        [SerializeField, Range(0f, 360f)] private float _viewAngle = 110f;
        [SerializeField, Min(0f)] private float _sightMemoryTime = 0.3f;

        [Header("攻擊")]
        [SerializeField, Min(0f)] private float _attackRange = 12f;
        [SerializeField, Min(0f)] private float _damage = 10f;
        [SerializeField, Min(0f)] private float _fireRate = 2f;

        [Header("搜索")]
        [SerializeField, Min(0f)] private float _lookAroundDuration = 4f;

        /// <summary>最大生命值。</summary>
        public float MaxHealth => _maxHealth;

        /// <summary>巡邏移動速度。</summary>
        public float PatrolSpeed => _patrolSpeed;

        /// <summary>追擊移動速度。</summary>
        public float ChaseSpeed => _chaseSpeed;

        /// <summary>視野距離。</summary>
        public float ViewDistance => _viewDistance;

        /// <summary>視野角度（整個扇形的角度，單位：度）。</summary>
        public float ViewAngle => _viewAngle;

        /// <summary>攻擊距離。</summary>
        public float AttackRange => _attackRange;

        /// <summary>每發傷害。</summary>
        public float Damage => _damage;

        /// <summary>每秒射擊次數。</summary>
        public float FireRate => _fireRate;

        /// <summary>抵達最後目擊位置後環顧四周的秒數。</summary>
        public float LookAroundDuration => _lookAroundDuration;

        /// <summary>失去視線後仍視為看得到目標的秒數。</summary>
        public float SightMemoryTime => _sightMemoryTime;

        /// <summary>抵達巡邏點後停留的秒數。</summary>
        public float PatrolWaitTime => _patrolWaitTime;
    }
}
