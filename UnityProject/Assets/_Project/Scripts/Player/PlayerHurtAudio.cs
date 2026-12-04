using GunFight.Combat;
using UnityEngine;

namespace GunFight.Player
{
    /// <summary>
    /// 玩家受傷與死亡音效：在 Awake 訂閱同物件上的 Health。
    /// 空間化與衰減由 Inspector 上的 AudioSource 決定。所有音檔欄位皆為選用。
    /// </summary>
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(AudioSource))]
    public class PlayerHurtAudio : MonoBehaviour
    {
        [Header("受傷")]
        [SerializeField] private AudioClip[] _hurtClips;
        [SerializeField] private Vector2 _hurtPitchRange = new Vector2(0.95f, 1.05f);
        [SerializeField] private Vector2 _hurtVolumeRange = new Vector2(0.9f, 1f);
        [Tooltip("兩次受傷音效的最小間隔（秒），避免連續中彈時聲音堆疊。")]
        [SerializeField, Min(0f)] private float _hurtMinInterval = 0.15f;

        [Header("死亡")]
        [SerializeField] private AudioClip _deathClip;

        private Health _health;
        private AudioSource _audioSource;
        private float _lastHurtTime = float.NegativeInfinity;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _audioSource = GetComponent<AudioSource>();

            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (_health == null)
                return;

            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        private void OnDamaged(DamageInfo info)
        {
            // Health.TakeDamage 先扣血、觸發 Damaged，之後才設定 IsDead 並觸發 Died，
            // 所以致命一擊的 Damaged 中 IsDead 仍是 false，需以 CurrentHealth 判斷，只留給 Died 播放死亡音效
            if (_health.IsDead || _health.CurrentHealth <= 0f)
                return;

            if (Time.time - _lastHurtTime < _hurtMinInterval)
                return;

            if (_hurtClips == null || _hurtClips.Length == 0)
                return;

            AudioClip clip = _hurtClips[Random.Range(0, _hurtClips.Length)];

            if (clip == null)
                return;

            _lastHurtTime = Time.time;
            _audioSource.pitch = Random.Range(_hurtPitchRange.x, _hurtPitchRange.y);
            _audioSource.PlayOneShot(clip, Random.Range(_hurtVolumeRange.x, _hurtVolumeRange.y));
        }

        private void OnDied()
        {
            if (_deathClip == null)
                return;

            // 受傷音效會隨機改變音高，死亡音效以原始音高播放
            _audioSource.pitch = 1f;
            _audioSource.PlayOneShot(_deathClip);
        }
    }
}
