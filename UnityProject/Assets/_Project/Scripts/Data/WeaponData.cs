using UnityEngine;

namespace GunFight.Data
{
    /// <summary>
    /// 槍械的數值設定。
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponData", menuName = "GunFight/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("傷害")]
        [SerializeField, Min(0f)] private float _damage = 20f;
        [SerializeField, Min(0f)] private float _range = 100f;

        [Header("射擊")]
        [SerializeField, Min(0f)] private float _fireRate = 10f;
        [SerializeField, Range(0f, 45f)] private float _spreadAngle = 1f;
        [SerializeField] private bool _isAutomatic = true;

        [Header("彈藥")]
        [SerializeField, Min(1)] private int _magazineSize = 30;
        [SerializeField, Min(0f)] private float _reloadTime = 1.5f;

        /// <summary>每發傷害。</summary>
        public float Damage => _damage;

        /// <summary>每秒射擊次數。</summary>
        public float FireRate => _fireRate;

        /// <summary>彈匣容量。</summary>
        public int MagazineSize => _magazineSize;

        /// <summary>換彈所需秒數。</summary>
        public float ReloadTime => _reloadTime;

        /// <summary>射程。</summary>
        public float Range => _range;

        /// <summary>最大散布角度（偏離瞄準方向的最大角度，單位：度）。</summary>
        public float SpreadAngle => _spreadAngle;

        /// <summary>是否為全自動武器（按住連射）。</summary>
        public bool IsAutomatic => _isAutomatic;
    }
}
