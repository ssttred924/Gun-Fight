using GunFight.AI.BehaviorTree;
using GunFight.Combat;
using GunFight.Data;
using UnityEngine;
using UnityEngine.AI;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 敵人 AI 的進入點：由外部呼叫 <see cref="Initialize"/> 注入目標後，每幀更新感知與行為樹。
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    public class EnemyBrain : MonoBehaviour
    {
        [SerializeField] private EnemyData _data;
        [SerializeField] private Transform _eye;
        [SerializeField] private Transform[] _patrolPoints;
        [SerializeField] private LayerMask _obstacleMask;

        private NavMeshAgent _agent;
        private Health _health;
        private EnemyContext _context;
        private EnemySensor _sensor;
        private BTNode _root;
        private bool _isRunning;

        /// <summary>
        /// 建立 AI 所需的物件並開始運作。
        /// </summary>
        /// <param name="target">追擊與攻擊的目標。</param>
        public void Initialize(Transform target)
        {
            if (_root != null)
            {
                Debug.LogWarning($"{name}：EnemyBrain 已初始化過，忽略重複呼叫。", this);
                return;
            }

            if (_data == null)
            {
                Debug.LogError($"{name}：EnemyBrain 未指定 EnemyData，無法初始化。", this);
                return;
            }

            _agent = GetComponent<NavMeshAgent>();
            _health = GetComponent<Health>();
            _health.Initialize(_data.MaxHealth);
            _health.Died += OnDied;

            // 未指定 eye 時以自身作為視線與射擊起點
            Transform eyeTransform = _eye != null ? _eye : transform;

            _context = new EnemyContext(transform, _agent, target, _data, _patrolPoints);
            _sensor = new EnemySensor(_context, eyeTransform, _obstacleMask);

            _root = EnemyTreeBuilder.Build(
                _context,
                new AttackBehaviour(_context, eyeTransform),
                new ChaseBehaviour(_context),
                new MoveToLastKnownBehaviour(_context),
                new LookAroundBehaviour(_context),
                new PatrolBehaviour(_context));

            _isRunning = true;
        }

        private void Update()
        {
            if (!_isRunning)
                return;

            _sensor.Tick(Time.deltaTime);

            // 根節點完成後不會自行重跑，需由外部 Reset，否則之後的 Execute 都會直接返回
            if (_root.GetStatus == Status.Finish)
                _root.Reset();

            _root.Execute();
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.Died -= OnDied;
        }

        private void OnDied()
        {
            _isRunning = false;

            // 先讓執行中的行為觸發 Exit（此時 NavMeshAgent 仍啟用），再停用導航
            _root.Reset();

            if (_agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }

            _agent.enabled = false;
        }

        private void OnDrawGizmosSelected()
        {
            if (_data == null)
                return;

            Transform origin = _eye != null ? _eye : transform;
            Vector3 position = origin.position;
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            float halfAngle = _data.ViewAngle * 0.5f;

            // 視野範圍：扇形兩側邊界與視野距離
            Gizmos.color = Color.yellow;
            Vector3 leftEdge = Quaternion.AngleAxis(-halfAngle, Vector3.up) * forward * _data.ViewDistance;
            Vector3 rightEdge = Quaternion.AngleAxis(halfAngle, Vector3.up) * forward * _data.ViewDistance;
            Gizmos.DrawLine(position, position + leftEdge);
            Gizmos.DrawLine(position, position + rightEdge);
            DrawArc(position, forward, halfAngle, _data.ViewDistance);

            // 攻擊距離
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _data.AttackRange);

            // 執行中：看得到目標時畫出視線，有最後目擊位置時標出位置
            if (_context == null)
                return;

            if (_context.CanSeeTarget && _context.Target != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(position, _context.Target.position);
            }

            if (_context.HasLastKnownPosition)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(_context.LastKnownPosition, 0.3f);
            }
        }

        private static void DrawArc(Vector3 center, Vector3 forward, float halfAngle, float radius)
        {
            const int Segments = 24;
            Vector3 previous = center + Quaternion.AngleAxis(-halfAngle, Vector3.up) * forward * radius;

            for (int i = 1; i <= Segments; i++)
            {
                float angle = Mathf.Lerp(-halfAngle, halfAngle, i / (float)Segments);
                Vector3 next = center + Quaternion.AngleAxis(angle, Vector3.up) * forward * radius;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }
    }
}
