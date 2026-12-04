using UnityEngine;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 物件的材質種類。
    /// </summary>
    public enum MaterialType
    {
        Wood,
        Metal,
        Stone,
        Flesh,
        Grass,
        Sand,
        Water,
        Armed
    }

    /// <summary>
    /// 標記物件的材質種類，命中時以此決定播放哪一種表面特效。
    /// 放在 Collider 本身或其任一父物件上皆可。
    /// </summary>
    public class ObjectMaterialInfo : MonoBehaviour
    {
        [SerializeField] private MaterialType materialType;

        /// <summary>物件的材質種類。</summary>
        public MaterialType MaterialType => materialType;
    }
}
