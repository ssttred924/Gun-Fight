using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 一種表面：記錄各命中類型要播放的表面特效。
    /// </summary>
    [CreateAssetMenu(fileName = "Surface", menuName = "GunFight/Impact System/Surface")]
    public class Surface : ScriptableObject
    {
        /// <summary>
        /// 命中類型與對應的表面特效。
        /// </summary>
        [Serializable]
        public class SurfaceImpactTypeEffect
        {
            [SerializeField] private ImpactType _impactType;

            [SerializeField] private SurfaceEffect _surfaceEffect;

            /// <summary>命中類型。</summary>
            public ImpactType ImpactType => _impactType;

            /// <summary>此命中類型要播放的表面特效。</summary>
            public SurfaceEffect SurfaceEffect => _surfaceEffect;
        }

        [SerializeField] private List<SurfaceImpactTypeEffect> _impactTypeEffects = new List<SurfaceImpactTypeEffect>();

        /// <summary>各命中類型對應的表面特效。</summary>
        public IReadOnlyList<SurfaceImpactTypeEffect> ImpactTypeEffects => _impactTypeEffects;
    }
}
