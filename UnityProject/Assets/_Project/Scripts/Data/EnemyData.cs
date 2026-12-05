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

        [Header("遊走（沒有巡邏點時使用，移動速度沿用 patrolSpeed）")]
        [SerializeField, Min(0f)] private float _wanderRadius = 3f;
        [SerializeField, Min(0f)] private float _wanderRestMin = 1f;
        [SerializeField, Min(0f)] private float _wanderRestMax = 3f;

        [Header("感知")]
        [SerializeField, Min(0f)] private float _viewDistance = 20f;
        [SerializeField, Range(0f, 360f)] private float _viewAngle = 110f;
        [SerializeField, Min(0f)] private float _sightMemoryTime = 0.3f;

        [Header("注意（聽到噪音或受到攻擊時）")]
        [SerializeField, Min(0f)] private float _hearingRange = 15f;
        [SerializeField, Min(0f), Tooltip("轉向注意點的速度（度／秒）")]
        private float _attentionTurnSpeed = 540f;
        [SerializeField, Min(0f), Tooltip("轉到位後注視的秒數")]
        private float _attentionDuration = 3f;

        [Header("攻擊")]
        [SerializeField, Min(0f)] private float _attackRange = 12f;
        [SerializeField, Min(0f)] private float _reactionTime = 0.4f;
        [SerializeField, Min(1)] private int _burstCountMin = 2;
        [SerializeField, Min(1)] private int _burstCountMax = 4;
        [SerializeField, Min(0f)] private float _burstPauseMin = 0.4f;
        [SerializeField, Min(0f)] private float _burstPauseMax = 1f;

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

        /// <summary>發現目標到第一次開火的延遲秒數。</summary>
        public float ReactionTime => _reactionTime;

        /// <summary>每次點放的最少發數（含）。</summary>
        public int BurstCountMin => _burstCountMin;

        /// <summary>每次點放的最多發數（含）。</summary>
        public int BurstCountMax => _burstCountMax;

        /// <summary>點放之間的最短停頓秒數。</summary>
        public float BurstPauseMin => _burstPauseMin;

        /// <summary>點放之間的最長停頓秒數。</summary>
        public float BurstPauseMax => _burstPauseMax;

        /// <summary>抵達最後目擊位置後環顧四周的秒數。</summary>
        public float LookAroundDuration => _lookAroundDuration;

        /// <summary>失去視線後仍視為看得到目標的秒數。</summary>
        public float SightMemoryTime => _sightMemoryTime;

        /// <summary>抵達巡邏點後停留的秒數。</summary>
        public float PatrolWaitTime => _patrolWaitTime;

        /// <summary>遊走時以目前位置為中心挑選目標點的半徑。</summary>
        public float WanderRadius => _wanderRadius;

        /// <summary>遊走抵達目標點後休息的最短秒數。</summary>
        public float WanderRestMin => _wanderRestMin;

        /// <summary>遊走抵達目標點後休息的最長秒數。</summary>
        public float WanderRestMax => _wanderRestMax;

        /// <summary>聽得到噪音的距離。</summary>
        public float HearingRange => _hearingRange;

        /// <summary>轉向注意點的速度（度／秒）。</summary>
        public float AttentionTurnSpeed => _attentionTurnSpeed;

        /// <summary>轉向注意點後注視的秒數。</summary>
        public float AttentionDuration => _attentionDuration;
    }
}
