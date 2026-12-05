namespace GunFight.Weapons
{
    /// <summary>
    /// 可以接收備用彈藥補充的對象（例如拾取彈藥的玩家）。
    /// </summary>
    public interface IAmmoReceiver
    {
        /// <summary>
        /// 補充備用彈藥。
        /// </summary>
        /// <param name="amount">想加入的數量。</param>
        /// <returns>實際加入的數量；無法接收時為 0。</returns>
        int AddAmmo(int amount);
    }
}
