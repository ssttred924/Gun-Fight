using System;

namespace GunFight.Weapons
{
    /// <summary>
    /// 備用彈藥：換彈時從這裡取出子彈補進彈夾。
    /// </summary>
    public class AmmoReserve
    {
        /// <summary>目前的備用彈藥數。</summary>
        public int Current { get; private set; }

        /// <summary>備用彈藥上限。</summary>
        public int Max { get; }

        /// <summary>數量有變動時觸發，參數為（目前, 上限）。</summary>
        public event Action<int, int> Changed;

        /// <summary>
        /// 建立備用彈藥。
        /// </summary>
        /// <param name="initial">初始數量；超過上限時以上限為準，小於 0 時視為 0。</param>
        /// <param name="max">上限；小於 0 時視為 0。</param>
        public AmmoReserve(int initial, int max)
        {
            Max = Math.Max(0, max);
            Current = Math.Max(0, Math.Min(initial, Max));
        }

        /// <summary>
        /// 取出不超過目前數量的子彈。
        /// </summary>
        /// <param name="requested">想取出的數量；小於等於 0 時不做任何事。</param>
        /// <returns>實際取出的數量。</returns>
        public int Take(int requested)
        {
            if (requested <= 0)
                return 0;

            int taken = Math.Min(requested, Current);

            if (taken > 0)
            {
                Current -= taken;
                Changed?.Invoke(Current, Max);
            }

            return taken;
        }

        /// <summary>
        /// 加入子彈，總數不超過上限。
        /// </summary>
        /// <param name="amount">想加入的數量；小於等於 0 時不做任何事。</param>
        /// <returns>實際加入的數量。</returns>
        public int Add(int amount)
        {
            if (amount <= 0)
                return 0;

            int added = Math.Min(amount, Max - Current);

            if (added > 0)
            {
                Current += added;
                Changed?.Invoke(Current, Max);
            }

            return added;
        }
    }
}
