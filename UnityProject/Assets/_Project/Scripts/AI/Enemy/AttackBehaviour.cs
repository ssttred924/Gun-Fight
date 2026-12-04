using GunFight.AI.BehaviorTree;
using GunFight.Weapons;
using UnityEngine;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 攻擊：停止移動並轉向目標，以「瞄準 → 點放 → 停頓 → 點放…」的節奏透過 Gun 射擊。
    /// 各階段以計時器推進，不使用 Coroutine。
    /// </summary>
    public class AttackBehaviour
    {
        private enum Phase
        {
            // 發現目標後等待 reactionTime 才開第一槍
            Aiming,

            // 連續射擊直到本次點放的發數用完
            Bursting,

            // 兩次點放之間的停頓
            Pausing
        }

        private readonly EnemyContext _context;
        private Phase _phase;
        private float _phaseTimer;
        private int _shotsRemaining;

        /// <summary>
        /// 建立攻擊行為。
        /// </summary>
        /// <param name="context">敵人狀態資料，射擊使用其中的 Gun 與 AimOrigin。</param>
        public AttackBehaviour(EnemyContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 進入攻擊：停止移動、標記為攻擊中，並從瞄準階段開始。
        /// </summary>
        public void Enter()
        {
            _context.IsAttacking = true;

            if (_context.Agent.isOnNavMesh)
            {
                _context.Agent.isStopped = true;
                _context.Agent.ResetPath();
            }

            _phase = Phase.Aiming;
            _phaseTimer = _context.Data.ReactionTime;

            FaceTarget();
            AimAtTarget();
        }

        /// <summary>
        /// 每幀轉向並瞄準目標，再依目前階段推進射擊節奏。
        /// </summary>
        public void Update(BTAction action)
        {
            FaceTarget();
            AimAtTarget();

            Gun gun = _context.Gun;

            if (gun == null || !gun.IsInitialized)
                return;

            switch (_phase)
            {
                case Phase.Aiming:
                    _phaseTimer -= Time.deltaTime;

                    if (_phaseTimer <= 0f)
                        StartBurst();
                    break;

                case Phase.Bursting:
                    // 換彈中只等待，不消耗本次點放的發數
                    if (gun.IsReloading)
                        break;

                    if (gun.TryFire())
                        _shotsRemaining--;

                    if (_shotsRemaining <= 0)
                        StartPause();
                    break;

                case Phase.Pausing:
                    _phaseTimer -= Time.deltaTime;

                    if (_phaseTimer <= 0f)
                        StartBurst();
                    break;
            }
        }

        /// <summary>
        /// 離開攻擊：取消攻擊中標記、恢復移動並重置階段。
        /// </summary>
        public void Exit()
        {
            _context.IsAttacking = false;

            if (_context.Agent.isOnNavMesh)
                _context.Agent.isStopped = false;

            _phase = Phase.Aiming;
            _phaseTimer = 0f;
            _shotsRemaining = 0;
        }

        private void StartBurst()
        {
            int min = _context.Data.BurstCountMin;
            int max = Mathf.Max(min, _context.Data.BurstCountMax);

            // Random.Range 的 int 版本不含上限，因此加 1 讓 max 也可能被選到
            _shotsRemaining = Random.Range(min, max + 1);
            _phase = Phase.Bursting;
        }

        private void StartPause()
        {
            float min = _context.Data.BurstPauseMin;
            float max = Mathf.Max(min, _context.Data.BurstPauseMax);

            _phaseTimer = Random.Range(min, max);
            _phase = Phase.Pausing;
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

        private void AimAtTarget()
        {
            if (_context.AimOrigin == null || _context.Target == null)
                return;

            _context.AimOrigin.LookAt(_context.Target.position);
        }
    }
}
