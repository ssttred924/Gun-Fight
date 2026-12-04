using UnityEngine;

namespace GunFight.Surfaces
{
    /// <summary>
    /// 命中類型（例如子彈、近戰）。本身不含資料，以資產實例作為比對用的 key。
    /// </summary>
    [CreateAssetMenu(fileName = "ImpactType", menuName = "GunFight/Impact System/ImpactType")]
    public class ImpactType : ScriptableObject
    {
    }
}
