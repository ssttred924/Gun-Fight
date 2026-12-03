using GunFight.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace GunFight.UI
{
    /// <summary>
    /// 血條：以 Image 的 fillAmount 顯示目前生命值比例。fill 的 Image Type 需設為 Filled。
    /// </summary>
    public class HealthBarView : MonoBehaviour
    {
        [SerializeField] private Image _fill;

        private Health _health;

        /// <summary>
        /// 綁定要顯示的生命值；重複呼叫時會先解除前一個綁定。
        /// </summary>
        public void Bind(Health health)
        {
            Unbind();

            _health = health;

            if (_health == null)
                return;

            _health.Damaged += OnDamaged;
            Refresh();
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (_health != null)
                _health.Damaged -= OnDamaged;

            _health = null;
        }

        private void OnDamaged(DamageInfo info)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (_fill == null)
                return;

            _fill.fillAmount = _health.MaxHealth > 0f ? _health.CurrentHealth / _health.MaxHealth : 0f;
        }
    }
}
