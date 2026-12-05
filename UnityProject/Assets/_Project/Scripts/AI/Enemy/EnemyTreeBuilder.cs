using GunFight.AI.BehaviorTree;
using UnityEngine;

namespace GunFight.AI.Enemy
{
    /// <summary>
    /// 組裝敵人行為樹，並把行為物件綁定到各 BTAction 的事件。
    /// </summary>
    public static class EnemyTreeBuilder
    {
        private const int AttackPriority = 100;
        private const int ChasePriority = 80;
        private const int AttentionPriority = 60;
        private const int SearchPriority = 50;
        private const int PatrolPriority = 10;
        private const int WanderPriority = 10;
        private const int DisabledPriority = -1;

        // 攻擊中時放寬攻擊距離的倍率，避免目標在邊界來回時頻繁切換攻擊與追擊
        private const float AttackRangeHysteresis = 1.2f;

        // duration 為 -1 的 BTAction 會持續執行直到被 Reset 或 Finish
        private const float Endless = -1f;

        /// <summary>
        /// 建立行為樹並回傳根節點（BTSelect），由呼叫端每幀呼叫 Execute()。
        /// </summary>
        public static BTNode Build(
            EnemyContext context,
            AttackBehaviour attack,
            ChaseBehaviour chase,
            AttentionBehaviour attention,
            MoveToLastKnownBehaviour moveToLastKnown,
            LookAroundBehaviour lookAround,
            PatrolBehaviour patrol,
            WanderBehaviour wander)
        {
            // 攻擊
            BTAction attackNode = new BTAction(Endless, WaitType.NoWait, "Attack");
            attackNode.OnEnter += attack.Enter;
            attackNode.OnUpdate += attack.Update;
            attackNode.OnExit += attack.Exit;
            attackNode.Priority = () => IsTargetInAttackRange(context) ? AttackPriority : DisabledPriority;

            // 追擊
            BTAction chaseNode = new BTAction(Endless, WaitType.NoWait, "Chase");
            chaseNode.OnEnter += chase.Enter;
            chaseNode.OnUpdate += chase.Update;
            chaseNode.OnExit += chase.Exit;
            chaseNode.Priority = () => context.CanSeeTarget ? ChasePriority : DisabledPriority;

            // 注意：聽到噪音或受到攻擊時轉向來源
            BTAction attentionNode = new BTAction(Endless, WaitType.NoWait, "Attention");
            attentionNode.OnEnter += attention.Enter;
            attentionNode.OnUpdate += attention.Update;
            attentionNode.OnExit += attention.Exit;
            attentionNode.Priority = () => context.HasAttention ? AttentionPriority : DisabledPriority;

            // 搜索：前往最後目擊位置 → 環顧四周
            BTAction moveToLastKnownNode = new BTAction(Endless, WaitType.NoWait, "MoveToLastKnown");
            moveToLastKnownNode.OnEnter += moveToLastKnown.Enter;
            moveToLastKnownNode.OnUpdate += moveToLastKnown.Update;
            moveToLastKnownNode.OnExit += moveToLastKnown.Exit;

            BTAction lookAroundNode = new BTAction(context.Data.LookAroundDuration, WaitType.NoWait, "LookAround");
            lookAroundNode.OnEnter += lookAround.Enter;
            lookAroundNode.OnUpdate += lookAround.Update;
            lookAroundNode.OnExit += lookAround.Exit;

            BTSequence searchNode = new BTSequence("Search");
            searchNode.AddChildNode(moveToLastKnownNode);
            searchNode.AddChildNode(lookAroundNode);
            searchNode.Priority = () => context.HasLastKnownPosition && !context.CanSeeTarget
                ? SearchPriority
                : DisabledPriority;

            // 巡邏
            BTAction patrolNode = new BTAction(Endless, WaitType.NoWait, "Patrol");
            patrolNode.OnEnter += patrol.Enter;
            patrolNode.OnUpdate += patrol.Update;
            patrolNode.OnExit += patrol.Exit;
            patrolNode.Priority = () => HasPatrolPoints(context) ? PatrolPriority : DisabledPriority;

            // 遊走：沒有巡邏點時取代巡邏
            BTAction wanderNode = new BTAction(Endless, WaitType.NoWait, "Wander");
            wanderNode.OnEnter += wander.Enter;
            wanderNode.OnUpdate += wander.Update;
            wanderNode.OnExit += wander.Exit;
            wanderNode.Priority = () => HasPatrolPoints(context) ? DisabledPriority : WanderPriority;

            // 根節點：依優先度選擇分支
            BTSelect root = new BTSelect("EnemyRoot");
            root.AddChildNode(attackNode);
            root.AddChildNode(chaseNode);
            root.AddChildNode(attentionNode);
            root.AddChildNode(searchNode);
            root.AddChildNode(patrolNode);
            root.AddChildNode(wanderNode);
            return root;
        }

        private static bool HasPatrolPoints(EnemyContext context)
        {
            return context.PatrolPoints != null && context.PatrolPoints.Length > 0;
        }

        private static bool IsTargetInAttackRange(EnemyContext context)
        {
            if (!context.CanSeeTarget || context.Target == null)
                return false;

            float range = context.IsAttacking
                ? context.Data.AttackRange * AttackRangeHysteresis
                : context.Data.AttackRange;

            float distance = Vector3.Distance(context.Self.position, context.Target.position);
            return distance <= range;
        }
    }
}
