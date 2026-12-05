using UnityEngine;

namespace GunFight.Core
{
    /// <summary>
    /// 集中存放所有 Animator 參數的 hash，避免在程式中直接寫字串。
    /// 在任何 Animator Controller 新增、改名或刪除參數時，必須同步更新此檔。
    /// </summary>
    public static class AnimatorParams
    {
        /// <summary>型別：Bool。使用於：Enemy.controller。</summary>
        public static readonly int IsAttacking = Animator.StringToHash("IsAttacking");

        /// <summary>型別：Float。使用於：Enemy.controller。</summary>
        public static readonly int Speed = Animator.StringToHash("Speed");

        /// <summary>型別：Trigger。使用於：Enemy.controller。</summary>
        public static readonly int DyingTrigger = Animator.StringToHash("DyingTrigger");

        /// <summary>型別：Int。使用於：Enemy.controller。</summary>
        public static readonly int DyingType = Animator.StringToHash("DyingType");
    }
}
