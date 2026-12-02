using UnityEngine;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 敵人視覺感知：依距離、視野角度與遮蔽判斷是否看得到目標，並把結果寫入 <see cref="EnemyContext"/>。
    /// </summary>
    public class EnemySensor
    {
        private readonly EnemyContext _context;
        private readonly Transform _eye;
        private readonly LayerMask _obstacleMask;

        // 距離上次實際看到目標經過的秒數；初始為無限大代表從未看到
        private float _timeSinceLastSeen = float.PositiveInfinity;

        /// <summary>
        /// 建立感知器。
        /// </summary>
        /// <param name="context">敵人狀態資料。</param>
        /// <param name="eye">視線起點。</param>
        /// <param name="obstacleMask">會遮蔽視線的圖層。</param>
        public EnemySensor(EnemyContext context, Transform eye, LayerMask obstacleMask)
        {
            _context = context;
            _eye = eye;
            _obstacleMask = obstacleMask;
        }

        /// <summary>
        /// 更新感知結果。
        /// </summary>
        public void Tick(float deltaTime)
        {
            if (IsTargetVisible())
            {
                _timeSinceLastSeen = 0f;
                _context.CanSeeTarget = true;
                _context.LastKnownPosition = _context.Target.position;
                _context.HasLastKnownPosition = true;
                return;
            }

            // 看不到後，在 sightMemoryTime 內仍視為看得到，避免短暫遮蔽造成行為抖動
            _timeSinceLastSeen += deltaTime;
            _context.CanSeeTarget = _timeSinceLastSeen <= _context.Data.SightMemoryTime;
        }

        private bool IsTargetVisible()
        {
            Transform target = _context.Target;

            if (target == null)
                return false;

            Vector3 eyePosition = _eye.position;
            Vector3 toTarget = target.position - eyePosition;
            float distance = toTarget.magnitude;

            // 距離檢查
            if (distance > _context.Data.ViewDistance)
                return false;

            // 視野角度檢查（只看水平方向，避免高低差影響角度）
            Vector3 flatToTarget = Vector3.ProjectOnPlane(toTarget, Vector3.up);
            Vector3 flatForward = Vector3.ProjectOnPlane(_context.Self.forward, Vector3.up);

            if (flatToTarget.sqrMagnitude > 0.0001f &&
                Vector3.Angle(flatForward, flatToTarget) > _context.Data.ViewAngle * 0.5f)
                return false;

            // 遮蔽檢查：eye 到目標之間有障礙物就看不到
            if (distance > 0.0001f &&
                Physics.Raycast(eyePosition, toTarget / distance, distance, _obstacleMask,QueryTriggerInteraction.Ignore))
                return false;

            return true;
        }
    }
}
