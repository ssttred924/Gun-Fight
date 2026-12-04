using GunFight.Combat;
using GunFight.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace GunFight.UI
{
    /// <summary>
    /// 命中回饋：槍械打中 IDamageable 時顯示 marker，經過 showDuration 秒後隱藏。
    /// </summary>
    public class HitMarkerView : MonoBehaviour
    {
        [SerializeField] private GameObject _marker;
        [SerializeField, Min(0f)] private float _showDuration = 0.15f;

        private Gun _gun;
        private float _hideTimer;

        /// <summary>
        /// 綁定要監聽的槍械並先隱藏 marker；重複呼叫時會先解除前一個綁定。
        /// </summary>
        public void Bind(Gun gun)
        {
            Unbind();

            _gun = gun;
            SetMarkerVisible(false);

            if (_gun == null)
                return;

            _gun.Fired += OnFired;
        }

        private void Update()
        {
            if (_hideTimer <= 0f)
                return;

            _hideTimer -= Time.deltaTime;

            if (_hideTimer <= 0f)
                SetMarkerVisible(false);
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (_gun != null)
                _gun.Fired -= OnFired;

            _gun = null;
        }

        private void OnFired(ShotInfo info)
        {
            // 只有命中可受傷的物體才顯示
            if (!info.HasHit || info.Hit.collider.GetComponentInParent<IDamageable>() == null)
                return;

            _hideTimer = _showDuration;
            SetMarkerVisible(true);
        }

        private void SetMarkerVisible(bool visible)
        {
            if (_marker != null)
                _marker.SetActive(visible);

            if (!visible)
                _hideTimer = 0f;
        }
    }
}
