using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 材質種類與表面的對應。
    /// </summary>
    [Serializable]
    public class SurfaceType
    {
        [SerializeField] private Surface _surface;

        [SerializeField] private MaterialType _materialType;

        /// <summary>此材質種類使用的表面。</summary>
        public Surface Surface => _surface;

        /// <summary>材質種類。</summary>
        public MaterialType MaterialType => _materialType;
    }
}
