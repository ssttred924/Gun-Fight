using GunFight.AI.BehaviorTree;
using UnityEngine.AI;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 前往最後目擊位置，抵達時呼叫所屬 BTAction 的 Finish()。
    /// </summary>
    public class MoveToLastKnownBehaviour
    {
        // 判定抵達的額外容許距離
        private const float ArriveTolerance = 0.1f;

        private readonly EnemyContext _context;

        /// <summary>
        /// 建立前往最後目擊位置的行為。
        /// </summary>
        public MoveToLastKnownBehaviour(EnemyContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 進入：以 chaseSpeed 前往最後目擊位置。
        /// </summary>
        public void Enter()
        {
            if (!_context.Agent.isOnNavMesh)
                return;

            _context.Agent.isStopped = false;
            _context.Agent.speed = _context.Data.ChaseSpeed;
            _context.Agent.SetDestination(_context.LastKnownPosition);
        }

        /// <summary>
        /// 每幀檢查是否抵達；抵達或路徑無效時結束此 BTAction。
        /// </summary>
        public void Update(BTAction action)
        {
            if (!_context.Agent.isOnNavMesh)
                return;

            if (_context.Agent.pathPending)
                return;

            // 目的地無法抵達時直接結束，避免卡在此節點
            bool isPathInvalid = _context.Agent.pathStatus == NavMeshPathStatus.PathInvalid;
            bool hasArrived = _context.Agent.remainingDistance <= _context.Agent.stoppingDistance + ArriveTolerance;

            if (isPathInvalid || hasArrived)
                action.Finish();
        }

        /// <summary>
        /// 離開。
        /// </summary>
        public void Exit()
        {
        }
    }
}
