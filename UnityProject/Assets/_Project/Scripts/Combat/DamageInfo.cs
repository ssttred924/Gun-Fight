using UnityEngine;

namespace GunFight.Combat
{
    /// <summary>
    /// 單次傷害的資訊。
    /// </summary>
    public readonly struct DamageInfo
    {
        /// <summary>傷害量。</summary>
        public float Amount { get; }

        /// <summary>命中點（世界座標）。</summary>
        public Vector3 HitPoint { get; }

        /// <summary>命中方向（由攻擊者指向受擊者）。</summary>
        public Vector3 HitDirection { get; }

        /// <summary>造成傷害的來源物件。</summary>
        public GameObject Source { get; }

        /// <summary>
        /// 建立傷害資訊。
        /// </summary>
        public DamageInfo(float amount, Vector3 hitPoint, Vector3 hitDirection, GameObject source)
        {
            Amount = amount;
            HitPoint = hitPoint;
            HitDirection = hitDirection;
            Source = source;
        }
    }
}
