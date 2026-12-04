using GunFight.Combat;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GunFight.UI
{
    /// <summary>
    /// 受傷畫面特效：以 URP Volume 的 Vignette 呈現受傷閃爍與低血量提示。
    /// 以 Update 計算，使用 unscaledDeltaTime，暫停時間時仍會淡出。
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class DamageVignetteView : MonoBehaviour
    {
        [Header("受傷閃爍")]
        [SerializeField] private Color _flashColor = Color.red;
        [SerializeField, Min(0f)] private float _flashDuration = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _flashIntensityMin = 0.25f;
        [SerializeField, Range(0f, 1f)] private float _flashIntensityMax = 0.5f;
        [Tooltip("單次傷害達最大血量的此比例時閃到最大強度。")]
        [SerializeField, Min(0f)] private float _fullFlashDamageRatio = 0.25f;

        [Header("低血量")]
        [Tooltip("血量比例小於等於此值時持續顯示。")]
        [SerializeField, Range(0f, 1f)] private float _lowHealthThreshold = 0.3f;
        [SerializeField, Range(0f, 1f)] private float _lowHealthIntensity = 0.3f;

        private Vignette _vignette;
        private float _baseIntensity;
        private Color _baseColor;

        private Health _health;
        private bool _isDead;
        private float _flashPeak;
        private float _flashTimeRemaining;

        // 上一次寫入 Vignette 的值，沒有變化時不重複寫入
        private float _appliedIntensity;
        private Color _appliedColor;

        private void Awake()
        {
            Volume volume = GetComponent<Volume>();

            if (volume == null)
            {
                Debug.LogError($"{name}：DamageVignetteView 找不到 Volume，已停用。", this);
                enabled = false;
                return;
            }

            // 使用 profile（執行期複本）而非 sharedProfile，避免改到專案中的 Volume Profile 資產
            if (!volume.profile.TryGet(out _vignette))
            {
                Debug.LogError($"{name}：DamageVignetteView 的 Volume Profile 中沒有 Vignette，已停用。", this);
                enabled = false;
                return;
            }

            _vignette.intensity.overrideState = true;
            _vignette.color.overrideState = true;

            // 記住場景原本的設定作為基礎值，特效結束後回到這裡而不是歸零
            _baseIntensity = _vignette.intensity.value;
            _baseColor = _vignette.color.value;
            _appliedIntensity = _baseIntensity;
            _appliedColor = _baseColor;
        }

        /// <summary>
        /// 綁定要顯示的生命值；重複呼叫時會先解除前一個綁定。
        /// </summary>
        public void Bind(Health health)
        {
            Unbind();

            _health = health;
            _flashPeak = 0f;
            _flashTimeRemaining = 0f;

            if (_health == null)
                return;

            _isDead = _health.IsDead;
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
        }

        private void Update()
        {
            float flashValue = GetFlashValue();

            if (_flashTimeRemaining > 0f)
                _flashTimeRemaining -= Time.unscaledDeltaTime;

            float intensity = Mathf.Max(_baseIntensity, Mathf.Max(flashValue, GetLowHealthValue()));
            Color color = GetColor(intensity);

            Apply(intensity, color);
        }

        private void OnDestroy()
        {
            Unbind();

            if (_vignette == null)
                return;

            _vignette.intensity.value = _baseIntensity;
            _vignette.color.value = _baseColor;
        }

        private void Unbind()
        {
            if (_health != null)
            {
                _health.Damaged -= OnDamaged;
                _health.Died -= OnDied;
            }

            _health = null;
            _isDead = false;
        }

        private void OnDamaged(DamageInfo info)
        {
            float maxHealth = _health.MaxHealth;
            float damageRatio = maxHealth > 0f ? info.Amount / maxHealth : 1f;

            // 傷害佔最大血量的比例除以 fullFlashDamageRatio，換算成 0～1 的閃爍強度比例
            float strength = _fullFlashDamageRatio > 0f ? Mathf.Clamp01(damageRatio / _fullFlashDamageRatio) : 1f;
            float peak = Mathf.Lerp(_flashIntensityMin, _flashIntensityMax, strength);

            // 前一次閃爍尚未結束時，取目前剩餘強度與新峰值中較大的一個，再重新計時
            _flashPeak = Mathf.Max(peak, GetFlashValue());
            _flashTimeRemaining = _flashDuration;
        }

        private void OnDied()
        {
            _isDead = true;
        }

        /// <summary>
        /// 目前的閃爍值：峰值隨 flashDuration 線性降到 0；死亡後維持在 flashIntensityMax。
        /// </summary>
        private float GetFlashValue()
        {
            if (_isDead)
                return _flashIntensityMax;

            if (_flashTimeRemaining <= 0f || _flashDuration <= 0f)
                return 0f;

            return _flashPeak * (_flashTimeRemaining / _flashDuration);
        }

        /// <summary>
        /// 低血量值：血量比例小於等於 lowHealthThreshold 且未死亡時為 lowHealthIntensity，否則為 0。
        /// </summary>
        private float GetLowHealthValue()
        {
            if (_health == null || _isDead || _health.MaxHealth <= 0f)
                return 0f;

            float healthRatio = _health.CurrentHealth / _health.MaxHealth;
            return healthRatio <= _lowHealthThreshold ? _lowHealthIntensity : 0f;
        }

        /// <summary>
        /// 依強度在基礎強度～flashIntensityMax 之間的比例，從基礎顏色漸變到 flashColor。
        /// </summary>
        private Color GetColor(float intensity)
        {
            float t = _flashIntensityMax > _baseIntensity
                ? Mathf.InverseLerp(_baseIntensity, _flashIntensityMax, intensity)
                : (intensity > _baseIntensity ? 1f : 0f);

            return Color.Lerp(_baseColor, _flashColor, t);
        }

        private void Apply(float intensity, Color color)
        {
            if (Mathf.Approximately(intensity, _appliedIntensity) && color == _appliedColor)
                return;

            _vignette.intensity.value = intensity;
            _vignette.color.value = color;
            _appliedIntensity = intensity;
            _appliedColor = color;
        }
    }
}
