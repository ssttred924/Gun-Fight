using System;

namespace GunFight.Core
{
    /// <summary>
    /// 噪音頻道的預設實作：把收到的噪音直接轉發給所有訂閱者。
    /// </summary>
    public class NoiseBus : INoiseBus
    {
        /// <inheritdoc />
        public event Action<NoiseInfo> NoiseEmitted;

        /// <inheritdoc />
        public void Emit(NoiseInfo info)
        {
            NoiseEmitted?.Invoke(info);
        }
    }
}
