using System;
using System.Collections.Generic;
using System.Text;
using GunFight.AI.BehaviorTree;
using GunFight.Combat;
using GunFight.Core;
using GunFight.Data;
using GunFight.Weapons;
using UnityEngine;
using UnityEngine.AI;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 敵人 AI 的進入點：由外部呼叫 <see cref="Initialize"/> 注入目標後，每幀更新感知與行為樹。
    /// </summary>
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Health))]
    public class EnemyBrain : MonoBehaviour
    {
        [SerializeField] private EnemyData _data;
        [SerializeField] private Transform _eye;
        [SerializeField] private Transform[] _patrolPoints;
        [SerializeField] private LayerMask _obstacleMask;
        [SerializeField] private Gun _gun;
        [SerializeField] private Transform _aimOrigin;
        [SerializeField, Min(0f), Tooltip("移動動畫參數的平滑時間（秒）")]
        private float _moveAnimationDampTime = 0.1f;

        [Header("除錯（Play Mode 時自動更新，請勿手動修改）")]
        [SerializeField] private string _currentBehaviour;

        // 除錯顯示用：本幀走訪出的執行路徑與目前顯示中的路徑，路徑沒變時不重組字串
        private readonly List<BTNode> _pathBuffer = new List<BTNode>();
        private readonly List<BTNode> _displayedPath = new List<BTNode>();
        private readonly StringBuilder _pathBuilder = new StringBuilder();

        private Animator _animator;
        private NavMeshAgent _agent;
        private Health _health;
        private EnemyContext _context;
        private EnemySensor _sensor;
        private BTNode _root;
        private INoiseBus _noiseBus;
        // AI 是否運作中：Initialize 後為 true，Stop 或死亡後為 false
        private bool _isActive;

        /// <summary>敵人持有的槍械；未指定時為 null。</summary>
        public Gun Gun => _gun;

        /// <summary>
        /// 建立 AI 所需的物件並開始運作。
        /// </summary>
        /// <param name="target">追擊與攻擊的目標。</param>
        /// <param name="noiseBus">聆聽噪音的頻道；null 時聽不到噪音。</param>
        public void Initialize(Transform target, INoiseBus noiseBus)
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
            _animator = GetComponent<Animator>();
            _health = GetComponent<Health>();
            _health.Initialize(_data.MaxHealth);
            _health.Died += OnDied;
            _health.Damaged += OnDamaged;

            _noiseBus = noiseBus;

            if (_noiseBus != null)
            {
                _noiseBus.NoiseEmitted += OnNoiseEmitted;
            }
            else
            {
                Debug.LogWarning($"{name}：EnemyBrain 未取得 INoiseBus，將聽不到噪音。", this);
            }

            // 未指定 eye 時以自身作為視線起點
            Transform eyeTransform = _eye != null ? _eye : transform;

            // 敵人使用無限備用彈藥，彈夾打空時仍會照常換彈
            if (_gun != null)
            {
                _gun.Initialize(_aimOrigin, gameObject, AmmoReserve.CreateInfinite());
            }
            else
            {
                Debug.LogWarning($"{name}：EnemyBrain 未指定 Gun，將無法射擊。", this);
            }

            _context = new EnemyContext(transform, _agent, target, _data, _patrolPoints, _gun, _aimOrigin);
            _sensor = new EnemySensor(_context, eyeTransform, _obstacleMask);

            _root = EnemyTreeBuilder.Build(
                _context,
                new AttackBehaviour(_context),
                new ChaseBehaviour(_context),
                new AttentionBehaviour(_context),
                new MoveToLastKnownBehaviour(_context),
                new LookAroundBehaviour(_context),
                new PatrolBehaviour(_context),
                new WanderBehaviour(_context));

            _isActive = true;
        }

        private void Update()
        {
            if (!_isActive)
                return;

            _sensor.Tick(Time.deltaTime);

            // 根節點完成後不會自行重跑，需由外部 Reset，否則之後的 Execute 都會直接返回
            if (_root.GetStatus == Status.Finish)
                _root.Reset();

            _root.Execute();

            HandleAnimation();
            UpdateCurrentBehaviour();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        /// <summary>
        /// 取消噪音頻道與 Health 的所有訂閱。重複呼叫不會有問題。
        /// </summary>
        private void Unsubscribe()
        {
            if (_noiseBus != null)
                _noiseBus.NoiseEmitted -= OnNoiseEmitted;

            if (_health != null)
            {
                _health.Died -= OnDied;
                _health.Damaged -= OnDamaged;
            }
        }

        /// <summary>
        /// 聽到噪音：不是自己發出、且在 hearingRange 內時被吸引注意。
        /// </summary>
        private void OnNoiseEmitted(NoiseInfo info)
        {
            if (!_isActive || info.Source == gameObject)
                return;

            if (Vector3.Distance(transform.position, info.Position) > _data.HearingRange)
                return;

            _context.TryAttract(info.Position);
        }

        /// <summary>
        /// 受到攻擊：有來源時注意來源當下的位置，沒有來源時注意命中方向的反方向 5 公尺處。
        /// </summary>
        private void OnDamaged(DamageInfo info)
        {
            if (!_isActive)
                return;

            Vector3 position = info.Source != null
                ? info.Source.transform.position
                : transform.position - info.HitDirection * 5f;

            _context.TryAttract(position);
        }

        /// <summary>
        /// 停止行為樹與 NavMeshAgent，之後不再更新感知與行為。未初始化或已停止時不做任何事。
        /// </summary>
        public void Stop()
        {
            if (!_isActive)
                return;

            Halt();
            _currentBehaviour = "Stopped";
        }

        private void OnDied()
        {
            Unsubscribe();
            Halt();
            _currentBehaviour = "Dead";
            _agent.enabled = false;
            _animator.SetInteger(AnimatorParams.DyingType, UnityEngine.Random.Range(1, 4));
            _animator.SetTrigger(AnimatorParams.DyingTrigger);
        }

        /// <summary>
        /// 停止行為樹並讓 NavMeshAgent 停在原地。
        /// </summary>
        private void Halt()
        {
            _isActive = false;

            // 先讓執行中的行為觸發 Exit（此時 NavMeshAgent 仍啟用），再停止導航
            _root?.Reset();

            _displayedPath.Clear();

            if (_agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }
        }

        /// <summary>
        /// 控制動畫播放
        /// 根據目前agent移動計算該是甚麼移動動畫
        /// Mathf.InverseLerp(a, b, v) 計算的是「v 位在 a 到 b 之間的哪個比例」，結果介於 0～1
        /// 巡邏速度走路時，Speed 剛好是 0.5，全速追擊時是 1
        /// </summary>
        private void HandleAnimation()
        {
            float speed = _agent.velocity.magnitude;
            float animSpeed = speed <= _data.PatrolSpeed
                ? Mathf.InverseLerp(0f, _data.PatrolSpeed, speed) * 0.5f
                : 0.5f + Mathf.InverseLerp(_data.PatrolSpeed, _data.ChaseSpeed, speed) * 0.5f;

            _animator.SetFloat(AnimatorParams.Speed, animSpeed, _moveAnimationDampTime, Time.deltaTime);
            _animator.SetBool(AnimatorParams.IsAttacking, _context.IsAttacking);
        }

        /// <summary>
        /// 從根節點沿著執行中的子節點往下走，把路徑名稱寫入 Inspector 顯示欄位，
        /// 例如「EnemyRoot > Search > LookAround」。
        /// </summary>
        private void UpdateCurrentBehaviour()
        {
            _pathBuffer.Clear();

            BTNode node = _root;
            while (node != null)
            {
                _pathBuffer.Add(node);
                node = GetRunningChild(node);
            }

            if (IsSamePath(_pathBuffer, _displayedPath))
                return;

            _displayedPath.Clear();
            _displayedPath.AddRange(_pathBuffer);

            _pathBuilder.Clear();
            for (int i = 0; i < _displayedPath.Count; i++)
            {
                if (i > 0)
                    _pathBuilder.Append(" > ");

                _pathBuilder.Append(_displayedPath[i].NodeName);
            }

            _currentBehaviour = _pathBuilder.ToString();
        }

        private static BTNode GetRunningChild(BTNode node)
        {
            if (node is BTSelect select)
                return select.RunningNode;

            if (node is BTSequence sequence)
                return sequence.RunningNode;

            return null;
        }

        private static bool IsSamePath(List<BTNode> a, List<BTNode> b)
        {
            if (a.Count != b.Count)
                return false;

            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] != b[i])
                    return false;
            }

            return true;
        }

        private void OnDrawGizmos()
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

            // 聽力範圍
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, _data.HearingRange);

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
