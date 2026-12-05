using GunFight.AI.BehaviorTree;
using UnityEngine;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 被吸引注意：停下並把身體轉向注意點，轉到位後注視 attentionDuration 秒。
    /// 期間有新的刺激時重新轉向並重新計時。以計時器推進，不使用 Coroutine。
    /// </summary>
    public class AttentionBehaviour
    {
        private enum State
        {
            // 轉向注意點
            Turning,

            // 轉到位後注視
            Staring
        }

        // 水平角度差小於此值（度）時視為轉到位
        private const float FacingThreshold = 5f;

        private readonly EnemyContext _context;
        private State _state;
        private float _stareTimer;

        /// <summary>
        /// 建立注意行為。
        /// </summary>
        public AttentionBehaviour(EnemyContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 進入：停止移動，從轉向狀態開始。
        /// </summary>
        public void Enter()
        {
            if (_context.Agent.isOnNavMesh)
            {
                _context.Agent.isStopped = true;
                _context.Agent.ResetPath();
            }

            StartTurning();
        }

        /// <summary>
        /// 每幀更新：有新刺激時重新轉向，轉向完成後注視計時，時間到時結束注意。
        /// </summary>
        public void Update(BTAction action)
        {
            if (_context.AttentionRefreshed)
            {
                _context.AttentionRefreshed = false;
                StartTurning();
            }

            switch (_state)
            {
                case State.Turning:
                    if (TurnTowardsAttention())
                    {
                        _state = State.Staring;
                        _stareTimer = _context.Data.AttentionDuration;
                    }
                    break;

                case State.Staring:
                    _stareTimer -= Time.deltaTime;

                    if (_stareTimer <= 0f)
                        _context.HasAttention = false;
                    break;
            }
        }

        /// <summary>
        /// 離開：結束注意、重置狀態並恢復移動。
        /// </summary>
        public void Exit()
        {
            _context.HasAttention = false;
            _context.AttentionRefreshed = false;
            StartTurning();

            if (_context.Agent.isOnNavMesh)
                _context.Agent.isStopped = false;
        }

        private void StartTurning()
        {
            _state = State.Turning;
            _stareTimer = 0f;
        }

        /// <summary>
        /// 身體水平轉向注意點。
        /// </summary>
        /// <returns>水平角度差小於 FacingThreshold 時為 true。</returns>
        private bool TurnTowardsAttention()
        {
            Vector3 direction = Vector3.ProjectOnPlane(_context.AttentionPosition - _context.Self.position, Vector3.up);

            // 注意點幾乎就在腳下時無法判斷方向，直接視為轉到位
            if (direction.sqrMagnitude < 0.0001f)
                return true;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _context.Self.rotation = Quaternion.RotateTowards(
                _context.Self.rotation,
                targetRotation,
                _context.Data.AttentionTurnSpeed * Time.deltaTime);

            Vector3 forward = Vector3.ProjectOnPlane(_context.Self.forward, Vector3.up);
            return Vector3.Angle(forward, direction) < FacingThreshold;
        }
    }
}
