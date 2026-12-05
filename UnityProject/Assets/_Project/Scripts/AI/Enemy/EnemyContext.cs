using GunFight.Data;
using GunFight.Weapons;
using UnityEngine;
using UnityEngine.AI;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 敵人 AI 共用的狀態資料：元件參考、設定，以及感知與行為寫入的結果。
    /// </summary>
    public class EnemyContext
    {
        /// <summary>敵人本身的 Transform。</summary>
        public Transform Self { get; }

        /// <summary>導航代理。</summary>
        public NavMeshAgent Agent { get; }

        /// <summary>追擊與攻擊的目標。</summary>
        public Transform Target { get; }

        /// <summary>敵人數值設定。</summary>
        public EnemyData Data { get; }

        /// <summary>巡邏點（依序走訪）。</summary>
        public Transform[] PatrolPoints { get; }

        /// <summary>敵人持有的槍械；未指定時為 null。</summary>
        public Gun Gun { get; }

        /// <summary>槍械的瞄準起點，攻擊時會朝向目標。</summary>
        public Transform AimOrigin { get; }

        /// <summary>是否看得到目標（含 sightMemoryTime 的記憶時間）。</summary>
        public bool CanSeeTarget { get; set; }

        /// <summary>是否有最後目擊位置可供搜索。</summary>
        public bool HasLastKnownPosition { get; set; }

        /// <summary>最後一次看到目標時的位置。</summary>
        public Vector3 LastKnownPosition { get; set; }

        /// <summary>是否正在攻擊（由 AttackBehaviour 的 Enter / Exit 設定）。</summary>
        public bool IsAttacking { get; set; }

        /// <summary>是否被噪音或攻擊吸引注意。</summary>
        public bool HasAttention { get; set; }

        /// <summary>吸引注意的位置。</summary>
        public Vector3 AttentionPosition { get; set; }

        /// <summary>有新的刺激進來時為 true，供注意行為重新轉向與計時。</summary>
        public bool AttentionRefreshed { get; set; }

        /// <summary>
        /// 建立敵人 AI 狀態資料。
        /// </summary>
        public EnemyContext(Transform self, NavMeshAgent agent, Transform target, EnemyData data,
            Transform[] patrolPoints, Gun gun, Transform aimOrigin)
        {
            Self = self;
            Agent = agent;
            Target = target;
            Data = data;
            PatrolPoints = patrolPoints ?? new Transform[0];
            Gun = gun;
            AimOrigin = aimOrigin;
        }

        /// <summary>
        /// 以指定位置吸引注意。只在看不到目標、也沒有最後目擊位置時生效，否則不做任何事。
        /// </summary>
        /// <param name="position">吸引注意的位置。</param>
        public void TryAttract(Vector3 position)
        {
            if (CanSeeTarget || HasLastKnownPosition)
                return;

            HasAttention = true;
            AttentionPosition = position;
            AttentionRefreshed = true;
        }
    }
}
