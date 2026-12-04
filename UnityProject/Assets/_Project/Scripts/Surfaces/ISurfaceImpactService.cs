using UnityEngine;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 依命中物體的材質播放對應的表面特效。
    /// </summary>
    public interface ISurfaceImpactService
    {
        /// <summary>
        /// 處理一次命中。
        /// </summary>
        /// <param name="collider">被命中的 Collider；為 null 時略過。</param>
        /// <param name="point">命中點。</param>
        /// <param name="normal">命中面的法線。</param>
        /// <param name="impact">命中類型。</param>
        /// <param name="volumeScale">音量倍率，與音效本身的隨機音量相乘。</param>
        void HandleImpact(Collider collider, Vector3 point, Vector3 normal, ImpactType impact, float volumeScale = 1f);
    }
}
