using GunFight.AI.BehaviorTree;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 追擊：持續把目的地設為目標位置，使用 chaseSpeed。
    /// </summary>
    public class ChaseBehaviour
    {
        private readonly EnemyContext _context;

        /// <summary>
        /// 建立追擊行為。
        /// </summary>
        public ChaseBehaviour(EnemyContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 進入追擊：設定速度並立即前往目標（BTAction 進入當幀不會呼叫 Update）。
        /// </summary>
        public void Enter()
        {
            if (!_context.Agent.isOnNavMesh)
                return;

            _context.Agent.isStopped = false;
            _context.Agent.speed = _context.Data.ChaseSpeed;
            MoveToTarget();
        }

        /// <summary>
        /// 每幀更新目的地為目標位置。
        /// </summary>
        public void Update(BTAction action)
        {
            if (!_context.Agent.isOnNavMesh)
                return;

            MoveToTarget();
        }

        /// <summary>
        /// 離開追擊。目的地由下一個行為接手設定。
        /// </summary>
        public void Exit()
        {
        }

        private void MoveToTarget()
        {
            if (_context.Target != null)
                _context.Agent.SetDestination(_context.Target.position);
        }
    }
}
