using GunFight.AI.BehaviorTree;
using UnityEngine;
using UnityEngine.AI;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 隨機遊走：在 wanderRadius 內隨機挑選 NavMesh 上的點前往，抵達後休息一段隨機時間再挑下一點。
    /// 以計時器推進，不使用 Coroutine。
    /// </summary>
    public class WanderBehaviour
    {
        private enum State
        {
            // 前往目標點
            Moving,

            // 抵達後原地休息
            Resting
        }

        // 挑選目標點的最大嘗試次數
        private const int MaxPickAttempts = 5;

        private readonly EnemyContext _context;
        private State _state;
        private float _restTimer;

        /// <summary>
        /// 建立遊走行為。
        /// </summary>
        public WanderBehaviour(EnemyContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 進入遊走：以 patrolSpeed 移動，並挑選第一個目標點。
        /// </summary>
        public void Enter()
        {
            if (!_context.Agent.isOnNavMesh)
                return;

            _context.Agent.speed = _context.Data.PatrolSpeed;
            _context.Agent.isStopped = false;
            PickDestination();
        }

        /// <summary>
        /// 每幀依目前狀態推進：移動中檢查抵達與路徑狀態，休息中倒數計時。
        /// </summary>
        public void Update(BTAction action)
        {
            if (!_context.Agent.isOnNavMesh)
                return;

            switch (_state)
            {
                case State.Moving:
                    UpdateMoving();
                    break;

                case State.Resting:
                    _restTimer -= Time.deltaTime;

                    if (_restTimer <= 0f)
                        PickDestination();
                    break;
            }
        }

        /// <summary>
        /// 離開遊走：重置狀態。目的地由下一個行為接手設定。
        /// </summary>
        public void Exit()
        {
            _state = State.Moving;
            _restTimer = 0f;
        }

        private void UpdateMoving()
        {
            NavMeshAgent agent = _context.Agent;

            if (agent.pathPending)
                return;

            // 目標點無法完整抵達時直接重新挑點
            if (agent.pathStatus == NavMeshPathStatus.PathInvalid ||
                agent.pathStatus == NavMeshPathStatus.PathPartial)
            {
                PickDestination();
                return;
            }

            if (agent.remainingDistance <= agent.stoppingDistance)
                StartRest();
        }

        /// <summary>
        /// 在 wanderRadius 內挑選 NavMesh 上的目標點並開始移動；全部嘗試失敗時先休息再試。
        /// </summary>
        private void PickDestination()
        {
            NavMeshAgent agent = _context.Agent;
            Vector3 origin = _context.Self.position;
            float radius = _context.Data.WanderRadius;

            for (int i = 0; i < MaxPickAttempts; i++)
            {
                // 只在水平方向取點
                Vector2 offset = Random.insideUnitCircle * radius;
                Vector3 candidate = origin + new Vector3(offset.x, 0f, offset.y);

                if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, radius, agent.areaMask))
                    continue;

                if (!agent.SetDestination(hit.position))
                    continue;

                agent.isStopped = false;
                _state = State.Moving;
                return;
            }

            StartRest();
        }

        private void StartRest()
        {
            float min = _context.Data.WanderRestMin;
            float max = Mathf.Max(min, _context.Data.WanderRestMax);

            _context.Agent.isStopped = true;
            _restTimer = Random.Range(min, max);
            _state = State.Resting;
        }
    }
}
