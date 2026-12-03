using GunFight.Weapons;
using TMPro;
using UnityEngine;

namespace GunFight.UI
{
    /// <summary>
    /// 彈藥顯示：分別顯示彈夾內子彈數與備用子彈數，換彈時顯示 reloadingIndicator。
    /// </summary>
    public class AmmoView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _clipAmmoText;
        [SerializeField] private TMP_Text _reserveAmmoText;
        [SerializeField] private GameObject _reloadingIndicator;

        private Gun _gun;
        private AmmoReserve _reserve;

        /// <summary>
        /// 綁定要顯示的槍械與其備用彈藥；重複呼叫時會先解除前一個綁定。
        /// </summary>
        public void Bind(Gun gun)
        {
            Unbind();

            _gun = gun;

            if (_gun == null)
                return;

            _gun.AmmoChanged += OnAmmoChanged;
            _gun.ReloadStarted += OnReloadStarted;
            _gun.ReloadFinished += OnReloadFinished;

            OnAmmoChanged(_gun.CurrentAmmo, _gun.ClipSize);
            SetReloadingIndicator(_gun.IsReloading);

            // Gun 未初始化時沒有 Reserve
            _reserve = _gun.Reserve;

            if (_reserve == null)
                return;

            _reserve.Changed += OnReserveChanged;
            OnReserveChanged(_reserve.Current, _reserve.Max);
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (_gun != null)
            {
                _gun.AmmoChanged -= OnAmmoChanged;
                _gun.ReloadStarted -= OnReloadStarted;
                _gun.ReloadFinished -= OnReloadFinished;
            }

            if (_reserve != null)
                _reserve.Changed -= OnReserveChanged;

            _gun = null;
            _reserve = null;
        }

        private void OnAmmoChanged(int current, int clipSize)
        {
            if (_clipAmmoText != null)
                _clipAmmoText.text = current.ToString();
        }

        private void OnReserveChanged(int current, int max)
        {
            if (_reserveAmmoText != null)
                _reserveAmmoText.text = current.ToString();
        }

        private void OnReloadStarted()
        {
            SetReloadingIndicator(true);
        }

        private void OnReloadFinished()
        {
            SetReloadingIndicator(false);
        }

        private void SetReloadingIndicator(bool visible)
        {
            if (_reloadingIndicator != null)
                _reloadingIndicator.SetActive(visible);
        }
    }
}
