using System.Collections.Generic;
using UnityEngine;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 所有材質種類與表面的對應表，以及找不到對應時使用的預設表面。
    /// </summary>
    [CreateAssetMenu(fileName = "SurfaceCatalog", menuName = "GunFight/Impact System/Surface Catalog")]
    public class SurfaceCatalog : ScriptableObject
    {
        [SerializeField] private List<SurfaceType> _surfaces = new List<SurfaceType>();
        [SerializeField] private Surface _defaultSurface;

        /// <summary>材質種類與表面的對應。</summary>
        public IReadOnlyList<SurfaceType> Surfaces => _surfaces;

        /// <summary>沒有 ObjectMaterialInfo 或查不到對應時使用的表面。</summary>
        public Surface DefaultSurface => _defaultSurface;
    }
}
