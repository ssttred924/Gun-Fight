namespace GunFight.Combat
{
    /// <summary>
    /// 可受到傷害的物件。
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// 承受一次傷害。
        /// </summary>
        void TakeDamage(DamageInfo info);
    }
}
