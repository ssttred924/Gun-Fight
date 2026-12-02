using GunFight.AI.BehaviorTree;
using UnityEngine;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 環顧四周：原地左右轉動，持續時間由所屬 BTAction 的 duration（lookAroundDuration）控制。
    /// 離開時清除最後目擊位置，結束搜索。
    /// </summary>
    public class LookAroundBehaviour
    {
        // 左右轉動的最大角度（度）
        private const float SweepAngle = 60f;

        // 轉動頻率（弧度／秒）
        private const float SweepSpeed = 1.5f;

        private readonly EnemyContext _context;
        private float _baseYaw;
        private float _elapsed;

        /// <summary>
        /// 建立環顧行為。
        /// </summary>
        public LookAroundBehaviour(EnemyContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 進入：停止移動並記錄起始朝向。
        /// </summary>
        public void Enter()
        {
            if (_context.Agent.isOnNavMesh)
            {
                _context.Agent.isStopped = true;
                _context.Agent.ResetPath();
            }

            _baseYaw = _context.Self.eulerAngles.y;
            _elapsed = 0f;
        }

        /// <summary>
        /// 每幀以正弦曲線左右轉動。
        /// </summary>
        public void Update(BTAction action)
        {
            _elapsed += Time.deltaTime;
            float yaw = _baseYaw + Mathf.Sin(_elapsed * SweepSpeed) * SweepAngle;
            _context.Self.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        /// <summary>
        /// 離開：清除最後目擊位置並恢復移動。
        /// </summary>
        public void Exit()
        {
            _context.HasLastKnownPosition = false;

            if (_context.Agent.isOnNavMesh)
                _context.Agent.isStopped = false;
        }
    }
}
