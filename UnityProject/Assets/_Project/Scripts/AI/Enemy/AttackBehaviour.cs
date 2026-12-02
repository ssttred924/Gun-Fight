using GunFight.AI.BehaviorTree;
using GunFight.Combat;
using UnityEngine;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 攻擊：停止移動、轉向目標，依 fireRate 從 eye 朝目標 Raycast，命中 IDamageable 時造成傷害。
    /// </summary>
    public class AttackBehaviour
    {
        private readonly EnemyContext _context;
        private readonly Transform _eye;
        private float _fireCooldown;

        /// <summary>
        /// 建立攻擊行為。
        /// </summary>
        /// <param name="context">敵人狀態資料。</param>
        /// <param name="eye">射擊起點。</param>
        public AttackBehaviour(EnemyContext context, Transform eye)
        {
            _context = context;
            _eye = eye;
        }

        /// <summary>
        /// 進入攻擊：停止移動並標記為攻擊中。
        /// </summary>
        public void Enter()
        {
            _context.IsAttacking = true;
            _fireCooldown = 0f;

            if (_context.Agent.isOnNavMesh)
            {
                _context.Agent.isStopped = true;
                _context.Agent.ResetPath();
            }

            FaceTarget();
        }

        /// <summary>
        /// 每幀轉向目標，冷卻結束時射擊。
        /// </summary>
        public void Update(BTAction action)
        {
            FaceTarget();

            if (_context.Data.FireRate <= 0f)
                return;

            _fireCooldown -= Time.deltaTime;

            if (_fireCooldown <= 0f)
            {
                Fire();
                _fireCooldown = 1f /_context.Data.FireRate;
            }
        }

        /// <summary>
        /// 離開攻擊：取消攻擊中標記並恢復移動。
        /// </summary>
        public void Exit()
        {
            _context.IsAttacking = false;

            if (_context.Agent.isOnNavMesh)
                _context.Agent.isStopped = false;
        }

        private void FaceTarget()
        {
            if (_context.Target == null)
                return;

            Vector3 direction = Vector3.ProjectOnPlane(_context.Target.position - _context.Self.position, Vector3.up);

            if (direction.sqrMagnitude < 0.0001f)
                return;

            // 以 NavMeshAgent 的 angularSpeed 作為轉向速度（度／秒）
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _context.Self.rotation = Quaternion.RotateTowards(
                _context.Self.rotation,
                targetRotation,
                _context.Agent.angularSpeed * Time.deltaTime);
        }

        private void Fire()
        {
            if (_context.Target == null)
                return;

            Vector3 origin = _eye.position;
            Vector3 direction = (_context.Target.position - origin).normalized;

            if (!Physics.Raycast(origin, direction, out RaycastHit hit, _context.Data.ViewDistance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return;

            IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();

            if (damageable != null)
                damageable.TakeDamage(new DamageInfo(_context.Data.Damage, hit.point, direction, _context.Self.gameObject));
        }
    }
}
