using GunFight.AI.BehaviorTree;
using UnityEngine;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 巡邏：依序走訪巡邏點，抵達後停留 patrolWaitTime 再前往下一點。
    /// </summary>
    public class PatrolBehaviour
    {
        // 判定抵達的額外容許距離
        private const float ArriveTolerance = 0.1f;

        private readonly EnemyContext _context;
        private int _currentIndex;
        private bool _isWaiting;
        private float _waitTimer;

        /// <summary>
        /// 建立巡邏行為。
        /// </summary>
        public PatrolBehaviour(EnemyContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 進入巡邏：前往目前的巡邏點（重新進入時從上次的巡邏點繼續）。
        /// </summary>
        public void Enter()
        {
            if (!_context.Agent.isOnNavMesh)
                return;

            _context.Agent.isStopped = false;
            _context.Agent.speed = _context.Data.PatrolSpeed;
            _isWaiting = false;
            MoveToCurrentPoint();
        }

        /// <summary>
        /// 每幀更新：抵達後計時停留，時間到前往下一點。
        /// </summary>
        public void Update(BTAction action)
        {
            if (!_context.Agent.isOnNavMesh || _context.PatrolPoints.Length == 0)
                return;

            if (_isWaiting)
            {
                _waitTimer -= Time.deltaTime;

                if (_waitTimer <= 0f)
                {
                    _isWaiting = false;
                    _currentIndex = (_currentIndex + 1) % _context.PatrolPoints.Length;
                    MoveToCurrentPoint();
                }

                return;
            }

            if (HasArrived())
            {
                _isWaiting = true;
                _waitTimer = _context.Data.PatrolWaitTime;
            }
        }

        /// <summary>
        /// 離開巡邏。保留目前索引，下次進入時繼續。
        /// </summary>
        public void Exit()
        {
            _isWaiting = false;
        }

        private void MoveToCurrentPoint()
        {
            if (_context.PatrolPoints.Length == 0)
                return;

            _currentIndex %= _context.PatrolPoints.Length;
            Transform point = _context.PatrolPoints[_currentIndex];

            if (point != null)
                _context.Agent.SetDestination(point.position);
        }

        private bool HasArrived()
        {
            return !_context.Agent.pathPending &&
                   _context.Agent.remainingDistance <= _context.Agent.stoppingDistance + ArriveTolerance;
        }
    }
}
