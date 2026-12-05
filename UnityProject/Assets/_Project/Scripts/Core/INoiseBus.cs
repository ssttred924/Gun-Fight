using System;

namespace GunFight.Core
{
    /// <summary>
    /// 噪音頻道：發出者呼叫 <see cref="Emit"/>，聆聽者訂閱 <see cref="NoiseEmitted"/>。
    /// </summary>
    public interface INoiseBus
    {
        /// <summary>有噪音發出時觸發。</summary>
        event Action<NoiseInfo> NoiseEmitted;

        /// <summary>
        /// 發出噪音，通知所有聆聽者。
        /// </summary>
        void Emit(NoiseInfo info);
    }
}
