using System;

namespace GunFight.Weapons
{
    /// <summary>
    /// 備用彈藥：換彈時從這裡取出子彈補進彈夾。
    /// </summary>
    public class AmmoReserve
    {
        private int _current;

        /// <summary>是否為無限備用彈藥。</summary>
        public bool IsInfinite { get; }

        /// <summary>目前的備用彈藥數；無限時為 int.MaxValue。</summary>
        public int Current => IsInfinite ? int.MaxValue : _current;

        /// <summary>備用彈藥上限；無限時為 int.MaxValue。</summary>
        public int Max { get; }

        /// <summary>數量有變動時觸發，參數為（目前, 上限）。無限時不會觸發。</summary>
        public event Action<int, int> Changed;

        /// <summary>
        /// 建立備用彈藥。
        /// </summary>
        /// <param name="initial">初始數量；超過上限時以上限為準，小於 0 時視為 0。</param>
        /// <param name="max">上限；小於 0 時視為 0。</param>
        public AmmoReserve(int initial, int max)
        {
            Max = Math.Max(0, max);
            _current = Math.Max(0, Math.Min(initial, Max));
        }

        private AmmoReserve()
        {
            IsInfinite = true;
            Max = int.MaxValue;
        }

        /// <summary>
        /// 建立無限備用彈藥：Take 一律取得要求的數量，Add 不做任何事。
        /// </summary>
        public static AmmoReserve CreateInfinite()
        {
            return new AmmoReserve();
        }

        /// <summary>
        /// 取出不超過目前數量的子彈。
        /// </summary>
        /// <param name="requested">想取出的數量；小於等於 0 時不做任何事。</param>
        /// <returns>實際取出的數量；無限時等於 requested。</returns>
        public int Take(int requested)
        {
            if (requested <= 0)
                return 0;

            if (IsInfinite)
                return requested;

            int taken = Math.Min(requested, _current);

            if (taken > 0)
            {
                _current -= taken;
                Changed?.Invoke(_current, Max);
            }

            return taken;
        }

        /// <summary>
        /// 加入子彈，總數不超過上限。
        /// </summary>
        /// <param name="amount">想加入的數量；小於等於 0 時不做任何事。</param>
        /// <returns>實際加入的數量；無限時為 0。</returns>
        public int Add(int amount)
        {
            if (amount <= 0 || IsInfinite)
                return 0;

            int added = Math.Min(amount, Max - _current);

            if (added > 0)
            {
                _current += added;
                Changed?.Invoke(_current, Max);
            }

            return added;
        }
    }
}
