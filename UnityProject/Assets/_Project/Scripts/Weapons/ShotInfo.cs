using UnityEngine;

namespace GunFight.Weapons
{
    /// <summary>
    /// 單發射擊的結果，供特效與 UI 使用。
    /// </summary>
    public readonly struct ShotInfo
    {
        /// <summary>射線起點（瞄準起點，不是槍口）。</summary>
        public Vector3 Origin { get; }

        /// <summary>射線方向（已含散布）。</summary>
        public Vector3 Direction { get; }

        /// <summary>彈道終點：命中時為命中點，未命中時為 Origin + Direction * range。</summary>
        public Vector3 EndPoint { get; }

        /// <summary>是否命中任何物體。</summary>
        public bool HasHit { get; }

        /// <summary>命中資訊；HasHit 為 false 時為預設值。</summary>
        public RaycastHit Hit { get; }

        /// <summary>
        /// 建立射擊結果。
        /// </summary>
        public ShotInfo(Vector3 origin, Vector3 direction, Vector3 endPoint, bool hasHit, RaycastHit hit)
        {
            Origin = origin;
            Direction = direction;
            EndPoint = endPoint;
            HasHit = hasHit;
            Hit = hit;
        }
    }
}
