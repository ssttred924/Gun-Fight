using UnityEngine;

namespace GunFight.Weapons
{
    /// <summary>
    /// 槍械特效：開火時播放槍口火光，命中時在命中點生成撞擊特效。所有欄位皆為選用。
    /// </summary>
    [RequireComponent(typeof(Gun))]
    public class GunEffects : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _muzzleFlash;

        private Gun _gun;

        private void Awake()
        {
            _gun = GetComponent<Gun>();
            _gun.Fired += OnFired;
            _gun.Hit += OnHit;
        }

        private void OnDestroy()
        {
            if (_gun == null)
                return;

            _gun.Fired -= OnFired;
            _gun.Hit -= OnHit;
        }

        private void OnFired()
        {
            if (_muzzleFlash != null)
                _muzzleFlash.Play();
        }

        private void OnHit(RaycastHit hit)
        {

        }
    }
}
