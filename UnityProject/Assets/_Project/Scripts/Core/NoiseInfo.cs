using UnityEngine;

namespace GunFight.Core
{
    /// <summary>
    /// 一次噪音的資訊。
    /// </summary>
    public readonly struct NoiseInfo
    {
        /// <summary>噪音發生的位置（世界座標）。</summary>
        public Vector3 Position { get; }

        /// <summary>發出噪音的物件。</summary>
        public GameObject Source { get; }

        /// <summary>
        /// 建立噪音資訊。
        /// </summary>
        public NoiseInfo(Vector3 position, GameObject source)
        {
            Position = position;
            Source = source;
        }
    }
}
